using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Referencias")]
    public DebbieController debbie;
    public MenuManager menuManager;
    public GaviotaController gaviota;          // ← arrastrá la gaviota acá

    [Header("Estado del juego")]
    public bool juegoIniciado = false;

    [Header("Posiciones iniciales")]
    public Transform puntoInicioDebbie;

    [Header("Puntos")]
    public TMPro.TextMeshProUGUI textoGusanos;
    public int gusanosActuales = 0;

    // Posiciones guardadas
    private Vector3 posicionInicialDebbie;
    private Vector3 posicionInicialGaviota;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Guardamos las posiciones iniciales
        if (debbie != null)
            posicionInicialDebbie = debbie.transform.position;

        if (gaviota != null)
            posicionInicialGaviota = gaviota.transform.position;
    }

    public void StartGame()
    {
        juegoIniciado = true;

        if (menuManager != null)
            menuManager.MostrarPanelJuego();

        if (debbie != null)
        {
            debbie.gameObject.SetActive(true);
            debbie.enabled = true;
        }

        if (gaviota != null)
            gaviota.enabled = true;

        Debug.Log("¡Juego iniciado!");
    }

    public void Victoria()
    {
        if (!juegoIniciado) return;

        juegoIniciado = false;

        if (debbie != null)
            debbie.enabled = false;

        if (gaviota != null)
            gaviota.enabled = false;

        if (menuManager != null)
            menuManager.MostrarVictoria();
    }

    public void Derrota()
    {
        Debug.Log("¡DERROTA DETECTADA!");

        if (!juegoIniciado) return;

        juegoIniciado = false;

        if (debbie != null)
            debbie.enabled = false;

        if (gaviota != null)
            gaviota.enabled = false;

        if (menuManager != null)
            menuManager.MostrarDerrota();
    }

    public void ReiniciarNivel()
    {
        // Ocultamos paneles de victoria/derrota y volvemos a mostrar el panel de juego
        if (menuManager != null)
        {
            menuManager.OcultarVictoria();
            menuManager.OcultarDerrota();
            menuManager.MostrarPanelJuego();
        }

        // --- Reseteamos a Debbie ---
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

        // --- Reseteamos a la Gaviota ---
        if (gaviota != null)
        {
            gaviota.enabled = false;
            gaviota.Reiniciar(posicionInicialGaviota);  // usa el método que ya tiene
            gaviota.enabled = true;
        }

        // Reseteamos puntos
        gusanosActuales = 0;
        ActualizarUI();

        juegoIniciado = true;
    }

    public void SumarGusano()
    {
        gusanosActuales++;
        ActualizarUI();
    }

    void ActualizarUI()
    {
        if (textoGusanos != null)
            textoGusanos.text = gusanosActuales.ToString();
    }
}