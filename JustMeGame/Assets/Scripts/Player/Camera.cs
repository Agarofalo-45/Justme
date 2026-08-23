using UnityEngine;
using UnityEngine.InputSystem;

namespace Player {
    public class Camera : MonoBehaviour {
        [SerializeField]
        Transform target;
        
        [SerializeField]
        Vector3 offset;
        
        
        [SerializeField]
        float sensivity = 10;

        float pitch;

        void Update() =>
            transform.position = target.position + offset;

        public void OnLook(InputAction.CallbackContext context) {
            Vector2 input = context.ReadValue<Vector2>() * sensivity;
            
            transform.Rotate(Vector3.up, input.x, Space.World);

            pitch -= input.y;
            pitch = Mathf.Clamp(pitch, -90, 90);
            
            transform.localEulerAngles = new(pitch, transform.eulerAngles.y, 0);
        }
    }
}
