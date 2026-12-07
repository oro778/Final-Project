using System;
using UnityEngine;
using System.Collections;
using UnityEngine.Serialization;

public class BatBehavior : MonoBehaviour
{
    //Properties
    public Rigidbody2D enemy;
    public float speed = 2f;
    
    //direction of the target: idle walking
    Transform _target;
    Vector2 _moveDirection;
    
    //relative to player
    private float _distanceToPlayer;
    private bool _playerTargeted;
    
    private Transform _currentPosition;
    public GameObject pointA;

//shoot me with a gun. I fucked up the commit ohhhhh jesus.
    void Awake()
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
