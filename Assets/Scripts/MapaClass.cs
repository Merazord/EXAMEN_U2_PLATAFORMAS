using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapaClass : MonoBehaviour
{
    public GameObject flagLevel1, flagLevel2, flagLevel3, flagLevel4, flagLevel5;
    public TextMeshProUGUI nombreNivel;
    public AudioClip sonidoPaso, sonidoEntrada;
    AudioSource audioMapa;
    float terminaSonidoEntrada;
    int current_progress;
    int level_select;
    Animator animator;
    bool entrando;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioMapa = GetComponent<AudioSource>();
        current_progress = Mathf.Clamp(PlayerPrefs.GetInt("current_progress"), 0, 5);
        flagLevel1.SetActive(current_progress >= 1);
        flagLevel2.SetActive(current_progress >= 2);
        flagLevel3.SetActive(current_progress >= 3);
        flagLevel4.SetActive(current_progress >= 4);
        flagLevel5.SetActive(current_progress >= 5);
        seleccionar(Mathf.Min(current_progress + 1, 5));
    }

    void Update()
    {
        if (entrando)
            return;
        if (Input.GetKeyDown(KeyCode.LeftArrow) && level_select > 1)
        {
            seleccionar(level_select - 1);
            if (audioMapa != null && sonidoPaso != null)
                audioMapa.PlayOneShot(sonidoPaso, .23f);
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) && level_select < Mathf.Min(current_progress + 1, 5))
        {
            seleccionar(level_select + 1);
            if (audioMapa != null && sonidoPaso != null)
                audioMapa.PlayOneShot(sonidoPaso, .23f);
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            entrando = true;
            if (audioMapa != null && sonidoEntrada != null)
            {
                audioMapa.PlayOneShot(sonidoEntrada, .24f);
                terminaSonidoEntrada = Time.time + sonidoEntrada.length;
            }
            animator.SetTrigger("enter");
        }
    }

    void seleccionar(int nivel)
    {
        level_select = nivel;
        transform.position = new Vector2(-5.5f + (nivel - 1) * 3f, 1.8f);
        if (nombreNivel != null)
            nombreNivel.SetText("Nivel " + nivel);
    }

    public void enterLevel()
    {
        float espera = terminaSonidoEntrada - Time.time;
        if (espera > 0f)
            Invoke(nameof(cargarNivel), espera);
        else
            cargarNivel();
    }

    void cargarNivel()
    {
        PlayerPrefs.SetInt("level_select", level_select);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Nivel" + level_select);
    }
}
