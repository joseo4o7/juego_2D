using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class LevelFlow2D : MonoBehaviour
{
    [SerializeField] private Rigidbody2D jugador;
    [SerializeField] private GameObject panelMeta;
    [SerializeField] private float alturaDeCaida = -6f;

    private bool nivelCompletado;
    private bool reiniciando;

    private void Update()
    {
        if (reiniciando)
        {
            return;
        }

        bool reinicioSolicitado = Keyboard.current?.rKey.wasPressedThisFrame == true;
        bool cayoDelNivel = !nivelCompletado && jugador.position.y < alturaDeCaida;
        if (reinicioSolicitado || cayoDelNivel)
        {
            reiniciando = true;
            SceneManager.LoadScene(gameObject.scene.buildIndex);
        }
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (nivelCompletado || reiniciando || otro.attachedRigidbody != jugador)
        {
            return;
        }

        nivelCompletado = true;
        jugador.GetComponent<JohnMovement>().enabled = false;
        jugador.GetComponent<JohnShooting>().enabled = false;
        jugador.linearVelocity = new Vector2(0f, jugador.linearVelocity.y);
        panelMeta.SetActive(true);
    }
}
