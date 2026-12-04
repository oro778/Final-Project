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
        private float sprintingSpeed = 15f;

        // Update is called once per frame
        void Update()
        {
            //player moving around the screen
            var newVelocity = new Vector2 (HorizontalMovement*PlayerSpeed,
                VerticalMovement* PlayerSpeed);
            playerBody.linearVelocity = newVelocity;
        }
        
        public void Move(InputAction.CallbackContext context)
        {
            //if WASD keys are pressed, reads horizontal movement reads the value of a/d and puts it along the x-axis. Same goes for y
            if (context.performed)
            {
                HorizontalMovement = context.ReadValue<Vector2>().x;
                VerticalMovement = context.ReadValue<Vector2>().y;
            } else {
                //if the keys are not being pressed, the player stops moving
                HorizontalMovement = 0;
                VerticalMovement = 0;
            }
        }

        public void Sprint(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                StartCoroutine(SprintingCoroutine());
            }
        }

        private IEnumerator SprintingCoroutine()
        {
            PlayerSpeed = sprintingSpeed;
            yield return new WaitForSeconds(.75f);
            PlayerSpeed = 5;
        }
}