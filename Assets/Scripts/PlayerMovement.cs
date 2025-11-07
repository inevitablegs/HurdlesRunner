using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            transform.position += 3f * Time.deltaTime * new Vector3(-1, 0, 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.position += 3f * Time.deltaTime * new Vector3(1, 0, 0);
        }

        if (Input.GetKey(KeyCode.Space))
        {
            transform.position += 3f * Time.deltaTime * new Vector3(0, 1, 0);
        }   
    }
}
