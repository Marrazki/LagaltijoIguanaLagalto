using UnityEngine;

public class FinalRoomManager : MonoBehaviour
{
    [Tooltip("Tag de los enemigos dentro de esta sala")]
    public string enemyTag = "EnemigoFinal";

    private AddressableStreamer streamer;
    private int eneVivos;
    private bool cleared;

    private void Start()
    {
        streamer = FindFirstObjectByType<AddressableStreamer>();
        CountEnemies();
    }

    private void CountEnemies()
    {
        eneVivos = 0;
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child != null && child.CompareTag(enemyTag))
            {
                eneVivos++;
            }
        }
    }

    // Llama a esto desde el script de vida del enemigo cuando muera
    public void OnEnemyDied()
    {
        if (cleared) return;

        eneVivos--;
        if (eneVivos <= 0)
        {
            eneVivos = 0;
            cleared = true;
            Debug.Log($"[RoomManager] Sala limpiada: {name}", this);
            if (streamer != null)
            {
                streamer.MarkChunkCleared(gameObject);
            }
        }
    }
}