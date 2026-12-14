using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topbound = -20.0f;
    private float lowerbound = 20.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.z < topbound){
            Destroy(gameObject);
        }
        else if(transform.position.z > lowerbound){
            Destroy(gameObject);
            Debug.Log("game over");
        }
    }
}
