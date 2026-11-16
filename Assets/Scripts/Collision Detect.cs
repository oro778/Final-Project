using UnityEngine;
using System.Collections;

public class CollisionDetect : MonoBehaviour
{
    public bool buttonPressed = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("we are colliding.");
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log("We stopped collising.");
    }

    public void Interact(Collision2D collision)
    {
        // if(Input.GetKeyDown(KeyCode.B))
        // {
        //     buttonPressed = true;
        //     print("You have transformed into a bat");
        // }
    }
}
