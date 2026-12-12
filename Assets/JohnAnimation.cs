using UnityEngine;

[RequireComponent(typeof(Animator), typeof(JohnMovement), typeof(PlayerHealth))]
public class JohnAnimation : MonoBehaviour
{
    private Animator animador;
    private JohnMovement movimiento;
    private PlayerHealth vida;
    private string estadoActual;
    private float finDisparo;

    private void Awake()
    {
        animador = GetComponent<Animator>();
        movimiento = GetComponent<JohnMovement>();
        vida = GetComponent<PlayerHealth>();
    }

    public void RegistrarDisparo()
    {
        finDisparo = Time.time + (movimiento.EnMovimiento ? 0.26f : 0.16f);
    }

    private void LateUpdate()
    {
        string estado = ElegirEstado();
        if (estado != estadoActual)
        {
            estadoActual = estado;
            animador.Play(estado, 0, 0f);
        }
    }

    private string ElegirEstado()
    {
        if (vida.VidaActual == 0)
        {
            return "Derrota";
        }
        if (!movimiento.enabled)
        {
            return "Reposo";
        }
        if (!movimiento.EnSuelo)
        {
            return "Salto";
        }

        bool disparando = Time.time < finDisparo;
        if (movimiento.EnMovimiento)
        {
            return disparando ? "CarreraDisparo" : "Carrera";
        }
        return disparando ? "Disparo" : "Reposo";
    }
}
