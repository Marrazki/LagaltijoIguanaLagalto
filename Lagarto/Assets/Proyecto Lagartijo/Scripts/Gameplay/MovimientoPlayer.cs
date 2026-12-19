using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class MovimientoPlayer : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float velocidadRotacion = 10f;
    public float fuerzaSalto = 5f;

    [SerializeField] Animator animador;
    static readonly int Avance = Animator.StringToHash("Avance");

    Rigidbody cuerpo;
    Camera camara;
    Vector3 normal = Vector3.up;
    Vector2 entrada;
    bool apoyado;
    float altura, ultimoSalto = -1f;
    int entorno;
    const QueryTriggerInteraction Solidos = QueryTriggerInteraction.Ignore;

    public bool Acercandose { get; private set; }

    void Awake()
    {
        cuerpo = GetComponent<Rigidbody>();
        camara = Camera.main;
        entorno = ~LayerMask.GetMask("Jugador");
        altura = GetComponent<BoxCollider>().size.y * Mathf.Abs(transform.lossyScale.y) / 2f + 0.015f;
    }

    public void OnMoveTeclado(InputValue valor)
    {
        entrada = Vector2.ClampMagnitude(valor.Get<Vector2>(), 1f);
        if (entrada.x > 0)
            animador.SetFloat("Avance", entrada.x);
        else
            animador.SetFloat("Avance", entrada.y);


    }

    public void OnSaltar(InputValue valor)
    {
        if (!valor.isPressed || (!apoyado && !Acercandose)) return;
        cuerpo.linearVelocity = Vector3.ProjectOnPlane(cuerpo.linearVelocity, normal) + normal * fuerzaSalto;
        ultimoSalto = Time.time;
        SoltarSuperficie();
    }

    public void SoltarSuperficie()
    {
        Acercandose = false;
        apoyado = false;
        cuerpo.useGravity = true;
        normal = Vector3.up;
    }

    void Update()
    {
        if (animador)
            animador.SetFloat(Avance, apoyado && !Acercandose ? entrada.magnitude : 0f, 0.1f, Time.deltaTime);
    }

    void FixedUpdate()
    {
        if (Acercandose || !camara) return;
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
    
    public void AcercarASuperficie(Vector3 punto, Vector3 normalSuperficie, float rapidez)
    {
        normal = normalSuperficie;
        cuerpo.useGravity = false;
        Orientar(Vector3.zero);
        Vector3 falta = punto + normal * altura - cuerpo.position;
        apoyado = falta.magnitude < 0.065f;
        Acercandose = !apoyado;
        cuerpo.linearVelocity = apoyado ? Vector3.zero
            : Vector3.ClampMagnitude(falta / Time.fixedDeltaTime, rapidez);
    }
}
