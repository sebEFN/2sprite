using UnityEngine;
using UnityEngine.UIElements;

public class Animatoin : MonoBehaviour
{
    Rigidbody2D rb;
    float horizontal;
    float vertical;
     public float speed = 10f;
    Vector2 move;
    Animator myAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
        move = rb.linearVelocity = new Vector2(horizontal, vertical).normalized * speed;
        if (move.x != 0 || move.y != 0)
        {
            myAnimator.SetFloat("x", move.x);
            myAnimator.SetFloat("y", move.y);
            myAnimator.SetBool("isWalking", true);
        }
        else
        {
            myAnimator.SetBool("isWalking", false);
        }
    }
}
