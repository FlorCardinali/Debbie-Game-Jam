using UnityEngine;

public class PiedraSegura : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DebbieController debbie = other.GetComponent<DebbieController>();
            if (debbie != null)
                debbie.SetEscondida(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DebbieController debbie = other.GetComponent<DebbieController>();
            if (debbie != null)
                debbie.SetEscondida(false);
        }
    }
}