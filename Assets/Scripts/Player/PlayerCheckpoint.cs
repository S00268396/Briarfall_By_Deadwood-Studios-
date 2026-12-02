using UnityEngine;

public class PlayerCheckpoint : MonoBehaviour
{
   private Vector3 lastCheckpoint; //Stores the last checkpoint position for the player

    //Sets the starting position of the player as the first checkpoint
    private void Start()
   {
       lastCheckpoint = transform.position;
   }

    private void Update()
    {
        //check if the player has pressed the 'R' key to respawn at the last checkpoint
        if (UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame)
        {
            RespawnAtCheckpoint();
        }
    }

    //Move the player back to the last checkpoint
    public void RespawnAtCheckpoint()
    {
        //Gets the character Controller component
        CharacterController controller = GetComponent<CharacterController>();
        controller.enabled = false; //Temporarily disable the controller to move the player
        transform.position = lastCheckpoint; //Move the player to the last checkpoint position
        controller.enabled = true; //Enable the controller again after moving the player
    }

    //Update the last checkpoint position when a new checkpoint is reached
    public void SetNewCheckpoint(Transform NewCheckpoint)
    {
        lastCheckpoint = NewCheckpoint.position;
        Debug.Log($"New Checkpoint Set: {lastCheckpoint}");
    }
}
