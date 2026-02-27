using UnityEngine;
using UnityEngine.InputSystem;

public class PongGate1 : MonoBehaviour
{

    // GATE 1: The Paddle & Input. Two paddles move vertically. Use Mathf.Clamp to keep paddles on screen.

    [Header("Movement Settings")]  
    public float moveSpeed = 5.0f;  //for how fast the paddle moves

    [Header("Pong Movement Settings")]  //This header is just for organization in the inspector
    // the vertical (up & down) limit for the paddle movement not to go off the screen.
    public float verticalTop = 4f;  //the upper limit of the paddle's movement
    public float verticalBottom = -4f;  //the lower limit of the paddle's movement
    
    private Vector2 movement;  //to store the movement vector 
    private Rigidbody2D rBody; 

    //Adding the audio for the pong paddle using the audiosource
    [Header("Audio Settings")]
    public AudioSource paddleAudioSource; // Reference to the AudioSource component for the paddle 


    //Awake
    private void Awake()
    {
        rBody = GetComponent<Rigidbody2D>();  //get the Rigidbody2D component attached to this GameObject
        paddleAudioSource = GetComponent<AudioSource>(); //get the AudioSource component attached to this GameObject
    }

    //fixedupdate for the left and right paddles
    private void FixedUpdate()
    {
        float verticalVelocity = movement.y * moveSpeed;  //calculate Y vertical velocity based on the input movement and the move speed
        rBody.linearVelocity = new Vector2(0f, verticalVelocity);  //set the velocity of the Rigidbody2D to move the paddle vertically

        //Clamp the paddle's position to keep it within the vertical limits
        Vector3 clampedPosition = transform.position;  //get the current position of the paddle
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, verticalBottom, verticalTop);  //clamp the y position between the bottom and top limits
        transform.position = clampedPosition;  //update position to thethe paddle's  clamped position
    }

    //onmove function to handle the Playerinput
    public void OnMove(InputAction.CallbackContext value)
    {//read the player input value basically the vertical up and down movement and store it in the movement vector
        movement = value.ReadValue<Vector2>();

    }

    //This method for the on collision with the ball on the paddle hit sound effect
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the ball hits the paddle
        if (collision.gameObject.CompareTag("Ball")) 
        {
            if (paddleAudioSource != null) // Check if the paddle is ht with sound
            {
                paddleAudioSource.Play(); // Play the audio clip attached to the AudioSource
            }
        }
    }
}
