using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class CheckPoint : MonoBehaviour
{
    //CheckPoint Settings
    [Header("CheckPoint Settings: ")]
    [SerializeField]
    private MessageTriggerData Triggerdata; //Store the message trigger data for the checkpoint
    private bool IsTriggered = false; //Check if the checkpoint has been triggered
    private float Delay = 3f;//Delay before the message disappears

    [SerializeField]
    private TMP_Text CheckPointText;//Text display for the checkpoint message

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player has entered the checkpoint trigger
        if (other.gameObject.CompareTag("Player"))
        {
            // Get the PlayerCheckpoint component from the player
            PlayerCheckpoint playerCheckpoint = other.gameObject.GetComponent<PlayerCheckpoint>();

            //Checks if the checkpoint has already been triggered to avoid multiple triggers
            if (!IsTriggered)
            {
                // Display the checkpoint message
                CheckPointText.SetText($"{Triggerdata.message}");
                IsTriggered = true; //Marks the checkpoint as activated

                // Set the new checkpoint for the player
                if (playerCheckpoint != null)
                {
                    //Update the player's checkpoint to the current checkpoint's position
                    playerCheckpoint.SetNewCheckpoint(transform);
                }

                //Starts the timer to clear the checkpoint message 
                StartCoroutine(ClearTextAfterDelay(Delay));
            }
        }
    }

    //Coroutine to clear the checkpoint message after a specified delay
    private IEnumerator ClearTextAfterDelay(float delay)
    {
        //Wait for the specified delay time
        yield return new WaitForSeconds(delay);

        //Clear the checkpoint message text
        CheckPointText.SetText(string.Empty);
    }
}
