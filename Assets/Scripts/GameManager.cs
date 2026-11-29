using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Referencias")]
    public DebbieController debbie;
    public MenuManager menuManager;

    [Header("Estado del juego")]
    public bool juegoIniciado = false;

    [Header("Posiciones iniciales")]
    public Transform puntoInicioDebbie;

    [Header("Puntos")]
    public TMPro.TextMeshProUGUI textoGusanos;
    public int gusanosActuales = 0;
    private Vector3 posicionInicialDebbie;
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (debbie != null)
            posicionInicialDebbie = debbie.transform.position;
    }

    public void StartGame()
    {
        juegoIniciado = true;

        if (debbie != null)
        {
            debbie.gameObject.SetActive(true);
            debbie.enabled = true; 
        }

        Debug.Log("¡Juego iniciado!");
    }

    public void Victoria()
    {
        if (!juegoIniciado) return;

        juegoIniciado = false;

        if (debbie != null)
            debbie.enabled = false;

            if (menuManager != null)
            menuManager.MostrarVictoria();
    }


    public void Derrota()
    {
        if (!juegoIniciado) return;

        juegoIniciado = false;

        if (debbie != null)
            debbie.enabled = false;

        GaviotaController gaviota = FindObjectOfType<GaviotaController>();
        if (gaviota != null)
            gaviota.enabled = false;

        // Avisamos al MenuManager
        if (menuManager != null)
            menuManager.MostrarDerrota();
    }


    public void ReiniciarNivel()
    {
       
        if (menuManager != null)
        {
            menuManager.OcultarVictoria();
            menuManager.OcultarDerrota();

        }
            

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

            debbie.enabled = true; 
        }

        juegoIniciado = true;

        gusanosActuales = 0;
        ActualizarUI();
 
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