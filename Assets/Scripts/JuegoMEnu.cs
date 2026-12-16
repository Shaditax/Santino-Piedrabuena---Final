using UnityEngine;
using UnityEngine.SceneManagement;

public class JuegoMEnu : MonoBehaviour
{
public void IniciarJuego()
    {
        SceneManager.LoadScene("Game");
    }
    public void Menu()
    {
        SceneManager.LoadScene("Menu");
    }
}


