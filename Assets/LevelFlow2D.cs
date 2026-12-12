using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class LevelFlow2D : MonoBehaviour
{
    [SerializeField] private Rigidbody2D jugador;
    [SerializeField] private GameObject panelMeta;
    [SerializeField] private GameObject panelDerrota;
    [SerializeField] private float alturaDeCaida = -6f;

    private PlayerHealth vidaJugador;
    private bool partidaTerminada;
    private bool reiniciando;

    private void Awake()
    {
        vidaJugador = jugador.GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (reiniciando)
        {
            return;
        }

        bool reinicioSolicitado = Keyboard.current?.rKey.wasPressedThisFrame == true;
        if (!partidaTerminada && vidaJugador != null && vidaJugador.VidaActual == 0)
        {
            TerminarPartida(panelDerrota);
        }

        bool cayoDelNivel = !partidaTerminada && jugador.position.y < alturaDeCaida;
        if (reinicioSolicitado || cayoDelNivel)
        {
            reiniciando = true;
            SceneManager.LoadScene(gameObject.scene.buildIndex);
        }
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (partidaTerminada || reiniciando || otro.attachedRigidbody != jugador ||
            (vidaJugador != null && vidaJugador.VidaActual == 0))
        {
            return;
        }

        TerminarPartida(panelMeta);
    }

    private void TerminarPartida(GameObject panel)
    {
        partidaTerminada = true;
        jugador.GetComponent<JohnMovement>().enabled = false;
        jugador.GetComponent<JohnShooting>().enabled = false;
        if (vidaJugador != null)
        {
            vidaJugador.enabled = false;
        }
        jugador.linearVelocity = new Vector2(0f, jugador.linearVelocity.y);
        panel.SetActive(true);
    }
}
