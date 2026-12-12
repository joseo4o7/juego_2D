using UnityEngine;
using UnityEngine.InputSystem;

public class JohnShooting : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private SpriteRenderer spritePersonaje;
    [SerializeField] private float intervaloDisparo = 0.25f;

    [Header("Sonido")]
    [SerializeField] private AudioClip sonidoDisparo;

    private AudioSource fuenteAudio;
    private JohnAnimation animacion;
    private float proximoDisparo;
    private Vector3 posicionOriginal;

    private void Awake()
    {
        fuenteAudio = GetComponent<AudioSource>();
        animacion = GetComponent<JohnAnimation>();

        if (firePoint != null)
        {
            posicionOriginal = firePoint.localPosition;
        }
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;

        if (teclado == null || firePoint == null ||
            spritePersonaje == null || bulletPrefab == null)
        {
            return;
        }

        float direccion = spritePersonaje.flipX ? -1f : 1f;

        firePoint.localPosition = new Vector3(
            Mathf.Abs(posicionOriginal.x) * direccion,
            posicionOriginal.y,
            posicionOriginal.z
        );

        if (teclado.fKey.isPressed &&
            Time.time >= proximoDisparo)
        {
            Disparar(direccion);
            proximoDisparo = Time.time + intervaloDisparo;
        }
    }

    private void Disparar(float direccion)
    {
        Bullet bala = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        bala.Lanzar(direccion);
        if (animacion != null)
        {
            animacion.RegistrarDisparo();
        }

        if (fuenteAudio != null && sonidoDisparo != null)
        {
            fuenteAudio.PlayOneShot(sonidoDisparo);
        }
    }
}
