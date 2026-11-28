using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Inicia el juego desde el primer nivel
    public void PlayGame()
    {
        PlayLevel1();
    }

    // Métodos para selección directa de niveles
    public void PlayLevel1()
    {
        Debug.Log("Iniciando Nivel 1...");
        SceneManager.LoadScene("level01");
    }

    public void PlayLevel2()
    {
        Debug.Log("Iniciando Nivel 2...");
        SceneManager.LoadScene("level02");
    }

    public void PlayLevel3()
    {
        Debug.Log("Iniciando Nivel 3...");
        SceneManager.LoadScene("level03");
    }

    // Cierra la aplicación (en ejecutable o en el Editor de Unity)
    public void QuitGame()
    {
        Debug.Log("Saliendo del videojuego...");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
