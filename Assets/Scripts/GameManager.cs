using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    int blocksLeft;

    private void Start()
    {
        blocksLeft = GameObject.FindGameObjectsWithTag("Block").Length;
        Debug.Log("Bloques iniciales en " + SceneManager.GetActiveScene().name + ": " + blocksLeft);

        // Guardamos el nivel actual para que GameOver sepa cuál reintentar
        PlayerPrefs.SetString("LastLevel", SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();
    }

    public void DecreaseLock()
    {
        blocksLeft -= 1;
        Debug.Log("Quedan: " + blocksLeft + " bloques en el juego");
        if (blocksLeft <= 0)
        {
            Debug.Log("¡Nivel superado! Pasando a la siguiente escena.");
            NextScene();
        }
    }

    public void NextScene()
    {
        string currentName = SceneManager.GetActiveScene().name;
        int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;

        // Si se supera el Nivel 3, se muestra la pantalla de Victoria!
        if (currentName == "level03" || currentBuildIndex == 3)
        {
            SceneManager.LoadScene("Victory");
        }
        else if (currentBuildIndex + 1 < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(currentBuildIndex + 1);
        }
        else
        {
            SceneManager.LoadScene("Victory");
        }
    }

    public void GameOver()
    {
        PlayerPrefs.SetString("LastLevel", SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();
        SceneManager.LoadScene("GameOver");
    }

    public void RestartGame()
    {
        GameOver();
    }
}
