using UnityEngine;

[DefaultExecutionOrder(10)]
[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxBackground2D : MonoBehaviour
{
    [SerializeField] private Camera camara;
    [SerializeField, Range(0f, 1f)] private float desplazamiento = 0.12f;
    [SerializeField, Min(0f)] private float desplazamientoMaximo = 2f;

    private float inicioCamaraX;
    private float anchoSprite;
    private Vector3 escalaOriginal;

    private void Awake()
    {
        inicioCamaraX = camara.transform.position.x;
        anchoSprite = GetComponent<SpriteRenderer>().sprite.bounds.size.x;
        escalaOriginal = transform.localScale;
    }

    private void LateUpdate()
    {
        float centroX = camara.transform.position.x;
        float ajusteX = Mathf.Clamp((centroX - inicioCamaraX) * desplazamiento,
            -desplazamientoMaximo, desplazamientoMaximo);
        Vector3 posicion = transform.position;
        posicion.x = centroX - ajusteX;
        transform.position = posicion;

        float anchoVisible = 2f * camara.orthographicSize * camara.aspect;
        float anchoNecesario = anchoVisible + 2f * desplazamientoMaximo;
        float escala = Mathf.Max(1f, anchoNecesario / (anchoSprite * escalaOriginal.x));
        transform.localScale = new Vector3(
            escalaOriginal.x * escala, escalaOriginal.y * escala, escalaOriginal.z);
    }
}
