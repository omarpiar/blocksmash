using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // Reintenta el nivel donde perdió el jugador
    public void RetryGame()
    {
        string lastLevel = PlayerPrefs.GetString("LastLevel", "level01");
        Debug.Log("Reintentando nivel: " + lastLevel);
        SceneManager.LoadScene(lastLevel);
    }

    // Regresa al menú principal
    public void LoadMainMenu()
    {
        Debug.Log("Regresando al Menú Principal...");
        SceneManager.LoadScene("MainMenu");
    }

    // Cierra el videojuego
    public void QuitGame()
    {
        Debug.Log("Cerrando el juego...");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
