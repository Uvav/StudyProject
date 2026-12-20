using UnityEngine;

public class Crystal : MonoBehaviour
{
    [SerializeField] private GameObject pickupFxPrefab; 
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Collector>() != null)
        {
            if (pickupFxPrefab != null)
            {
                Instantiate(pickupFxPrefab, transform.position, Quaternion.identity);
            }

            Collector collector = other.GetComponent<Collector>();
            collector.AddCrystal();
            Destroy(gameObject);
        }
    }
}