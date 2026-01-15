using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonManager : MonoBehaviour
{
    // Botón de INICIAR
    public void IniciarJuego()
    {
        SceneManager.LoadScene("Nivel_Raúl");
    }

    // Botón de SALIR
    public void SalirJuego()
    {
        Application.Quit();
        Debug.Log("Has salido del juego");
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene("Nivel_Raúl");
    }

    public void VolverMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
