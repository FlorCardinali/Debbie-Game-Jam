using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Paneles del menú")]
    public GameObject panelInicio;
    public GameObject panelSelector;
    public GameObject panelReglas;
    public GameObject panelJuego;
    public GameObject panelVictoria;
    public GameObject panelDerrota;

    void Start()
    {
        if (panelInicio != null) panelInicio.SetActive(true);
        if (panelSelector != null) panelSelector.SetActive(false);
        if (panelReglas != null) panelReglas.SetActive(false);
        if (panelJuego != null) panelJuego.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
    }

    public void OnClickJugar()
    {
        if (panelInicio != null) panelInicio.SetActive(false);
        if (panelSelector != null) panelSelector.SetActive(true);
    }

    public void OnClickSeleccionarJuego()
    {
        if (panelSelector != null) panelSelector.SetActive(false);
        //aca si pongo ams juegos tengo que cambiar esto
        if (panelReglas != null) panelReglas.SetActive(true);
    }

    public void OnClickEmpezarJuego()
    {
        if (panelInicio != null) panelInicio.SetActive(false);
        if (panelSelector != null) panelSelector.SetActive(false);
        if (panelReglas != null) panelReglas.SetActive(false);
        if (panelJuego != null) panelJuego.SetActive(true);

        if (GameManager.Instance != null)
           GameManager.Instance.EmpezarLaberinto();
    }

    public void OnClickReiniciar()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ReiniciarMinijuegoActual();
    }

    public void MostrarPanelJuego()
    {
        if (panelJuego != null)
            panelJuego.SetActive(true);
    }

    public void VolverASeleccion()
    {
        if (panelJuego != null) panelJuego.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
        if (panelReglas != null) panelReglas.SetActive(false);
        if (panelSelector != null) panelSelector.SetActive(true);
    }


    public void OcultarPanelJuego()
    {
        if (panelJuego != null)
            panelJuego.SetActive(false);
    }

    public void MostrarVictoria()
    {
        OcultarPanelJuego();

        if (panelVictoria != null)
            panelVictoria.SetActive(true);
    }

    public void OcultarVictoria()
    {
        if (panelVictoria != null)
            panelVictoria.SetActive(false);
    }

    public void MostrarDerrota()
    {
        OcultarPanelJuego();

        if (panelDerrota != null)
            panelDerrota.SetActive(true);
    }

    public void OcultarDerrota()
    {
        if (panelDerrota != null)
            panelDerrota.SetActive(false);
    }
}