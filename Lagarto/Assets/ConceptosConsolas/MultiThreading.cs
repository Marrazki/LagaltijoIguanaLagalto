using System.Diagnostics;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Analytics;
public class MultiThreading : MonoBehaviour
{
    public int iterationNum;

    float[] results;
    float[] updatedResults;

    private void Awake()
    {
        results = new float[iterationNum]; 
        updatedResults = new float[iterationNum];
        for (int i = 0; i < iterationNum; i++)
        {
            results[i] = Random.Range(1f, 999f);
        }
    }

    private void Start()
    {
        OnBGExecute();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public async void OnBGExecute()
    {
        
        double parallelTemp = await Task.Run(() =>
        {
            Stopwatch sw = Stopwatch.StartNew();
            Parallel.For(1, iterationNum, (i) =>
            {
                float numero = (-i + (Mathf.Sqrt(i * i - 4 * iterationNum * 3) / 2 * iterationNum));
                updatedResults[i] = results[i] + numero;
                UnityEngine.Debug.Log($"Bucle paralelo con índice {i.ToString()} y valor {results[i]}");
            });
            sw.Stop();
            return sw.ElapsedMilliseconds;
        });
        UnityEngine.Debug.Log($"prueba finalizada en {parallelTemp} milisegundos");
        double sequenceTemp = await Task.Run(() =>
        {
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < iterationNum; i++)
            {
                float numero = (-i + (Mathf.Sqrt(i * i - 4 * iterationNum * 3) / 2 * iterationNum));
                updatedResults[i] = results[i] + numero;
                UnityEngine.Debug.Log($"Bucle normal con índice {i.ToString()} y valor {updatedResults[i]}");
            }
            sw.Stop();
            return sw.ElapsedMilliseconds;
        });
        UnityEngine.Debug.Log($"prueba finalizada en {sequenceTemp} milisegundos");
    }
}


