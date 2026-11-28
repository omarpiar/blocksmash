using Unity.VisualScripting;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    [SerializeField] float speed;
    float bounds = 10.37f;
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        float xinpunt = Input.GetAxisRaw("Horizontal");
        //
        //Debug.Log("Horizontal Input: " + xinpunt);
        float newpositionX = transform.position.x + (xinpunt * speed * Time.deltaTime);
        

        if (newpositionX < bounds && newpositionX > -bounds)
        {
            transform.position += new Vector3(xinpunt * speed * Time.deltaTime, 0f, 0f);
        }
    }
}
