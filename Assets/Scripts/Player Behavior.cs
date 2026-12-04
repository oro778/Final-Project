using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerBehavior : MonoBehaviour
{
    //Grab input system
    Player_Input _input;
        //Properties
        public Rigidbody2D playerBody;
        public float PlayerSpeed;
        private float HorizontalMovement;
        private float VerticalMovement;
        private float Rotation;

        // Update is called once per frame
        void Update()
        {
            Vector2 newVelocity = new Vector2 (HorizontalMovement*PlayerSpeed,
                VerticalMovement* PlayerSpeed);
            playerBody.linearVelocity = newVelocity;
        }
        public void Move(InputAction.CallbackContext context)
        {
            HorizontalMovement = context.ReadValue<Vector2>().x;
            VerticalMovement = context.ReadValue<Vector2>().y;
        }
}