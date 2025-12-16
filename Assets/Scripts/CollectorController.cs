using UnityEngine;

public class CollectorController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("CollectorController active");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Roller"))
            Debug.Log("Collected");
        Debug.Log("Smthng");
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
