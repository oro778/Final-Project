// using UnityEngine;
// using System.Collection;

// public class BatBehavior : MonoBehaviour
// {

//     public float minSpeed;  //setting min speed
//     public float maxSpeed;  //setting max speed
//     float speed;

//     float step = Mathf.PI / 60;
//     float timeVar = 0;
//     float rotationRange = 120;                  //  How far should the object rotate to find a new direction?
//     float baseDirection = 0;

//     // Update is called once per frame
//     void Update()
//     {
//         randomDirection = new Vector3(0, Mathf.Sin(timeVar) * (rotationRange / 2) + baseDirection, 0); //   Moving at random angles 
//         timeVar += step;
//         speed = Random.Range(minSpeed, maxSpeed);              //      Change this range of numbers to change speed
//         GetComponent<Rigidbody>().AddForce(transform.forward * speed);
//         transform.Rotate(randomDirection * Time.deltaTime * 10.0f);    
        
//     }
// }
