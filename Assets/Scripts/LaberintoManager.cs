using UnityEngine;

public class LaberintoManager : MonoBehaviour
{
    [Header("Referencias del laberinto")]
    public DebbieController debbie;
    public GaviotaController gaviota;
    public Transform puntoInicioDebbie;

    private int gusanosActuales = 0;

    private Vector3 posicionInicialDebbie;
    private Vector3 posicionInicialGaviota;
    private bool laberintoActivo = false;

    void Start()
    {
        if (debbie != null)
            posicionInicialDebbie = debbie.transform.position;

        if (gaviota != null)
            posicionInicialGaviota = gaviota.transform.position;

        if (debbie != null) debbie.enabled = false;
        if (gaviota != null) gaviota.enabled = false;
    }

    public void StartLaberinto()
    {
        laberintoActivo = true;

        if (debbie != null)
        {
            debbie.gameObject.SetActive(true);
            debbie.enabled = true;
            debbie.estaEscondida = false;
        }

        if (gaviota != null)
            gaviota.enabled = true;

    }

    public void ReiniciarLaberinto()
    {
        // Debbie
        if (debbie != null)
        {
            debbie.enabled = false;

            if (puntoInicioDebbie != null)
                debbie.transform.position = puntoInicioDebbie.position;
            else
                debbie.transform.position = posicionInicialDebbie;

            Rigidbody rb = debbie.GetComponent<Rigidbody>();
            if (rb != null)
                rb.linearVelocity = Vector3.zero;

            debbie.estaEscondida = false;
            debbie.enabled = true;
        }

        // Gaviota
        if (gaviota != null)
        {
            gaviota.enabled = false;
            gaviota.Reiniciar(posicionInicialGaviota);
            gaviota.enabled = true;
        }

        // Puntos
        gusanosActuales = 0;

        if (UIManager.Instance != null)
            UIManager.Instance.ResetearGusanos();

        laberintoActivo = true;
    }

    public void Victoria()
    {
        if (!laberintoActivo) return;
        laberintoActivo = false;

        if (debbie != null) debbie.enabled = false;
        if (gaviota != null) gaviota.enabled = false;

        if (GameManager.Instance != null)
            GameManager.Instance.OnMinijuegoGanado();
    }

    public void Derrota()
    {
        if (!laberintoActivo) return;
        laberintoActivo = false;

        if (debbie != null) debbie.enabled = false;
        if (gaviota != null) gaviota.enabled = false;

        if (GameManager.Instance != null)
            GameManager.Instance.OnMinijuegoPerdido();
    }

    public void SumarGusano()
    {
        gusanosActuales++;

        if (UIManager.Instance != null)
            UIManager.Instance.ActualizarGusanos(gusanosActuales);
    }

    public bool EstaActivo() => laberintoActivo;

    public void DetenerLaberinto()
    {
        laberintoActivo = false;

        if (debbie != null) debbie.enabled = false;
        if (gaviota != null) gaviota.enabled = false;
    }

    public int getGusanosActuales()
    {
        return gusanosActuales;
    }
}