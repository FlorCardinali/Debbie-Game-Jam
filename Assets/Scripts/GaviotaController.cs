using UnityEngine;
using UnityEngine.AI;

public class GaviotaController : MonoBehaviour
{
    [Header("Referencias")]
    public Transform debbie;                    

    [Header("Distancias")]
    public float distanciaDeteccion = 6f;       
    public float distanciaPerder = 9f;         

    [Header("Wander")]
    public float radioWander = 8f;              
    public float tiempoEntrePuntos = 3f;      

    [Header("Velocidades")]
    public float velocidadWander = 2.2f;
    public float velocidadChase = 3.8f;

    [Header("Sprites (igual que Debbie)")]
    public Sprite[] upFrames;
    public Sprite[] downFrames;
    public Sprite[] leftFrames;
    public Sprite[] rightFrames;
    public float frameRate = 8f;

    private LaberintoManager laberintoManager;
    private NavMeshAgent agent;
    private enum Estado { Wander, Chase }
    private Estado estadoActual = Estado.Wander;

    private SpriteRenderer spriteRenderer;
    private float timerWander;
    private float frameTimer;
    private int currentFrame;
    private Sprite[] currentFrames;



    void Start()
    {
        laberintoManager = FindAnyObjectByType<LaberintoManager>();
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        agent.speed = velocidadWander;
        agent.updateRotation = false;       
        agent.updateUpAxis = false;

        currentFrames = downFrames;
        if (currentFrames != null && currentFrames.Length > 0)
            spriteRenderer.sprite = currentFrames[0];

        ElegirNuevoPuntoWander();
    }

    void Update()
    {
        if (debbie == null || laberintoManager == null || !laberintoManager.EstaActivo())
        {
            agent.isStopped = true;
            return;
        }

        agent.isStopped = false;

        float distancia = Vector3.Distance(transform.position, debbie.position);

        bool debbieEscondida = false;
        DebbieController debbieScript = debbie.GetComponent<DebbieController>();
        if (debbieScript != null)
            debbieEscondida = debbieScript.estaEscondida;

        switch (estadoActual)
        {
            case Estado.Wander:
                agent.speed = velocidadWander;

                if (distancia <= distanciaDeteccion && !debbieEscondida)
                {
                    estadoActual = Estado.Chase;
                }
                else
                {
                    timerWander += Time.deltaTime;
                    if (timerWander >= tiempoEntrePuntos || agent.remainingDistance < 0.4f)
                    {
                        ElegirNuevoPuntoWander();
                        timerWander = 0f;
                    }
                }
                break;

            case Estado.Chase:
                agent.speed = velocidadChase;

                if (debbieEscondida || distancia >= distanciaPerder)
                {
                    estadoActual = Estado.Wander;
                    ElegirNuevoPuntoWander();
                }
                else
                {
                    agent.SetDestination(debbie.position);
                }
                break;
        }
    }
    void ElegirNuevoPuntoWander()
    {
        Vector3 puntoAleatorio = transform.position + Random.insideUnitSphere * radioWander;
        puntoAleatorio.y = transform.position.y;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(puntoAleatorio, out hit, radioWander, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
    
    void ActualizarSprite()
    {
        Vector3 velocidad = agent.velocity;

        if (velocidad.magnitude < 0.15f)
        {
            if (currentFrames != null && currentFrames.Length > 0)
                spriteRenderer.sprite = currentFrames[0];
            return;
        }

        if (Mathf.Abs(velocidad.z) > Mathf.Abs(velocidad.x))
            currentFrames = velocidad.z > 0 ? upFrames : downFrames;
        else
            currentFrames = velocidad.x > 0 ? rightFrames : leftFrames;

        frameTimer += Time.deltaTime * frameRate;
        if (frameTimer >= 1f)
        {
            frameTimer = 0f;
            currentFrame = (currentFrame + 1) % 2;
            if (currentFrames != null && currentFrames.Length > currentFrame)
                spriteRenderer.sprite = currentFrames[currentFrame];
        }
    }

    public void Reiniciar(Vector3 posicionInicial)
    {
        agent.Warp(posicionInicial);
        estadoActual = Estado.Wander;
        agent.speed = velocidadWander;
        ElegirNuevoPuntoWander();
    }



    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var lab = FindAnyObjectByType<LaberintoManager>();
            if (lab != null) lab.Derrota();
        }
    }


}