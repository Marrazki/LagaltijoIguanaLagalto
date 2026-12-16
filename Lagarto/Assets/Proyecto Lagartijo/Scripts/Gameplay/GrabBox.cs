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

    public void MoverA(Vector3 posicionJugador, float dt)
    {
        if (!esAtraida) return;

        float pasoSeguro = Mathf.Clamp(dt, 0f, 0.05f);

        Vector3 planoOrigen = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 planoJugador = new Vector3(posicionJugador.x, 0f, posicionJugador.z);
        Vector3 toPlayer = planoJugador - planoOrigen;
        float distancia = toPlayer.magnitude;

        if (distancia <= minDist) return;

        Vector3 direccion = toPlayer / distancia;
        float paso = Mathf.Min(velAtraccion * pasoSeguro, distancia - minDist);
        Vector3 nuevaPos = transform.position + direccion * paso;

        if (rb && rb.isKinematic)
        {
            rb.MovePosition(nuevaPos);
        }    
        else
        {
            transform.position = nuevaPos;
        }
            
    }

    public void Soltar()
    {
        if (!esAtraida) return; //Sale de la función cuando no atrae, una vez se ejecute esAtraida pasa a false
        esAtraida = false;

        if (!rb) return;
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        if (!rb.isKinematic) //En caso de no ser Kinematic, a la linearVelocity (calculada de antes) se le aplica el amortiguador
        {
            rb.linearVelocity *= (1f - amortSoltar);
        }
    }
}
