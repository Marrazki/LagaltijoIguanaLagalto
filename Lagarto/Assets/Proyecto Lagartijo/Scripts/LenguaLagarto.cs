using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(MovimientoPlayer))]
public class LenguaLagarto : MonoBehaviour
{
    [SerializeField] LineRenderer lengua;
    [SerializeField] Transform origenBoca;
    [SerializeField] Animator animador;
    static readonly int Lenguetazo = Animator.StringToHash("Lenguetazo");
    [Min(0.1f)] public float alcance = 12f;
    [Min(0.1f)] public float velocidadLengua = 22f;
    [Min(0.1f)] public float velocidadTiron = 12f;

    MovimientoPlayer movimiento;
    VidaPlayer vida;
    Rigidbody cuerpo;
    Camera camara;
    Vector3 punta;
    int entorno;
    readonly WaitForFixedUpdate pasoFisico = new WaitForFixedUpdate();
    const QueryTriggerInteraction Solidos = QueryTriggerInteraction.Ignore;
    Vector3 Boca => origenBoca ? origenBoca.position : lengua.transform.position;

    void Awake()
    {
        movimiento = GetComponent<MovimientoPlayer>();
        vida = GetComponent<VidaPlayer>();
        cuerpo = GetComponent<Rigidbody>();
        camara = Camera.main;
        if (!lengua) lengua = GetComponentInChildren<LineRenderer>();
        entorno = ~LayerMask.GetMask("Jugador");
    }

    public void OnDisparar(InputValue valor)
    {
        if (!valor.isPressed || !isActiveAndEnabled || !camara || !lengua || lengua.enabled) return;
        Cursor.lockState = CursorLockMode.Locked;
        if (animador) animador.SetTrigger(Lenguetazo);
        StartCoroutine(Disparar());
    }

    IEnumerator Disparar()
    {
        lengua.enabled = true;
        punta = Boca;
        if (Physics.Linecast(cuerpo.position, punta, out var roce, entorno, Solidos))
            punta = roce.point + roce.normal * 0.01f;

        // La mira elige la dirección. El impacto se comprueba desde la boca.
        Ray mira = camara.ViewportPointToRay(new Vector2(0.5f, 0.5f));
        float distancia = alcance + Vector3.Distance(mira.origin, punta);
        Vector3 objetivo = Physics.Raycast(mira, out var impacto, distancia, entorno, Solidos)
            ? impacto.point : mira.GetPoint(distancia);
        Vector3 direccion = (objetivo - punta).normalized;

        for (float recorrido = 0f; recorrido < alcance;)
        {
            float queda = Mathf.Min(alcance - recorrido, alcance - Vector3.Distance(Boca, punta));
            float paso = Mathf.Min(velocidadLengua * Time.fixedDeltaTime, queda);
            if (paso < 0.001f) break;
            if (Physics.Raycast(punta, direccion, out impacto, paso, entorno, Solidos))
            {
                if (impacto.collider.TryGetComponent<WeakPoint>(out var debil))
                {
                    debil.AlcanzadoPorLengua();
                    punta = impacto.point;
                    break;
                }
                if (impacto.collider.CompareTag("Enemigo") || impacto.collider.GetComponentInParent<EnemyMovement>() != null)
                {
                    if (vida != null) vida.RecibirDano(1);
                    punta = impacto.point;
                    break;
                }
                if (impacto.collider.CompareTag("Obstaculo"))
                {
                    punta = impacto.point;
                    break;
                }
                if (impacto.collider.TryGetComponent<GrabBox>(out var caja) || (caja = impacto.collider.GetComponentInParent<GrabBox>()) != null)
                {
                    yield return TraerCaja(impacto, caja);
                    yield break;
                }
                yield return Tirar(impacto);
                break;
            }
            punta += direccion * paso;
            recorrido += paso;
            yield return pasoFisico;
        }

        float largo = Mathf.Min(alcance, Vector3.Distance(punta, Boca));
        while (largo > 0f)
        {
            largo = Mathf.Max(0f, largo - velocidadLengua * Time.fixedDeltaTime);
            punta = Vector3.MoveTowards(Boca, punta, largo);
            yield return pasoFisico;
        }
        lengua.enabled = false;
    }

    IEnumerator Tirar(RaycastHit impacto)
    {
        Collider superficie = impacto.collider;
        if (!superficie) yield break;
        Vector3 punto = superficie.transform.InverseTransformPoint(impacto.point);
        Vector3 lado = superficie.transform.InverseTransformDirection(impacto.normal);
        float limite = Time.time + Vector3.Distance(cuerpo.position, impacto.point) / velocidadTiron + 0.75f;
        do
        {
            if (!superficie || !superficie.enabled || !superficie.gameObject.activeInHierarchy || Time.time >= limite)
            {
                movimiento.SoltarSuperficie();
                yield break;
            }
            punta = superficie.transform.TransformPoint(punto);
            movimiento.AcercarASuperficie(punta, superficie.transform.TransformDirection(lado), velocidadTiron);
            if (movimiento.Acercandose) yield return pasoFisico;
        } while (movimiento.Acercandose);
    }

    void LateUpdate()
    {
        if (!lengua || !lengua.enabled) return;
        lengua.SetPosition(0, Boca);
        lengua.SetPosition(1, movimiento.Acercandose ? punta : Vector3.MoveTowards(Boca, punta, alcance));
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (lengua) lengua.enabled = false;
        if (movimiento && movimiento.Acercandose) movimiento.SoltarSuperficie();
    }

    public IEnumerator TraerCaja(RaycastHit impact, GrabBox box)
    {
        Transform daBox = box.transform;
        Vector3 boxLocalPoint = daBox.InverseTransformPoint(impact.point); //Guarda la posición de la caja en la que se engancha la lengua
        float limit = Time.time + 2.5f; //Si algo bloquea el trayecto no se atasca (en forma de timer)

        box.EmpezarAtraer(); //Comienza la atracción

        while (box && box.gameObject.activeInHierarchy && Time.time < limit) //Mientras la caja exista y el timer no llegue a limit
        {
            punta = daBox.TransformPoint(boxLocalPoint); //La lengua se mantiene pegada a la caja

            Vector3 destinoProxJugador = cuerpo.position + (cuerpo.position - daBox.position).normalized * box.minDist; //Calcula el vector que seguirá la caja
            box.MoverA(destinoProxJugador, Time.fixedDeltaTime); //Se usa moverA para desplazarla 
            
            float actualDist = Vector3.Distance(daBox.position, cuerpo.position); //Distancia que la caja recorre
            float largoQueQueda = Vector3.Distance(punta, Boca); //Distancia que va disminuyendo conforme la caja llega

            if (actualDist <= box.minDist + 0.1f || largoQueQueda <= 0.15f) break; //Si las distancias son mayores que estos mínimos, rompe el bucle
            yield return pasoFisico; //Espera al siguiente paso de física y sigue por la sig línea
        }

        box.Soltar(); //La caja llega al destino: se detiene

        float largo = Mathf.Min(alcance, Vector3.Distance(punta, Boca)); //Mide el largo de la lengua una vez suelta la caja
        while (largo > 0f) //Si es más que 0
        {
            largo = Mathf.Max(0f, largo - velocidadLengua * Time.fixedDeltaTime); //Se recalcula el largo según el tiempo
            punta = Vector3.MoveTowards(Boca, punta, largo); //La va recogiendo
            yield return pasoFisico; //Y espera al sig paso
        }

        lengua.enabled = false; //Desactiva la lengua
    }
}