using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AddressableStreamer : MonoBehaviour
{
    [System.Serializable]
    public class ChunkInfo
    {
        public string addressableKey;
        public Vector3 worldPosition;
        public bool roomCleared = false;
        public List<string> deadEnemyIds = new List<string>(); // IDs muertos en esta sala

        [HideInInspector] public GameObject spawnedInstance;
        [HideInInspector] public bool isLoading = false;
    }

    [Header("Configuración")]
    public Transform playerTransform;
    public float loadDistance = 100f;
    public string enemyTag = "EnemigoFinal";
    public List<ChunkInfo> chunks = new List<ChunkInfo>();

    void Update()
    {
        if (playerTransform == null) return;

        foreach (var chunk in chunks)
        {
            float distance = Vector3.Distance(playerTransform.position, chunk.worldPosition);

            if (distance <= loadDistance)
            {
                if (chunk.spawnedInstance == null && !chunk.isLoading)
                    LoadChunk(chunk);
            }
            else
            {
                if (chunk.spawnedInstance != null)
                    UnloadChunk(chunk);
            }
        }
    }

    void LoadChunk(ChunkInfo chunk)
    {
        chunk.isLoading = true;

        AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(chunk.addressableKey, chunk.worldPosition, Quaternion.identity);

        handle.Completed += operation =>
        {
            chunk.isLoading = false;
            if (operation.Status == AsyncOperationStatus.Succeeded)
            {
                chunk.spawnedInstance = operation.Result;

                if (chunk.roomCleared)
                {
                    var room = chunk.spawnedInstance.GetComponent<FinalRoomManager>();
                    if (room != null) room.enabled = false;
                    RemoveEnemies(chunk.spawnedInstance);
                }
                else
                {
                    ApplyDeadEnemies(chunk);
                }
            }
        };
    }

    void ApplyDeadEnemies(ChunkInfo chunk)
    {
        if (chunk.deadEnemyIds == null || chunk.deadEnemyIds.Count == 0) return;

        foreach (Transform child in chunk.spawnedInstance.GetComponentsInChildren<Transform>(true))
        {
            if (child != null && child.CompareTag(enemyTag) && chunk.deadEnemyIds.Contains(child.name))
            {
                Destroy(child.gameObject);
            }
        }
    }

    public void MarkEnemyDead(GameObject chunkInstance, string enemyId)
    {
        foreach (var chunk in chunks)
        {
            if (chunk.spawnedInstance == chunkInstance)
            {
                if (!chunk.deadEnemyIds.Contains(enemyId))
                {
                    chunk.deadEnemyIds.Add(enemyId);
                    break;
                }
            }
        }
    }

    public void MarkChunkCleared(GameObject chunkInstance)
    {
        foreach (var chunk in chunks)
        {
            if (chunk.spawnedInstance == chunkInstance)
            {
                chunk.roomCleared = true;
                chunk.deadEnemyIds.Clear(); // Opcional: ya no hace falta conservar la lista
                break;
            }
        }
    }

    void RemoveEnemies(GameObject root)
    {
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            if (child != null && child.CompareTag(enemyTag))
                Destroy(child.gameObject);
        }
    }

    void UnloadChunk(ChunkInfo chunk)
    {
        if (chunk.spawnedInstance != null)
        {
            Addressables.ReleaseInstance(chunk.spawnedInstance);
            chunk.spawnedInstance = null;
        }
    }
}