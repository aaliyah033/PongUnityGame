using UnityEngine;
using UnityEngine.SceneManagement;

public class PongUIMainMenu : MonoBehaviour
{
    //for the main menu scene, to handel the UI and the start button 
    private const string LEVEL1 = "PongGate1";

    public enum GameScene
    {
        MainMenu = 0,
        Level1 = 1
    }

    // Start button
    // Load the next scene available to me
    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
}
