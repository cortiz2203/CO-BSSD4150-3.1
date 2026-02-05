using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField]
    private float speed = 1.0f;

    private Rigidbody2D rb2d;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        rb2d.MovePosition(rb2d.position + Vector2.left * speed * Time.fixedDeltaTime);
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Edge")
        {
            //multiplying positive by negative will flip direction and vise versa.
            rb2d.transform.localScale *= new Vector2(-1, 1);//flip image
            speed *= -1;//flip direction
        }
    }

}
