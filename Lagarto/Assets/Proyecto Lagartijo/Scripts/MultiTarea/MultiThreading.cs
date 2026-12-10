using System.Diagnostics;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.Analytics;
public class ExerciseFive : MonoBehaviour
{
    [SerializeField] int iterationNum;
    float[] results;
    private void Awake()
    {
        results = new float[iterationNum];
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public async void OnClick()
    {
        double parallelTemp = await Task.Run(() =>
        {
            Stopwatch sw = Stopwatch.StartNew();
            Parallel.For(1, iterationNum, (i) =>
            {
                //results[i] = ej1.ResolveOperation(i);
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
                //results[i] = ej1.ResolveOperation(i);
                UnityEngine.Debug.Log($"Bucle normal con índice {i.ToString()} y valor {results[i]}");
            }
            sw.Stop();
            return sw.ElapsedMilliseconds;
        });
        UnityEngine.Debug.Log($"prueba finalizada en {sequenceTemp} milisegundos");
    }
}


