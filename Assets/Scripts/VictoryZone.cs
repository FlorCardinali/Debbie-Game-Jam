using UnityEngine;

public class VictoryZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var lab = FindAnyObjectByType<LaberintoManager>();
            if (lab != null) lab.Victoria();
        }
    }
}