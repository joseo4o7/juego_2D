using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator), typeof(AudioSource))]
public class EnemyPatrol2D : MonoBehaviour
{
    [SerializeField, Min(1)] private int vidaMaxima = 3;
    [SerializeField, Min(0.1f)] private float velocidad = 1.45f;
    [SerializeField, Min(0.1f)] private float alcancePatrulla = 1.65f;
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private AudioClip sonidoMuerte;

    private Rigidbody2D cuerpo;
    private BoxCollider2D zonaContacto;
    private SpriteRenderer sprite;
    private Animator animador;
    private AudioSource fuenteAudio;
    private Color colorOriginal;
    private float origenX;
    private float direccion = 1f;
    private float finDestello;

    public int VidaActual { get; private set; }

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        zonaContacto = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
        fuenteAudio = GetComponent<AudioSource>();
        colorOriginal = sprite.color;
        origenX = cuerpo.position.x;
        VidaActual = vidaMaxima;
    }

    private void FixedUpdate()
    {
        if (VidaActual == 0)
        {
            return;
        }

        Vector2 pies = cuerpo.position;
        float paso = velocidad * Time.fixedDeltaTime;
        float semiancho = zonaContacto.bounds.extents.x;
        Vector2 siguiente = pies + Vector2.right * (direccion * paso);
        Vector2 bordeSiguiente = siguiente + new Vector2(direccion * semiancho, 0.08f);

        bool sinSuelo = !Physics2D.Raycast(bordeSiguiente, Vector2.down, 0.2f, capaSuelo);
        bool hayPared = Physics2D.Raycast(pies + Vector2.up * zonaContacto.offset.y,
            Vector2.right * direccion, semiancho + paso, capaSuelo);

        if (Mathf.Abs(siguiente.x - origenX) > alcancePatrulla || sinSuelo || hayPared)
        {
            direccion = -direccion;
            sprite.flipX = direccion < 0f;
            return;
        }

        cuerpo.MovePosition(siguiente);
    }

    private void Update()
    {
        if (finDestello > 0f && Time.time >= finDestello)
        {
            sprite.color = colorOriginal;
            finDestello = 0f;
        }
    }

    public bool RecibirImpacto()
    {
        if (VidaActual == 0)
        {
            return false;
        }

        VidaActual--;
        if (VidaActual > 0)
        {
            sprite.color = new Color(1f, 0.55f, 0.55f);
            finDestello = Time.time + 0.10f;
            return true;
        }

        zonaContacto.enabled = false;
        cuerpo.linearVelocity = Vector2.zero;
        sprite.color = colorOriginal;
        sprite.flipX = direccion < 0f;
        animador.Play("Muerte", 0, 0f);
        if (sonidoMuerte != null)
        {
            fuenteAudio.PlayOneShot(sonidoMuerte);
        }
        Destroy(gameObject, 0.75f);
        return true;
    }
}
