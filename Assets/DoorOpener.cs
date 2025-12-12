//using UnityEngine;

/*public class DoorOpener : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
} */

using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    // A reference to the part of the door you want to rotate.
    // This could be the door object itself or a child "hinge" object.
    public Transform doorHinge;
    public GameObject pressEPanel;
    // A simple boolean to check if the door is open or closed.
    private bool isDoorOpen = false;

    // A variable to track if the hand is touching the door's trigger area.
    private bool canOpenDoor = false;
    void Start()
    {
        pressEPanel.SetActive(false);
    }
    // This function is called when another collider enters the trigger.
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger is the "Hand" object.
        if (other.gameObject.CompareTag("Hand"))
        {
            canOpenDoor = true;
            pressEPanel.SetActive(true);
        }
    }

    // This function is called when a collider exits the trigger.
    private void OnTriggerExit(Collider other)
    {
        // Check if the object exiting is the "Hand" object.
        if (other.gameObject.CompareTag("Hand"))
        {
            canOpenDoor = false;
            pressEPanel.SetActive(false);
        }
    }

    // Update is called once per frame.
    void Update()
    {
        // Check if the hand is in the trigger AND the "E" key is pressed.
        if (canOpenDoor && Input.GetKeyDown(KeyCode.E))
        {
            // Toggle the door's state.
            if (!isDoorOpen)
            {
                // Open the door by rotating it.
                // This will rotate the door 90 degrees on the Y-axis.
                doorHinge.Rotate(0, -90, 0);
                isDoorOpen = true;
            }
            else
            {
                // Close the door.
                doorHinge.Rotate(0, 90, 0);
                isDoorOpen = false;
            }
        }
    }
}
