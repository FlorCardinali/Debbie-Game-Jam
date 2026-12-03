using UnityEngine;
using UnityEngine.InputSystem;

public class DebbieController : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 3.5f;

    [Header("Sprites - 2 frames por dirección")]
    public Sprite[] upFrames;
    public Sprite[] downFrames;
    public Sprite[] leftFrames;
    public Sprite[] rightFrames;

    [Header("Animación")]
    public float frameRate = 8f;

    [HideInInspector] public bool estaEscondida = false;

    private Rigidbody rb;
    private SpriteRenderer spriteRenderer;
    private bool upPressed;
    private bool downPressed;
    private bool leftPressed;
    private bool rightPressed;

    private Vector3 moveDirection;
    private float frameTimer;
    private int currentFrame;
    private Sprite[] currentFrames;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        rb.useGravity = false;

        currentFrames = downFrames;
        if (currentFrames != null && currentFrames.Length > 0)
            spriteRenderer.sprite = currentFrames[0];
    }

    void Update()
    {
        float x = 0f;
        float z = 0f;

        // --- Input de botones de UI ---
        if (upPressed) z += 1f;
        if (downPressed) z -= 1f;
        if (rightPressed) x += 1f;
        if (leftPressed) x -= 1f;

        // --- Input de teclado con el nuevo Input System (para probar) ---
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) z += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) z -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
        }

        moveDirection = new Vector3(x, 0f, z).normalized;

        if (moveDirection.magnitude > 0.1f)
        {
            UpdateDirectionSprites();
            AnimateWalk();
        }
        else
        {
            if (currentFrames != null && currentFrames.Length > 0)
                spriteRenderer.sprite = currentFrames[0];

            currentFrame = 0;
            frameTimer = 0f;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * speed;
    }

    void UpdateDirectionSprites()
    {
        if (Mathf.Abs(moveDirection.z) > Mathf.Abs(moveDirection.x))
        {
            currentFrames = moveDirection.z > 0 ? upFrames : downFrames;
        }
        else
        {
            currentFrames = moveDirection.x > 0 ? rightFrames : leftFrames;
        }
    }

    void AnimateWalk()
    {
        if (currentFrames == null || currentFrames.Length < 2) return;

        frameTimer += Time.deltaTime * frameRate;

        if (frameTimer >= 1f)
        {
            frameTimer = 0f;
            currentFrame = (currentFrame + 1) % currentFrames.Length;
            spriteRenderer.sprite = currentFrames[currentFrame];
        }
    }

    public void SetEscondida(bool valor)
    {
        estaEscondida = valor;
    }

    public void OnUpDown(bool pressed) => upPressed = pressed;
    public void OnDownDown(bool pressed) => downPressed = pressed;
    public void OnLeftDown(bool pressed) => leftPressed = pressed;
    public void OnRightDown(bool pressed) => rightPressed = pressed;
}