using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class OilLamp : MonoBehaviour
{
    //Still working on this script
    [Header("Oil Lamp Settings")]
    [SerializeField] private Light Oillight; //Light component for the oil lamp
    [SerializeField] private InputActionReference Action; //Input used to turn the lamp

    [Header("Energy Settings")]
    [SerializeField] private float MaxOil = 100f; //Maximun amount of oil 
    [SerializeField] private float OilUsageRate = 1f; //How quickly the oil is used up
    [SerializeField] private float LowOil = 20f; //Oil level when brightness starts to decrease
    [SerializeField] private float BackOil = 5f; //Oil level when the lamp starts to flicker
    [SerializeField] private bool FullOil = true; //Start with full oil
    [SerializeField] private bool UnlimitedOil = false; //Prevent the oil from being used up


    [Header("Flicker Settings")]
    [SerializeField] private float MinDelay = 0.05f; //Minimum delay between flickers
    [SerializeField] private float MaxDelay = 0.2f; //Maximum delay between flickers
    [SerializeField] private float MinBrightness = 0.1f; //Minimum brightness during flicker
    [SerializeField] private float FlickerTime = 1.5f; //Duration of the flicker
    [SerializeField] private float CurrentOil; //Current amount of oil in the lamp

    private bool IsOn; //Whether the lamp is currently on or off
    private bool IsFlickering; //Whether the lamp is currently flickering or not
    private float NormalBrightness; //Store the normal brightness of the lamp
    private Coroutine FlickerCoroutine; //Store the coroutine for the flicker effect

    private void Awake()
    {
        //Finds the light component if it is not assigned in the inspector
        if (Oillight == null)
        {
            Oillight = GetComponentInChildren<Light>();
        }

        //Stores the normal brightness of the lamp
        if (Oillight != null)
        {
            NormalBrightness = Oillight.intensity;
        }

        //Fills the lamp with oil when the game starts
        if (FullOil == true)
        {
            CurrentOil = MaxOil;
        }

        //Makes sure the lamp starts turned off
        SetOilLamp(false);
    }

    private void OnEnable()
    {
        //Enables the input action and listens for player input
        if (Action != null)
        {
            Action.action.Enable();
            Action.action.performed += OilLamptInput;
        }
    }

    private void OnDisable()
    {
        //Removes the input action and disables it when the object is disabled
        if (Action != null)
        {
            Action.action.performed -= OilLamptInput;
            Action.action.Disable();
        }
    }

    //Called when the player presses the input button to turn the lamp on or off    
    private void OilLamptInput(InputAction.CallbackContext obj)
    {
        OilLampSwitch();
    }

    private void Update()
    {
        //Drains the oil from the lamp if it is on and not unlimited
        if (IsOn && !UnlimitedOil)
        {
            DrainOil();
        }
    }

    //Turns the oil lamp on or off, depending on its current state
    public void OilLampSwitch()
    {
        //Prevents the lamp from being turned on if there is no oil left
        if (CurrentOil <= 0 && !IsOn)
        {
            return;
        }

        //Changes the lamp's current state
        IsOn = !IsOn;

        if (IsOn)
        {
            SetOilLamp(true); //Turns the lamp on
        }
        else
        {
            SetOilLamp(false); //Turns the lamp off
            StopFlicker();
        }
    }

    //Controls the light component of the oil lamp, turning it on or off based on the state parameter
    private void SetOilLamp(bool state)
    {
        if (Oillight != null)
        {
            Oillight.enabled = state;
            Oillight.intensity = NormalBrightness;
        }
    }

    //Reduces the oil amount while the lamp is on
    private void DrainOil()
    {
        CurrentOil -= OilUsageRate * Time.deltaTime; //Removes oil over time
        CurrentOil = Mathf.Clamp(CurrentOil, 0f, MaxOil); //Keeps oil between 0 and MaxOil

        //Reduces the brightness of the lamp when the oil is low
        if (CurrentOil <= LowOil && Oillight != null)
        {
            float OilPercent = CurrentOil / LowOil;
            Oillight.intensity = Mathf.Lerp(NormalBrightness * 0.3f, NormalBrightness, OilPercent);
        }

        //Turns off the lamp when the oil runs out
        if (CurrentOil <= 0)
        {
            TurnOff();
        }
    }

    //Starts the flame flicker effect
    private void StartFlicker()
    {
        //Checks if a flicker coroutine is already running
        if (FlickerCoroutine == null)
        {
            FlickerCoroutine = StartCoroutine(FlameFlicker());
        }
    }

    //Stops the flame flicker effect
    private void StopFlicker()
    {
        //Stops the running coroutine
        if (FlickerCoroutine != null)
        {
            StopCoroutine(FlickerCoroutine);
            FlickerCoroutine = null;
        }

        //Restores the original brightness of the lamp
        if (Oillight != null)
        {
            Oillight.intensity = NormalBrightness;
        }
    }

    //Controls the random flickering of the flame based on the current oil level
    private IEnumerator FlameFlicker()
    {
        //Continues while the lamp is on and has oil
        while (IsOn && CurrentOil > 0f)
        {
            //Creates a random flicker amount based on the current oil level
            float FlickerAmount = Random.Range(MinBrightness, NormalBrightness);

            //Creates stronger flickering when oil is nearly empty
            if (CurrentOil <= BackOil)
            {
                FlickerAmount = LowOil * Random.Range(0.1f, 0.3f);
            }

            //Calculates brightness based on remaining oil 
            float OilPercent = CurrentOil / MaxOil;
            float Brightness = NormalBrightness * OilPercent;

            //Generates a random brightness value
            float RandomBrightness = Random.Range(MinBrightness, Brightness);

            //Applies the random brightness to the oil lamp
            Oillight.intensity = Mathf.Max(MinBrightness, Brightness + RandomBrightness);
        }

        //Waits before changing the brighttness again 
        yield return new WaitForSeconds(Random.Range(MinDelay, MaxDelay));

        //Clears the coroutine reference
        FlickerCoroutine = null;

    }

    //Turns off the lamp when it runs out of oil
    private void TurnOff()
    {
        IsOn = false;
        SetOilLamp(false);
        StopFlicker();
    }

    //Adds more oil to the lamp
    public void RefillOil(float amount)
    {
        CurrentOil = Mathf.Clamp(CurrentOil + amount, 0f, MaxOil);
    }

    //Returns the current oil amount
    public float GetCurrentOil()
    {
        return CurrentOil;
    }

    //Returns the maximum oil amount
    public float GetMaxOil()
    {
        return MaxOil;
    }

    //Returns the remaining oil as a percentage
    public float GetPercentOil()
    {
        return CurrentOil / MaxOil;
    }
}
