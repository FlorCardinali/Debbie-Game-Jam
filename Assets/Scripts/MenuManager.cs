using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Paneles del menú")]
    public GameObject panelInicio;
    public GameObject panelSelector;  
    public GameObject panelReglas;
    public GameObject panelVictoria;
    public GameObject panelDerrota;

    void Start()
    {
        panelInicio.SetActive(true);
        panelSelector.SetActive(false);
        panelReglas.SetActive(false);
    }


    public void OnClickJugar()
    {
        panelInicio.SetActive(false);
        panelSelector.SetActive(true);  
    }

    public void OnClickSeleccionarJuego()
    {
        panelSelector.SetActive(false);
        //aca si pongo ams juegos tengo que cambiar esto
        panelReglas.SetActive(true);
    }

    public void OnClickEmpezarJuego()
    {
        panelInicio.SetActive(false);
        panelSelector.SetActive(false);
        panelReglas.SetActive(false);

        if (GameManager.Instance != null)
            GameManager.Instance.StartGame();
    }

    public void MostrarVictoria()
    {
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
        if (panelDerrota != null)
            panelDerrota.SetActive(true);
    }
    public void OcultarDerrota()
    {
        if (!panelDerrota)
        {
            panelDerrota.SetActive (false);
        }
    }
}