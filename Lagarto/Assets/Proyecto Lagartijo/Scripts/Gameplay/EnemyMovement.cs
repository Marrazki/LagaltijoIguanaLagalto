using UnityEngine;

public class EnemyMovement : MonoBehaviour //Script que mueve al enemigo y lo mata si la variable "derrotado" se activa (la forma de matarlo se maneja en otro script)
{
    [Header("Recorrido sobre el suelo")]
    public Transform pA; //El enemigo se mueve en una línea recta de extremos A y B, con vel x, yendo y volviendo cada vez.
    public Transform pB;
    public float vel = 3f;
    public float margenLlegada = 0.05f; //Margen sobre el cual llega a A o B para que cambie de dirección
    public bool girar = true; //Orienta al enemigo cuando cambia de dirección
    [Header("Detección del jugador")]
    [Min(0f)] public float distanciaDeteccion = 5f;

    [Header("Puntos débiles")]
    [Min(1)] public int weakPointsRestantes = 1;

    GameObject jugador;
    Collider col;
    Vector3 posicionDetectada;
    bool yendoAPosicionDetectada;

    Transform objActual; //Tras llegar a A/B, fijará el otro punto como objetivo para ir hacia él
    bool derrotado;

    void Start()
    {
        objActual = pB; //Empieza en A y va hacia B
        jugador = GameObject.FindWithTag("Player");
        foreach (Collider c in GetComponents<Collider>())
        {
            if (!c.isTrigger)
            {
                col = c;
                break;
            }
        }
    }

    void FixedUpdate()
    {
        if (derrotado) return;

        if (!yendoAPosicionDetectada && jugador != null &&
            Vector3.Distance(transform.position, jugador.transform.position) <= distanciaDeteccion)
        {
            // Guarda dónde estaba el jugador en este momento.
            posicionDetectada = jugador.transform.position;
            yendoAPosicionDetectada = true;
        }

        Vector3 destino;
        if (yendoAPosicionDetectada)
        {
            destino = posicionDetectada;
        }
        else
        {
            if (!pA || !pB || !objActual) return;
            destino = objActual.position;
        }
        destino.y = transform.position.y; // El enemigo se mueve sobre el suelo.
        Vector3 desplazamiento = destino - transform.position;

        if (!yendoAPosicionDetectada && desplazamiento.magnitude <= margenLlegada)
        {
            objActual = (objActual == pA) ? pB : pA; //Alterna este destino al punto opuesto (de A a B o de B a A)
            return;
        }

        Vector3 direccion = desplazamiento.normalized;
        Vector3 siguientePos = Vector3.MoveTowards(transform.position, destino, vel * Time.fixedDeltaTime);

        if (yendoAPosicionDetectada && !HaySuelo(siguientePos))
        {
            yendoAPosicionDetectada = false;
            return;
        }

        transform.position = siguientePos;

        if (yendoAPosicionDetectada && transform.position == destino)
        {
            yendoAPosicionDetectada = false; // Al llegar, puede volver a detectar al jugador.
        }

        if (girar && direccion.sqrMagnitude > 0.0001f) //Función que rota al enemigo (si puede girar y la magn. del vector a la 2 es mayor que 0.0001)
        {
            Quaternion rotacionDeseada = Quaternion.LookRotation(direccion, Vector3.up); //Guarda una rotación hacia dirección con Y como eje de giro
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotacionDeseada, 720f * Time.fixedDeltaTime); //Rota desde la rot actual a la deseada en 720º/s como minimo
        }
    }

    bool HaySuelo(Vector3 posicion)
    {
        float yOrigen = col != null ? col.bounds.min.y + 0.2f : posicion.y - 0.8f;
        Vector3 origen = new Vector3(posicion.x, yOrigen, posicion.z);
        RaycastHit[] hits = Physics.RaycastAll(origen, Vector3.down, 0.7f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (!hit.transform.IsChildOf(transform) && !hit.collider.CompareTag("Player"))
                return true;
        }
        return false;
    }

    public void RegistrarGolpeWeakPoint()
    {
        if (derrotado) return;
        weakPointsRestantes--;
        if (weakPointsRestantes <= 0)
        {
            Derrotar();
        }
    }

    public void Derrotar() //Función que mata a nuestro enemigo
    {
        if (derrotado) return; //Necesita condiciones externas del script de punto débil
        derrotado = true;

        FinalRoomManager room = GetComponentInParent<FinalRoomManager>();
        AddressableStreamer streamer = FindFirstObjectByType<AddressableStreamer>();

        if (streamer != null && room != null)
        {
            streamer.MarkEnemyDead(room.gameObject, gameObject.name);
        }

        if (room != null)
        {
            room.OnEnemyDied();
        }
        //Y el enemigo c muere :v
        gameObject.SetActive(false);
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