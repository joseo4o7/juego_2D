using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer), typeof(AudioSource))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int vidaMaxima = 3;
    [SerializeField, Min(0.1f)] private float invulnerabilidad = 1f;

    [Header("Interfaz")]
    [SerializeField] private Image[] indicadores;
    [SerializeField] private Sprite iconoLleno;
    [SerializeField] private Sprite iconoVacio;

    [Header("Sonido")]
    [SerializeField] private AudioClip sonidoDaño;
    [SerializeField] private AudioClip sonidoDerrota;

    private SpriteRenderer sprite;
    private AudioSource fuenteAudio;
    private Color colorOriginal;
    private float finInvulnerabilidad;

    public int VidaActual { get; private set; }

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        fuenteAudio = GetComponent<AudioSource>();
        colorOriginal = sprite.color;
        VidaActual = vidaMaxima;
        ActualizarIndicadores();
    }

    private void OnTriggerEnter2D(Collider2D otro) => ProcesarContacto(otro);

    private void OnTriggerStay2D(Collider2D otro) => ProcesarContacto(otro);

    private void ProcesarContacto(Collider2D otro)
    {
        if (!isActiveAndEnabled || VidaActual == 0 || Time.time < finInvulnerabilidad ||
            !otro.TryGetComponent(out EnemyPatrol2D enemigo) || enemigo.VidaActual == 0)
        {
            return;
        }

        VidaActual--;
        finInvulnerabilidad = Time.time + invulnerabilidad;
        ActualizarIndicadores();

        AudioClip sonido = VidaActual > 0 ? sonidoDaño : sonidoDerrota;
        if (sonido != null)
        {
            fuenteAudio.PlayOneShot(sonido);
        }
    }

    private void Update()
    {
        if (finInvulnerabilidad == 0f)
        {
            return;
        }

        float tiempoRestante = finInvulnerabilidad - Time.time;
        Color color = colorOriginal;
        if (VidaActual > 0 && tiempoRestante > 0f && Mathf.FloorToInt(tiempoRestante * 12f) % 2 == 1)
        {
            color.a *= 0.38f;
        }
        sprite.color = color;

        if (tiempoRestante <= 0f)
        {
            finInvulnerabilidad = 0f;
        }
    }

    private void OnDisable()
    {
        sprite.color = colorOriginal;
    }

    private void ActualizarIndicadores()
    {
        for (int i = 0; i < indicadores.Length; i++)
        {
            indicadores[i].sprite = i < VidaActual ? iconoLleno : iconoVacio;
        }
    }
}
