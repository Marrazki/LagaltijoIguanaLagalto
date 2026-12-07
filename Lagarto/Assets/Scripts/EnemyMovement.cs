using UnityEngine;

public class EnemyMovement : MonoBehaviour //Script que mueve al enemigo y lo mata si la variable "derrotado" se activa (la forma de matarlo se maneja en otro script)
{
    [Header("Recorrido sobre el suelo")] 
    public Transform pA; //El enemigo se mueve en una línea recta de extremos A y B, con vel x, yendo y volviendo cada vez.
    public Transform pB;
    public float vel = 3f;
    public float margenLlegada = 0.05f; //Margen sobre el cual llega a A o B para que cambie de dirección
    public bool girar = true; //Orienta al enemigo cuando cambia de dirección
     
    Transform objActual; //Tras llegar a A/B, fijará el otro punto como objetivo para ir hacia él
    bool derrotado; 

    void Start()
    {
        objActual = pB; //Empieza en A y va hacia B
    }

    void FixedUpdate()
    {
        if (derrotado || !pA || !pB || !objActual) return; 

        // Mantiene la altura actual (Y) del enemigo para seguir una línea sobre el suelo
        // Calcula el destino al que el enemigo tiene que ir en base a A y B, y el desplazamiento que tiene que seguir.
        Vector3 destino = new Vector3(objActual.position.x, transform.position.y, objActual.position.z);
        Vector3 desplazamiento = destino - transform.position;

        if (desplazamiento.magnitude <= margenLlegada) //Si llega al destino
        {
            objActual = (objActual == pA) ? pB : pA; //Alterna este destino al punto opuesto (de A a B o de B a A)
            return;
        }

        Vector3 direccion = desplazamiento.normalized; //Se normaliza el vector de desplazamiento para sacar la dir de movimiento que el enemigo seguirá pa siempre
        Vector3 siguientePos = transform.position + direccion * (vel * Time.fixedDeltaTime); 
        transform.position = siguientePos; //Calcula el movimiento por cada frame, sacando la pos siguiente en cada uno y moviéndolo allí

        if (girar && direccion.sqrMagnitude > 0.0001f) //Función que rota al enemigo (si puede girar y la magn. del vector a la 2 es mayor que 0.0001)
        {
            Quaternion rotacionDeseada = Quaternion.LookRotation(direccion, Vector3.up); //Guarda una rotación hacia dirección con Y como eje de giro
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotacionDeseada, 720f * Time.fixedDeltaTime); //Rota desde la rot actual a la deseada en 720º/s como minimo
        }
    }

    public void Derrotar() //Función que mata a nuestro enemigo
    {
        if (derrotado) return; //Necesita condiciones externas del script de punto débil
        derrotado = true; //Derrotado pasa a verdad

        //Y el enemigo c muere :v
        Destroy(gameObject);
    }

    void OnDrawGizmos() //Esta función solo sirve para ver como se mueve un enemigo en la escena, no el juego
    {
        if (!pA || !pB) return; //Si no hay puntos definidos no dibuja nada
        Gizmos.color = Color.yellow; //Color
        Gizmos.DrawLine(pA.position, pB.position); //Se traza una línea de pA a pB
        Gizmos.DrawSphere(pA.position, 0.15f); //Y unas esferitas en los propios puntos de radio 0.15
        Gizmos.DrawSphere(pB.position, 0.15f);
    }
}
