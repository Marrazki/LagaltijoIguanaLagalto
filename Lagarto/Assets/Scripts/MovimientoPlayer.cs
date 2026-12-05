
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoPlayer : MonoBehaviour
{
    Vector2 moveInput;

    public float velocidad = 5f;
    public float velocidadRotacion = 10f;

    void Update()
    {
        Vector3 movimiento = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        // Mover al personaje
        transform.position += movimiento * velocidad * Time.deltaTime;

        // Girar hacia la dirección del movimiento
        if (movimiento.sqrMagnitude > 0.01f)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(movimiento);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotacionObjetivo,
                velocidadRotacion * Time.deltaTime
            );
        }
    }

    public void OnMoveTeclado(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
}
