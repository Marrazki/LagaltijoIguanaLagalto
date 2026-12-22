using UnityEngine;

public class Botones : MonoBehaviour
{
    //Al darle al boton jugar llevar a escena el juego final
    public void Jugar()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level Design");
    }

    //Al darle al boton salir cerrar el juego
    public void Salir()
    {
        Application.Quit();
    }
}
