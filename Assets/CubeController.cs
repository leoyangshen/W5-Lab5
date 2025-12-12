using UnityEngine;

public class CubeController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // This function is called by the HandCollision script.
    public void TakeDamage()
    {
        // Call the Die function to destroy the cube.
        Die();
    }

    // Destroys the game object.
    void Die()
    {
        Destroy(gameObject);
    }
}
