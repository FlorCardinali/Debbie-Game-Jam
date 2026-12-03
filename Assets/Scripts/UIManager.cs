using UnityEngine;
using TMPro;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Laberinto")]
    public TextMeshProUGUI textoGusanos;

    [Header("Moneda del juego")]
    public TextMeshProUGUI textoMonedas;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void ActualizarGusanos(int cantidad)
    {
        if (textoGusanos != null)
            textoGusanos.text = cantidad.ToString();
    }

    public void ResetearGusanos()
    {
        ActualizarGusanos(0);
    }

    public void OnClickVolver()
    {
        LaberintoManager lab = FindAnyObjectByType<LaberintoManager>();

        if (lab != null)
        {
  
            if (GameManager.Instance != null)
                GameManager.Instance.ConvertirGusanosAMonedas(lab.getGusanosActuales());
            lab.DetenerLaberinto();
        }

        var menu = FindAnyObjectByType<MenuManager>();
        if (menu != null)
            menu.VolverASeleccion();
    }

    public void ActualizarMonedas(int cantidad)
    {
        if (textoMonedas != null)
            textoMonedas.text = cantidad.ToString();
    }
}