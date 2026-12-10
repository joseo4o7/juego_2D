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

    private Rigidbody2D cuerpo;
    private float direccionHorizontal;
    private bool saltoSolicitado;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;

        if (teclado == null)
        {
            direccionHorizontal = 0f;
            return;
        }

        bool izquierda = teclado.aKey.isPressed || teclado.leftArrowKey.isPressed;
        bool derecha = teclado.dKey.isPressed || teclado.rightArrowKey.isPressed;

        direccionHorizontal = (derecha ? 1f : 0f) - (izquierda ? 1f : 0f);

        // Voltea el sprite al cambiar de dirección.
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

        if (saltoSolicitado && groundCheck != null)
        {
            bool enSuelo = Physics2D.OverlapCircle(
                groundCheck.position, radioSuelo, capaSuelo) != null;

            if (enSuelo)
            {
                nuevaVelocidad.y = velocidadSalto;
            }
        }

        saltoSolicitado = false;
        cuerpo.linearVelocity = nuevaVelocidad;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, radioSuelo);
        }
    }
}