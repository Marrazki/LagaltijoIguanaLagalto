using Unity.VisualScripting;
using UnityEngine;

public class GrabBox : MonoBehaviour
{
    [Min(0.1f)] public float velAtraccion = 10f; //Como en 0 no funcionaría, se le pone un valor mínimo (no puede bajar de 0.1)
    [Min(0.1f)] public float minDist = 2f; //Distancia mínima
    [Range(0f, 1f)] public float amortSoltar = 0.4f; //Para que no salga disparada se frena un poco la inercia al despegarse

    Rigidbody rb;
    bool esAtraida;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>(); //Obtenemos el componente rigidbody
    }

    public void EmpezarAtraer()
    {
        esAtraida = true; //Cuando enganchemos la lengua, esto pasa a true
    }

    public void MoverA(Vector3 posJugador, float dt) //Función que atrae la caja (usando la posición del player y un deltaTime)
    {
        if (!esAtraida) return; //Si no atrae, sale de la función

        Vector3 ADestino = posJugador - transform.position; //Se calcula el vector de destino, restando la pos del jugador y la posición de la caja
        float dist = ADestino.magnitude; //Para la distancia, se obtiene el modulo

        if (dist <= minDist)
        {
            rb.linearVelocity = Vector3.zero; //Si la caja está más lejos no lo atrae
            return;
        }

        Vector3 dir = ADestino / dist; //Si hay distancia, se calcula un vector de dirección con módulo distancia
        Vector3 posNueva = transform.position + dir * Mathf.Min(velAtraccion * dt, dist - minDist); //Recalcula la posNueva cada frame, con un avance máximo sin superar dist - minDist

        if(rb.isKinematic)
        {
            transform.position = posNueva; //Se mueve normal si la caja es Kinematic (no tiene gravedad ni rota)
        }
        else
        {
            Vector3 velOptima = (posNueva - transform.position) / Mathf.Max(dt * 0.00001f); //En caso de no serlo, se le aplica la velocidad dividiendo la dist recorrida en el dt dado
            rb.linearVelocity = velOptima;
        }
    }

    public void Soltar()
    {
        if (!esAtraida) return; //Sale de la función cuando no atrae, una vez se ejecute esAtraida pasa a false
        esAtraida = false;

        if (!rb.isKinematic) //En caso de no ser Kinematic, a la linearVelocity (calculada de antes) se le aplica el amortiguador
        {
            rb.linearVelocity *= (1f - amortSoltar);
        }
    }
}
