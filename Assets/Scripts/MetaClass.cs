using UnityEngine;
using UnityEngine.SceneManagement;

public class MetaClass : MonoBehaviour
{
    public int nivelCompletado = 1;
    public string siguienteEscena;

    public void meta()
    {
        if (string.IsNullOrEmpty(siguienteEscena))
            return;

        PlayerPrefs.SetInt("level_select", nivelCompletado);
        int current_progress = PlayerPrefs.GetInt("current_progress");
        int level_select = PlayerPrefs.GetInt("level_select");

        if (level_select == 1 && current_progress < 1)
        {
            PlayerPrefs.SetInt("current_progress", 1);
        }
        else if (level_select == 2 && current_progress < 2)
        {
            PlayerPrefs.SetInt("current_progress", 2);
        }
        else if (level_select == 3 && current_progress < 3)
        {
            PlayerPrefs.SetInt("current_progress", 3);
        }
        else if (level_select == 4 && current_progress < 4)
        {
            PlayerPrefs.SetInt("current_progress", 4);
        }
        else if (level_select == 5 && current_progress < 5)
        {
            PlayerPrefs.SetInt("current_progress", 5);
        }

        PlayerPrefs.Save();
        SceneManager.LoadScene(siguienteEscena);
    }
}
