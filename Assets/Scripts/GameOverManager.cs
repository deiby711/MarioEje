using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // Name of the gameplay scene to reload (set in Inspector)
    public string gameSceneName = "Ejercicio_4";
    // Optional menu scene name
    public string menuSceneName = "MainMenu";

    // Called by the Restart button in the GameOver scene
    public void RestartGame()
    {
        // Directly load the gameplay scene
        SceneManager.LoadScene("Ejercicio_4");
    }

    // Called by a "Menu" button to go back to the main menu
    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Optional: Quit application (useful for standalone builds)
    public void QuitGame()
    {
        Application.Quit();
    }
}
