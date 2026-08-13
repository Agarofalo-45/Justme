using UnityEngine;
using UnityEngine.InputSystem;


namespace Player {
    public class Movement : MonoBehaviour {
        CharacterController controller;

        Vector3 direction;
        Vector3 Direction {
            get => direction;
            set => direction = new(
                x: value.x,
                y: 0,
                z: value.y
            );
        }
        
        [field: SerializeField]
        float Speed { get; set; } = 5;


        void Start() =>
            controller = GetComponent<CharacterController>();
        
        
        void Update() =>
            controller.Move(Direction * (Speed * Time.deltaTime));

        public void OnMove(InputAction.CallbackContext context) =>
            Direction = context.ReadValue<Vector2>();
    }
}