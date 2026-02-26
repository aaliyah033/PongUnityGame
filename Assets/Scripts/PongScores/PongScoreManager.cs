using UnityEngine;
using TMPro;  

public class PongScoreManager : MonoBehaviour
{
    // For the score management and display in the Pong game. It keeps track of the scores for both players and updates the UI text elements accordingly.
     public static PongScoreManager Instance;

    public TextMeshProUGUI leftScoreText; // The TextMeshProUGUI component that will display the left player's score. 
    public TextMeshProUGUI rightScoreText; // The TextMeshProUGUI component that will display the right player's score. 

// The scores for the left and right players, initialized to 0. These variables will be updated when a player scores a point, and the UI will be updated to reflect the new scores.
    private int leftScore = 0;
    private int rightScore = 0;

// Awake method for ensuring that only one instance of the PongScoreManager exists in the scene. If an instance already exists, it destroys any new instances to maintain a single manager for the game.
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this; // save this object as the main manager
        }
        else
        {
            Destroy(gameObject); // if another one exists, deletes this one to ensure only one manager exists
        }
    }

// When the game starts, show the starting score (Player One)
    private void Start()
    {
        UpdateUI();
    }
// Method called when the left player scores a point 
    public void AddLeftScore()
    {
        leftScore++; //adds a point to the left player's score
        UpdateUI(); //updates the UI to reflect the new score
    }
// Method called when the right player scores a point
    public void AddRightScore()
    {
        rightScore++; //adds a point to the right player's score
        UpdateUI(); //updates the UI to reflect the new score
    }

// Updates the TextMeshPro UI so it shows the latest scores
    private void UpdateUI()
    {
        // checks the lect and right text components are assigned before updating the text scores. If they are assigned, it updates the text to show the current scores for both players.
        if (leftScoreText != null)
        {
            leftScoreText.text = leftScore.ToString();
        }

        if (rightScoreText != null)
        {
            rightScoreText.text = rightScore.ToString();
        }
    }
}
