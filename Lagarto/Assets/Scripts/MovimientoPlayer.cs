using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class MovimientoPlayer : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float velocidadRotacion = 10f;
    public float fuerzaSalto = 5f;

    [Header("Lengua")]
    [Min(0.1f)] public float alcance = 12f;
    [Min(0.1f)] public float velocidadLengua = 22f;
    [Min(0.1f)] public float velocidadTiron = 12f;

    Rigidbody cuerpo;
    Camera camara;
    LineRenderer lengua;
    Vector3 normal = Vector3.up, punta;
    Vector2 entrada;
    bool apoyado, tirando;
    float altura, ultimoSalto = -1f;
    int entorno;
    readonly WaitForFixedUpdate pasoFisico = new WaitForFixedUpdate();
    const QueryTriggerInteraction Solidos = QueryTriggerInteraction.Ignore;
    Vector3 Boca => lengua.transform.position;

    void Awake()
    {
        cuerpo = GetComponent<Rigidbody>();
        camara = Camera.main;
        lengua = GetComponentInChildren<LineRenderer>();
        entorno = ~LayerMask.GetMask("Jugador");
        altura = GetComponent<BoxCollider>().size.y * Mathf.Abs(transform.lossyScale.y) / 2f + 0.015f;
    }

    public void OnMoveTeclado(InputValue valor) => entrada = Vector2.ClampMagnitude(valor.Get<Vector2>(), 1f);

    public void OnSaltar(InputValue valor)
    {
        if (!valor.isPressed || (!apoyado && !tirando)) return;
        cuerpo.linearVelocity = Vector3.ProjectOnPlane(cuerpo.linearVelocity, normal) + normal * fuerzaSalto;
        ultimoSalto = Time.time;
        tirando = false;
        apoyado = false;
        cuerpo.useGravity = true;
        normal = Vector3.up;
    }

    void FixedUpdate()
    {
        if (tirando || !camara) return;
        bool toca = Physics.Raycast(cuerpo.position, -normal, out var suelo, altura + 0.13f, entorno, Solidos);
        apoyado = toca && Vector3.Dot(suelo.normal, normal) > 0.8f
            && Time.time - ultimoSalto > 0.15f && (apoyado || cuerpo.linearVelocity.y <= 0.1f);
        normal = apoyado ? suelo.normal : Vector3.up;
        cuerpo.useGravity = !apoyado;

        // Las teclas mueven al lagarto por la cara que tiene bajo las patas.
        Vector3 derecha = Vector3.ProjectOnPlane(camara.transform.right, normal).normalized;
        Vector3 frente = Vector3.Cross(derecha, normal);
        Vector3 paso = (derecha * entrada.x + frente * entrada.y) * velocidad;
        if (apoyado)
        {
            float ajuste = Mathf.Clamp((altura - suelo.distance) / Time.fixedDeltaTime, -4f, 4f);
            Vector3 plataforma = suelo.rigidbody ? suelo.rigidbody.GetPointVelocity(suelo.point) : Vector3.zero;
            cuerpo.linearVelocity = plataforma + paso + normal * ajuste;
        }
        else
        {
            Vector3 horizontal = Vector3.ProjectOnPlane(cuerpo.linearVelocity, Vector3.up);
            cuerpo.linearVelocity = Vector3.MoveTowards(horizontal, paso, 9f * Time.fixedDeltaTime)
                + Vector3.up * cuerpo.linearVelocity.y;
        }
        Orientar(paso);
    }

    void Orientar(Vector3 frente)
    {
        if (frente.sqrMagnitude < 0.001f)
            frente = Quaternion.FromToRotation(transform.up, normal) * transform.forward;
        cuerpo.MoveRotation(Quaternion.RotateTowards(cuerpo.rotation, Quaternion.LookRotation(frente, normal),
            velocidadRotacion * Mathf.Rad2Deg * Time.fixedDeltaTime));
    }

    public void OnDisparar(InputValue valor)
    {
        if (!valor.isPressed || !camara || lengua.enabled) return;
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
                if (impacto.collider.TryGetComponent<WeakPoint>(out var debil)) //busca el componente tipo WeakPoint (script del p debil) del collider que la lengua ha enganchado, si lo encuentra guarda una variable de tipo WeakPoint con nombre debil
                {
                    debil.AlcanzadoPorLengua();
                    punta = impacto.point;
                    break; // Sale del bucle de avance y pasa directo a recoger la lengua
                }
                if (impacto.collider.GetComponentInParent<EnemyMovement>() != null)
                {
                    punta = impacto.point;
                    break; // La lengua choca, llega hasta impacto.point y se recoge sin tirar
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
        Vector3 punto = superficie.transform.InverseTransformPoint(impacto.point);
        Vector3 lado = superficie.transform.InverseTransformDirection(impacto.normal);
        float limite = Time.time + Vector3.Distance(cuerpo.position, impacto.point) / velocidadTiron + 0.75f;
        tirando = true;
        apoyado = false;
        cuerpo.useGravity = false;
        while (tirando && superficie && superficie.enabled && superficie.gameObject.activeInHierarchy && Time.time < limite)
        {
            punta = superficie.transform.TransformPoint(punto);
            normal = superficie.transform.TransformDirection(lado);
            Vector3 falta = punta + normal * altura - cuerpo.position;
            Orientar(Vector3.zero);
            if (falta.magnitude < 0.065f)
            {
                apoyado = true;
                cuerpo.linearVelocity = Vector3.zero;
                break;
            }
            cuerpo.linearVelocity = Vector3.ClampMagnitude(falta / Time.fixedDeltaTime, velocidadTiron);
            yield return pasoFisico;
        }
        tirando = false;
        if (!apoyado) { normal = Vector3.up; cuerpo.useGravity = true; }
    }

    void LateUpdate()
    {
        if (!lengua.enabled) return;
        lengua.SetPosition(0, Boca);
        lengua.SetPosition(1, tirando ? punta : Vector3.MoveTowards(Boca, punta, alcance));
    }
}
