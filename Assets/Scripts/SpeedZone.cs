using UnityEngine;

public class SpeedZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
 
        PlayerMove player = other.GetComponent<PlayerMove>();

        if (player != null)
        {
            player.SetSpeedMultiplier(2f); 
        }
    }

    void OnTriggerExit(Collider other)
    {
        PlayerMove player = other.GetComponent<PlayerMove>();

        if (player != null)
        {
            player.SetSpeedMultiplier(1f);
        }
    }
}