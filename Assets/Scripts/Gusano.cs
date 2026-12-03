using UnityEngine;

public class Gusano : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var lab = FindAnyObjectByType<LaberintoManager>();
            if (lab != null) lab.SumarGusano();
            Destroy(gameObject);
        }
    }
}