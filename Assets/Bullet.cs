using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float velocidad = 14f;
    [SerializeField] private float tiempoVida = 3f;
    [SerializeField] private GameObject efectoImpacto;

    private Rigidbody2D cuerpo;
    private bool impactoRegistrado;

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
        if (impactoRegistrado)
        {
            return;
        }

        bool esSuelo = otro.gameObject.layer == LayerMask.NameToLayer("Ground");
        if (!esSuelo &&
            (!otro.TryGetComponent(out EnemyPatrol2D enemigo) || !enemigo.RecibirImpacto()))
        {
            return;
        }

        impactoRegistrado = true;
        if (efectoImpacto != null)
        {
            GameObject efecto = Instantiate(efectoImpacto, transform.position, Quaternion.identity);
            Destroy(efecto, 0.3f);
        }
        Destroy(gameObject);
    }
}
