using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Adjustable speed value 
    [SerializeField]
    private float moveSpeed = 5f; 
    //movement
    void Update()
    {
      
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");   

        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ);

        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
    }
}
