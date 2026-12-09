using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(MovimientoPlayer))]
public class LenguaLagarto : MonoBehaviour
{
    [SerializeField] LineRenderer lengua;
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
    Vector3 Boca => lengua.transform.position;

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
                //if (impacto.collider.TryGetComponent<GrabBox>(out var caja) || (caja = impacto.collider.GetComponentInParent<GrabBox>()) != null)
                //{
                //    yield return TraerCaja(impacto, caja);
                //    yield break;
                //}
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


}