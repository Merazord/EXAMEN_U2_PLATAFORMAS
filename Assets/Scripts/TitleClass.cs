using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleClass : MonoBehaviour
{
    public void botonNewGame()
    {
        PlayerPrefs.SetInt("current_progress", 0);
        PlayerPrefs.SetInt("level_select", 1);
        PlayerPrefs.SetInt("vidas", 5);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Mapa");
    }

    public void botonContinue()
    {
        if (!PlayerPrefs.HasKey("current_progress"))
        {
            botonNewGame();
            return;
        }

        if (PlayerPrefs.GetInt("vidas", 5) <= 0)
        {
            PlayerPrefs.SetInt("vidas", 5);
            PlayerPrefs.Save();
        }
        SceneManager.LoadScene("Mapa");
    }

    public void botonPantallaTitulo()
    {
        SceneManager.LoadScene("Inicio");
    }
}
