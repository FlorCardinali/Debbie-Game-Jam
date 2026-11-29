using UnityEngine;

public class Gusano : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.SumarGusano();

            Destroy(gameObject);
        }
    }
}