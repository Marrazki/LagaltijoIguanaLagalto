using UnityEngine;
using UnityEngine.InputSystem;

public class PuertaFinalJuego : MonoBehaviour
{
    public GameObject canvasVictoria;

    bool completado;

    void OnTriggerEnter(Collider other)
    {
        if (completado) return;
        if (!other.CompareTag("Player")) return;

        int enemigosRestantes = FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None).Length;
        if (enemigosRestantes > 0) return;

        completado = true;
        BloquearJugador(other.gameObject);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (canvasVictoria != null)
        {
            canvasVictoria.SetActive(true);
        }
    }

    void BloquearJugador(GameObject jugador)
    {
        PlayerInput input = jugador.GetComponent<PlayerInput>();
        if (input != null)
            input.enabled = false;

        LenguaLagarto lengua = jugador.GetComponent<LenguaLagarto>();
        if (lengua != null)
            lengua.enabled = false;

        MovimientoPlayer movimiento = jugador.GetComponent<MovimientoPlayer>();
        if (movimiento != null)
            movimiento.enabled = false;

        CamaraLagarto camara = jugador.GetComponent<CamaraLagarto>();
        if (camara != null)
            camara.enabled = false;

        Rigidbody rb = jugador.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }
}