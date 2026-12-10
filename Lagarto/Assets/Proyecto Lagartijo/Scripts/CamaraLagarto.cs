using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraLagarto : MonoBehaviour
{
    public float sensibilidad = 0.14f;
    public float distancia = 3.2f;

    Camera vista;
    Vector2 raton;
    Vector3 arriba, frente;
    float inclinacion = -6f;
    int entorno;

    void Awake()
    {
        vista = Camera.main;
        arriba = transform.up;
        frente = transform.forward;
        entorno = ~LayerMask.GetMask("Jugador");
    }

    void OnEnable() => Cursor.lockState = CursorLockMode.Locked;
    void OnDisable() => Cursor.lockState = CursorLockMode.None;
    public void OnMirar(InputValue valor) => raton = valor.Get<Vector2>();

    void LateUpdate()
    {
        if (!vista) return;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;
        if (Cursor.lockState != CursorLockMode.Locked) raton = Vector2.zero;

        frente = Quaternion.FromToRotation(arriba, transform.up) * frente;
        arriba = transform.up;
        frente = Quaternion.AngleAxis(raton.x * sensibilidad, arriba) * frente;
        inclinacion = Mathf.Clamp(inclinacion - raton.y * sensibilidad, -86f, 86f);
        raton = Vector2.zero;

        Quaternion giro = Quaternion.LookRotation(frente, arriba) * Quaternion.Euler(inclinacion, 0f, 0f);
        Vector3 hombro = Limitar(transform.position, (arriba + Vector3.Cross(arriba, frente)) * 0.72f);
        vista.transform.SetPositionAndRotation(Limitar(hombro, giro * Vector3.back * distancia), giro);
    }

    Vector3 Limitar(Vector3 origen, Vector3 tramo)
    {
        if (Physics.SphereCast(origen, 0.12f, tramo.normalized, out var hit, tramo.magnitude, entorno,
            QueryTriggerInteraction.Ignore))
            return origen + tramo.normalized * Mathf.Max(0f, hit.distance - 0.025f);
        return origen + tramo;
    }

    void OnGUI()
    {
        if (!vista || Event.current.type != EventType.Repaint) return;
        Punto(4f, Color.black);
        Punto(2.5f, Color.white);
    }

    void Punto(float radio, Color color)
    {
        var rect = new Rect(Screen.width / 2f - radio, Screen.height / 2f - radio, radio * 2f, radio * 2f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, 0f, radio);
    }
}
