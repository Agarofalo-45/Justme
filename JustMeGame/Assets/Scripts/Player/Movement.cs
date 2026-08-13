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
        
        [SerializeField]
        private float speed = 5;


        void Start() =>
            controller = GetComponent<CharacterController>();
        
        
        void Update() =>
            controller.Move(Direction * (speed * Time.deltaTime));

        public void OnMove(InputAction.CallbackContext context) =>
            Direction = context.ReadValue<Vector2>();
    }
}