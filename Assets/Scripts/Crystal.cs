using UnityEngine;

public class Crystal : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Collector>() != null)
        {
            Collector collector = other.GetComponent<Collector>();
            collector.AddCrystal(); 
            Destroy(gameObject);    
        }
    }
}