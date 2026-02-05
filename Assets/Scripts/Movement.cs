using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    private int health = 2;

    [SerializeField]
    private Transform spawnPoint;

    [SerializeField]
    private Transform GroundCheck;

    [SerializeField]
    private LayerMask GroundLayer;

    [SerializeField]
    private float speed = 5.0f; // speed 

    [SerializeField]
    private float jumpForce = 2.0f; 

    [SerializeField]
    private float checkRadius = 0.01f; //Distance away for player to look at ground

    private Rigidbody2D m_rb2d; // holder for rigidboy, accessible between multiple functions

    private bool grounded = true; //whether or not the player is touching the ground

    // Start is called before the first frame update
   void Start()
    {
        m_rb2d = GetComponent<Rigidbody2D>();
    }
    
    private void Update()
    {
        Vector2 movement = m_rb2d.velocity;
        if (Input.GetKeyDown("space") && grounded)
        {
            movement.y = jumpForce;
        }
        m_rb2d.velocity = movement;
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector2 movement = m_rb2d.linearVelocity;

        if (grounded)
        {
            movement.x = h * speed;
        }

        else
        {
            movement.x = h * speed/2;
        }
        
        
        m_rb2d.linearVelocity = movement;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            gameObject.transform.position = spawnPoint.position;
            health--;
            if(health < 0)
            {
                health = 0;
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            if (collision.gameObject != null)
            {
                Destroy(collision.gameObject.transform.parent.gameObject);
            }
        }
        else if (collision.gameObject.tag == "Goal")
        {
            Debug.Log("You win!!");
        }
    }
    



}

