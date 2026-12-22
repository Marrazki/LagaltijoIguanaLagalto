using TMPro;
using UnityEngine;

public class UIVidaCoras : MonoBehaviour
{
    public GameObject[] corazones;
    public TextMeshProUGUI textoEnemigos;
    public GameObject puertaFinal;
    public AddressableStreamer streamer;

    void Update()
    {
        ActualizarTextoEnemigos();
    }

    public void ActualizarCorazones(int vidasActuales)
    {
        if (corazones == null) return;

        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] != null)
            {
                corazones[i].SetActive(i < vidasActuales);
            }
        }
    }

    public void ActualizarTextoEnemigos()
    {
        int enemigosRestantes = FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None).Length;
        if (streamer != null)
        {
            enemigosRestantes += streamer.GetUnloadedEnemiesCount();
        }

        if (textoEnemigos != null)
        {
            if (enemigosRestantes == 0)
            {
                textoEnemigos.text = "HAS GANADO (ve a la salida)";
            }
            else
            {
                textoEnemigos.text = "Enemigos restantes: " + enemigosRestantes;
            }
        }

        if (puertaFinal != null)
        {
            puertaFinal.SetActive(enemigosRestantes == 0);
        }
    }
}