// using UnityEngine;
// using System.Collection;

// public class BatBehavior : MonoBehaviour
// {

//     public float minSpeed;  //setting min speed
//     public float maxSpeed;  //setting max speed
//     float speed;

    //Methods
    //what is called on the first frame
    private void Awake()
    {
        enemy = GetComponent<Rigidbody2D>();    //get enemy component
        wall = GetComponent<Collider2D>();    //get wall component
    }
    
    //First Frame
    void Start()
    {
        _target = GameObject.Find("Player").transform;   //looks for the player and sets target on player
    }

    // Updates after first frame
    void Update()
    {
        _distance = Vector2.Distance(transform.position, _target.transform.position);
        Vector2 moveDirection = _target.transform.position - transform.position;
        
        //read distance to the player and moves the enemy towards the player
        if(_distance < 4)
        {
            transform.position = Vector2.MoveTowards(transform.position,
                _target.transform.position,
                speed * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        enemy.linearVelocity = new Vector2(_moveDirection.x, _moveDirection.y) * speed;   //updates the path of the enemy to the player
    }
}
