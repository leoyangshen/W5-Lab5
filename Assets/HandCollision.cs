using UnityEngine;

public class HandCollision : MonoBehaviour
{    
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("From onCollisionEnter");
        Debug.Log("Collided with: " + collision.gameObject.name);// + " with tag " + collision.gameObject.tag);
        // Check if the object we collided with is tagged as "Cube".
        if (collision.gameObject.CompareTag("Cube"))
        {
            // Get the CubeController script from the collided object.
            //CubeController cubeController = collision.gameObject.GetComponent<CubeController>();

            // If the script exists, call the TakeDamage function.
            //if (cubeController != null)
            //{
            Debug.Log("The hand grabbed the cube");
            Destroy(collision.gameObject);

            //}
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered by: " + other.gameObject.name);
        
        if (other.gameObject.CompareTag("Cube"))
        {            
            Debug.Log("The hand touched the cube");
            Destroy(other.gameObject);                        
        }
    }
}
