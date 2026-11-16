using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightBehavior : MonoBehaviour
{
   //instatiator
   //properties
    public GameObject spawnedObject;
    public Transform parent;
    GameObject clone;

    //methods
    public void InstantiateObject(InputAction.CallbackContext context) {
        for(int i = 0; i < 1; i++) {
            clone = Instantiate(spawnedObject, new Vector2(parent.position.x, parent.position.y + 1), Quaternion.Euler(0, 0, 180));
            Destroy(clone, 0.1f);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("I collided with" + collision.gameObject.name);
    }
}