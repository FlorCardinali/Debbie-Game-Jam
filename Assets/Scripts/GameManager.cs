using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Referencias")]
    public MenuManager menuManager;

    [Header("Minijuegos")]
    public LaberintoManager laberintoManager;

    [Header("Moneda")]
    public int monedas = 20;
    public int valorPorGusanoLaberinto = 1;

    public enum Minijuego { Ninguno, Laberinto}
    public Minijuego minijuegoActual = Minijuego.Ninguno;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
       
    }


    public void SumarMonedas(int cantidad)
    {
        if (cantidad > 0)
        {
            monedas += cantidad;
            if (UIManager.Instance != null)
                UIManager.Instance.ActualizarMonedas(monedas);
        }
    }



    // para llamar desde el menu
    public void EmpezarLaberinto()
    {
        minijuegoActual = Minijuego.Laberinto;

        if (menuManager != null)
            menuManager.MostrarPanelJuego();

        if (laberintoManager != null)
            laberintoManager.StartLaberinto();
    }

    public int GetMonedas() => monedas;
    public void ReiniciarMinijuegoActual()
    {
        switch (minijuegoActual)
        {
            case Minijuego.Laberinto:
                if (laberintoManager != null)
                    laberintoManager.ReiniciarLaberinto();
                break;
            //aca van los demas
        }

        if (menuManager != null)
        {
            menuManager.OcultarVictoria();
            menuManager.OcultarDerrota();
            menuManager.MostrarPanelJuego();
        }
    }

    // LLAMADAS DESDE LOS MINIJUEGOS 

    public void OnMinijuegoGanado()
    {
        if (menuManager != null)
            menuManager.MostrarVictoria();
    }

    public void OnMinijuegoPerdido()
    {
        if (menuManager != null)
            menuManager.MostrarDerrota();
    }


    public void ConvertirGusanosAMonedas(int gusanos)
    {
        int ganancia = gusanos * valorPorGusanoLaberinto;
        monedas += ganancia;

        if (UIManager.Instance != null)
            UIManager.Instance.ActualizarMonedas(monedas);
    }

}