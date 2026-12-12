using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class JohnMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 4f;
    [SerializeField] private float velocidadSalto = 7f;

    [Header("Personaje")]
    [SerializeField] private SpriteRenderer spritePersonaje;
    [SerializeField] private bool spriteOriginalMiraALaIzquierda;

    [Header("Detección del suelo")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private float radioSuelo = 0.05f;

    [Header("Efectos de sonido")]
    [SerializeField] private AudioClip sonidoSalto;
    [SerializeField] private AudioClip sonidoAterrizaje;

    private Rigidbody2D cuerpo;
    private AudioSource fuenteAudio;

    private float direccionHorizontal;
    private bool saltoSolicitado;
    private bool estabaEnSuelo;
    private bool deteccionInicializada;

    public bool EnSuelo { get; private set; }
    public bool EnMovimiento => Mathf.Abs(cuerpo.linearVelocity.x) > 0.01f;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        fuenteAudio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;

        if (teclado == null)
        {
            direccionHorizontal = 0f;
            return;
        }

        bool izquierda = teclado.aKey.isPressed
            || teclado.leftArrowKey.isPressed;

        bool derecha = teclado.dKey.isPressed
            || teclado.rightArrowKey.isPressed;

        direccionHorizontal =
            (derecha ? 1f : 0f) - (izquierda ? 1f : 0f);

        // Orientación del personaje.
        if (direccionHorizontal != 0f && spritePersonaje != null)
        {
            bool mirandoALaIzquierda = direccionHorizontal < 0f;

            spritePersonaje.flipX =
                mirandoALaIzquierda != spriteOriginalMiraALaIzquierda;
        }

        if (teclado.spaceKey.wasPressedThisFrame)
        {
            saltoSolicitado = true;
        }
    }

    private void FixedUpdate()
    {
        Vector2 nuevaVelocidad = cuerpo.linearVelocity;
        nuevaVelocidad.x = direccionHorizontal * velocidad;

        bool enSuelo = groundCheck != null &&
            Physics2D.OverlapCircle(
                groundCheck.position,
                radioSuelo,
                capaSuelo) != null;

        // Reproducir sonido al aterrizar.
        if (deteccionInicializada &&
            enSuelo && !estabaEnSuelo &&
            nuevaVelocidad.y <= 0f)
        {
            ReproducirSonido(sonidoAterrizaje);
        }

        estabaEnSuelo = enSuelo;
        deteccionInicializada = true;

        // Saltar únicamente desde el suelo.
        bool comenzoSalto = saltoSolicitado && enSuelo;
        if (comenzoSalto)
        {
            nuevaVelocidad.y = velocidadSalto;

            ReproducirSonido(sonidoSalto);
        }

        saltoSolicitado = false;
        EnSuelo = enSuelo && !comenzoSalto;
        cuerpo.linearVelocity = nuevaVelocidad;
    }

    private void ReproducirSonido(AudioClip sonido)
    {
        if (fuenteAudio != null && sonido != null)
        {
            fuenteAudio.PlayOneShot(sonido);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                groundCheck.position, radioSuelo);
        }
    }
}
