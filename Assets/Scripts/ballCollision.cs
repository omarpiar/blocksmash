using UnityEngine;

public class ballCollision : MonoBehaviour
{
    GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Block"))
        {
            Destroy(collision.gameObject);
            gameManager.DecreaseLock();
        }
        //Debug.Log("Collision Detected with: " + collision.gameObject.name);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log("Trigger Detected with: " + collision.gameObject.name);
        gameManager.RestartGame();
    }
}
