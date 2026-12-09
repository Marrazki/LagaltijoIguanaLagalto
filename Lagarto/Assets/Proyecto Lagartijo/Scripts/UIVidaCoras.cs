using UnityEngine;

public class UIVidaCorazones : MonoBehaviour
{
    public GameObject[] corazones;

    // Actualiza los corazones segun las vidas actuales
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
}