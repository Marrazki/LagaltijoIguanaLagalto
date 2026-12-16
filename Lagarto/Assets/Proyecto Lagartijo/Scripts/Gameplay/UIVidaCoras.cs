using TMPro;
using UnityEngine;

public class UIVidaCorazones : MonoBehaviour
{
    public GameObject[] corazones;
    public TextMeshProUGUI textoEnemigos;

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
        if (textoEnemigos == null) return;

        int enemigosRestantes = FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None).Length;
        textoEnemigos.text = "Enemigos restantes: " + enemigosRestantes;
    }
}