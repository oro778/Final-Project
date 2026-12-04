using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerBehavior : MonoBehaviour
{
    //Grab input system
    Player_Input _input;
    
    //standard movement
    public Rigidbody2D playerBody;
    public float playerStandardSpeed;

    private float HorizontalMovement;
    private float VerticalMovement;

    private Vector3 mousePos;
    private Vector3 direction;
    private float playerRotation;
    private float RotationSpeed;

    // Update is called once per frame
    void Update()
    {
        //movement Vector3; 
        // Vector3 newVelocity = new Vector3 (HorizontalMovement*PlayerSpeed,
        //     VerticalMovement*PlayerSpeed, playerRotation*mousePos);
        //     playerBody.linearVelocity = newVelocity;

        //movement Vector2
        Vector2 newVelocity = new Vector2 (HorizontalMovement*PlayerSpeed,
            VerticalMovement*PlayerSpeed);
            playerBody.linearVelocity = newVelocity;

        // //movement Vector 3
        // Vector3 newVelocity = new Vector3 (HorizontalMovement*PlayerSpeed, VerticalMovement*PlayerSpeed, playerRotation*RotationSpeed);
        // playerBody.linearVelocity = newVelocity;
    }

    public void Move(InputAction.CallbackContext context)
    {
        HorizontalMovement = context.ReadValue<Vector2>().x;
        VerticalMovement = context.ReadValue<Vector2>().y;
    }

    // public void Look(InputAction.CallbackContext context)
    // {
    //     playerRotation = context.ReadValue<Vector3>().x;
    //     playerRotation = context.ReadValue<Vector3>().y;
    // }
}