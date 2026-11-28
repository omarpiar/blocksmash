using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryManager : MonoBehaviour
{
    // Reinicia la partida desde el primer nivel
    public void PlayAgain()
    {
        Debug.Log("Reiniciando juego desde el Nivel 1...");
        SceneManager.LoadScene("level01");
    }

    // Regresa al Menú Principal
    public void LoadMainMenu()
    {
        Debug.Log("Regresando al Menú Principal...");
        SceneManager.LoadScene("MainMenu");
    }

    // Cierra la aplicación
    public void QuitGame()
    {
        Debug.Log("Saliendo del videojuego...");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
