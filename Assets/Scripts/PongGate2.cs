using UnityEngine;

public class PongGate2 : MonoBehaviour
{
  //For the ball movement 
    public float ballBounce = 3f;
    private Rigidbody2D rb;

    void Start()
    {
        // for to get the rigidbody component of the ball and set its velocity to make it move in a diagonal direction
        rb = GetComponent<Rigidbody2D>();
        // for the ball to bounce in a diagonal direction when it hits the pong 
        rb.linearVelocity = new Vector2(ballBounce, ballBounce);
    }

}
