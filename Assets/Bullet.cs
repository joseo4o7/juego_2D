using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float velocidad = 14f;
    [SerializeField] private float tiempoVida = 3f;

    private Rigidbody2D cuerpo;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        Destroy(gameObject, tiempoVida);
    }

    public void Lanzar(float direccion)
    {
        cuerpo.linearVelocity =
            new Vector2(direccion * velocidad, 0f);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.gameObject.layer ==
            LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
