using UnityEngine;

public class BallGoals : MonoBehaviour
{
    // For the ball, when the ball goes through the opposite side and hits the goal, it will update the score and continue the game 

// Use TextMeshPro to display scores. Use an OnTriggerEnter2D "Goal" area to detect scoring and reset the ball.
    
    
    //public bool givesPointToRight = true;  // true for the LEFT player gets the point
     public bool pointToLeft = false; // true for the RIGHT player gets the point

    //For the Goal audio sound effect
    [Header("Audio Settings")]
    public AudioSource goalAudioSource; //goal sound effect

    private void Awake()
    {
        goalAudioSource = GetComponent<AudioSource>(); //get the AudioSource from the goal 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object entering the trigger is the ball
        if (other.CompareTag("Ball"))
        {
            //check if the ball hits the goal and trigger the sound
            if (goalAudioSource != null) // Check if the goal has an audio source
            {
                goalAudioSource.Play(); // Play the audio clip attached to the AudioSource
            } 

            // Decide which player gets the point
            if (pointToLeft) // gives point to LEFT player
            {
                PongScoreManager.Instance.AddLeftScore(); // Add a point to left score
            }
            else // gives point to RIGHT player
            {
                PongScoreManager.Instance.AddRightScore(); // Adds a point to right score
            }

            // Move the ball back to the center of the screen
            other.transform.position = Vector3.zero;

            // Get the Rigidbody2D from the ball
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

            // for to make sure Rigidbody2D exists
            if (rb != null)
            {
                // Stop the ball first
                rb.linearVelocity = Vector2.zero;

                // Restart the ball movement
                rb.linearVelocity = new Vector2(3f, 3f);
            }
        }
    }
}
