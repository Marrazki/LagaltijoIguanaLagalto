using UnityEngine;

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
        Cursor.lockState = CursorLockMode.None;

        if (canvasVictoria != null)
        {
            canvasVictoria.SetActive(true);
        }
    }
}