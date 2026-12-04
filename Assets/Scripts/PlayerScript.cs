using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    public TextMeshProUGUI textManzanas;
    public TextMeshProUGUI textTimer;
    public AudioClip sonidoSalto, sonidoDobleSalto, sonidoFruta, sonidoDanio, sonidoEnemigo;
    public AudioClip sonidoMuerte, sonidoTrampolin, sonidoMeta;
    public AudioSource musica;
    AudioSource sonidos;
    int num_manzanas;
    SpriteRenderer sprite;
    Rigidbody2D rigidbody;
    BoxCollider2D boxCollider;
    public LayerMask layerMask;
    readonly RaycastHit2D[] contactosSuelo = new RaycastHit2D[8];
    Animator animator;
    bool double_jump;
    bool hit;
    bool control;
    bool water;
    public int tiempoNivel = 250;
    public string escenaAlTerminarTiempo;
    public float impulsoTrampolin = 35f;
    public TextMeshProUGUI textVidas;
    public Image[] imagenesCorazones = new Image[3];
    public Transform camara;
    public float limiteIzquierdo, limiteDerecho, alturaMinima;
    public float alturaCaida = -12f;
    Vector2 inicioNivel;
    float termina;
    int vidas;
    int corazones = 3;
    bool terminado;
    bool muriendo;
    bool cobrada;
    bool trampolin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        sonidos = GetComponent<AudioSource>();
        rigidbody = GetComponent<Rigidbody2D>();
        inicioNivel = rigidbody.position;
        boxCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        conectarInterfaz();

        double_jump = false;
        hit = false;
        control = true;
        water = false;
        num_manzanas = 0;

        termina = Time.time + tiempoNivel;
        vidas = PlayerPrefs.GetInt("vidas", 5);
        if (textTimer != null)
            textTimer.SetText("" + tiempoNivel);
        if (textManzanas != null)
            textManzanas.SetText("x0");
        actualizarSalud();
    }

    void conectarInterfaz()
    {
        if (textTimer == null)
            textTimer = buscarTexto("Text Timer");
        if (textManzanas == null)
            textManzanas = buscarTexto("Text Manzanas");
        if (textVidas == null)
            textVidas = buscarTexto("Text Vidas");

        if (camara == null && Camera.main != null)
        {
            camara = Camera.main.transform;
            if (limiteDerecho <= limiteIzquierdo)
                alturaMinima = camara.position.y;
        }
    }

    TextMeshProUGUI buscarTexto(string nombre)
    {
        GameObject objeto = GameObject.Find(nombre);
        return objeto == null ? null : objeto.GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (terminado || muriendo)
            return;

        if (transform.position.y < alturaCaida)
        {
            if (string.IsNullOrEmpty(escenaAlTerminarTiempo))
                morir();
            else
            {
                rigidbody.position = inicioNivel;
                rigidbody.linearVelocity = Vector2.zero;
                double_jump = false;
            }
            return;
        }

        if (control)
        {
            //Control
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                sprite.flipX = true;

                if (Input.GetKey(KeyCode.LeftShift))
                {
                    rigidbody.linearVelocity = new Vector2(-10f, rigidbody.linearVelocity.y);
                    animator.speed = 2;
                }
                else
                {
                    rigidbody.linearVelocity = new Vector2(-5f, rigidbody.linearVelocity.y);
                    animator.speed = 1;
                }
            }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            sprite.flipX = false;

            if (Input.GetKey(KeyCode.LeftShift))
            {
                rigidbody.linearVelocity = new Vector2(10f, rigidbody.linearVelocity.y);
                animator.speed = 2;
            }
            else
            {
                rigidbody.linearVelocity = new Vector2(5f, rigidbody.linearVelocity.y);
                animator.speed = 1;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (water)
            {
                double_jump = true;
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 4);    
            }
            else if (isGrounded())
            {
                double_jump = true;
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x , 15f);  
                reproducirSonido(sonidoSalto, .32f);
            }
            else if (double_jump)
            {
                double_jump = false;
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x , 15f);     
                reproducirSonido(sonidoDobleSalto, .32f);
            }
        }
        }

        if (!hit)
        {
            //Animator
            if (isGrounded() && !Input.GetKey(KeyCode.LeftArrow)
            && !Input.GetKey(KeyCode.RightArrow))
            {
                animator.SetInteger("estado", 0);
            }
            else if (isGrounded() && (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.RightArrow)))
            {
                animator.SetInteger("estado", 1);
            }
            else if (rigidbody.linearVelocity.y > 0)
            {
                if (double_jump)
                   animator.SetInteger("estado", 2);
                else
                    animator.SetInteger("estado", 4);
            }
            else if (rigidbody.linearVelocity.y < 0)
            {
                animator.SetInteger("estado", 3);
            }
        }
    }

    public bool isGrounded()
    {
        Bounds limites = boxCollider.bounds;
        Vector2 origen = new Vector2(limites.center.x, limites.min.y + 0.07f);
        Vector2 tamano = new Vector2(limites.size.x * 0.82f, 0.06f);
        ContactFilter2D filtro = new ContactFilter2D();
        filtro.SetLayerMask(layerMask);
        filtro.useTriggers = false;
        int cantidad = Physics2D.BoxCast(origen, tamano, 0f, Vector2.down, filtro, contactosSuelo, 0.14f);
        for (int i = 0; i < cantidad; i++)
        {
            var contacto = contactosSuelo[i];
            // Un contacto inicial puede venir del lateral de un bloque.
            if (contacto.fraction > 0f && contacto.normal.y > .5f)
                return true;
        }
        return false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (terminado || muriendo)
            return;

        if (collision.CompareTag("Limite"))
        {
            morir();
            return;
        }

        if (collision.CompareTag("Fire") || collision.CompareTag("Picos"))
        {
            recibirDanio(collision.CompareTag("Fire"));
            return;
        }

        if (collision.gameObject.tag == "Fresa")
        {
            reproducirSonido(sonidoFruta, .18f);
            corazones = Mathf.Min(3, corazones + 1);
            Destroy(collision.gameObject);
            actualizarSalud();
        }

        if (collision.gameObject.tag == "Meta")
        {
            if (musica != null && sonidoMeta != null)
            {
                musica.clip = sonidoMeta;
                musica.loop = false;
                musica.volume = .24f;
                musica.Play();
            }
            control = false;
            terminado = true;
            rigidbody.linearVelocity = Vector2.zero;
            collision.gameObject.GetComponent<Animator>()
            .SetTrigger("metaend");
        }

        if (collision.gameObject.tag == "Apple")
        {
            reproducirSonido(sonidoFruta, .18f);
            num_manzanas++;
            Destroy(collision.gameObject);
            if (textManzanas != null)
                textManzanas.SetText("x" + num_manzanas);
        }

        if (collision.gameObject.tag == "Spikehead")
        {
            collision.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            collision.gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
            collision.gameObject.GetComponent<Rigidbody2D>().mass = 100;
            collision.gameObject.GetComponent<Rigidbody2D>().gravityScale = 10;

        }

        if (collision.gameObject.tag == "Trampoline")
        {
            trampolin = true;
            collision.gameObject.GetComponent<Animator>().SetInteger("trampestado", 1);
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x , 35f);
            AudioSource fuente = collision.GetComponent<AudioSource>();
            if (fuente != null && fuente.clip != null)
                fuente.Play();
            else
                reproducirSonido(sonidoTrampolin, .22f);
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
      if (collision.gameObject.tag == "Fan")
      {
            rigidbody.linearVelocity = new Vector2(0 , 4f);
      }  

      if (collision.gameObject.tag == "Water")
      {
            water = true;
            rigidbody.gravityScale = 0.5f;
      }  
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Trampoline")
        {
            collision.gameObject.GetComponent<Animator>().SetInteger("trampestado", 0);
        }

      if (collision.gameObject.tag == "Water")
      {
            water = false;
            rigidbody.gravityScale = 4;
      }  
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (terminado || muriendo)
            return;
        string etiqueta = collision.gameObject.tag;
        if (etiqueta == "RinoPatrulla")
        {
            if (collision.GetContact(0).normal.y > 0.5f)
            {
                reproducirSonido(sonidoEnemigo, .25f);
                collision.collider.enabled = false;
                collision.rigidbody.simulated = false;
                collision.gameObject.GetComponent<Animator>().SetTrigger("rinoend");
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 13f);
                double_jump = true;
            }
            else
                morir();
        }
        else if (etiqueta == "Rino")
        {
            if (isGrounded())
                morir();
            else
            {
                reproducirSonido(sonidoEnemigo, .25f);
                collision.gameObject.GetComponent<Animator>().SetTrigger("rinoend");
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 15f);
            }
        }
        else if (etiqueta == "Limite" || etiqueta == "SpikeHead" || etiqueta == "Spikehead")
            morir();
        else if (etiqueta == "Fire" || etiqueta == "Picos")
            recibirDanio(etiqueta == "Fire");
    }

    void recibirDanio(bool fuego)
    {
        if (hit)
            return;

        corazones--;
        actualizarSalud();
        if (corazones <= 0)
        {
            morir();
            return;
        }
        reproducirSonido(sonidoDanio, .28f);

        hit = true;
        control = false;
        animator.speed = 1f;
        animator.SetInteger("estado", 5);
        float fuerza = fuego ? 10f : 5f;
        rigidbody.linearVelocity = new Vector2(sprite.flipX ? fuerza : -fuerza, 4f);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Plataforma"))
            return;

        // Solo la superficie superior puede transportar al jugador.
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > .55f && rigidbody.linearVelocity.y <= .1f)
            {
                if (transform.parent != collision.transform)
                    transform.SetParent(collision.transform);
                return;
            }
        }

        if (transform.parent == collision.transform)
            transform.SetParent(null);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Plataforma") && transform.parent == collision.transform)
        {
            transform.SetParent(null);
        }
    }

    void reproducirSonido(AudioClip clip, float volumen)
    {
        if (sonidos != null && clip != null)
            sonidos.PlayOneShot(clip, volumen);
    }

    void morir()
    {
        corazones = 0;
        actualizarSalud();
        reproducirSonido(sonidoMuerte, .29f);
        muriendo = true;
        control = false;
        animator.speed = 1f;
        animator.SetTrigger("delete");
    }

    public void perderVida()
    {
        if (cobrada || terminado)
            return;
        if (!muriendo)
            reproducirSonido(sonidoMuerte, .29f);
        cobrada = true;
        corazones = 0;
        vidas = Mathf.Max(0, vidas - 1);
        guardarVidas();
        SceneManager.LoadScene(vidas == 0 ? "GameOver" : SceneManager.GetActiveScene().name);
    }

    void guardarVidas()
    {
        PlayerPrefs.SetInt("vidas", vidas);
        PlayerPrefs.Save();
        actualizarSalud();
    }

    void actualizarSalud()
    {
        if (textVidas != null)
            textVidas.SetText("x" + vidas);
        for (int i = 0; i < imagenesCorazones.Length; i++)
        {
            if (imagenesCorazones[i] != null)
                imagenesCorazones[i].color = i < corazones ? Color.white : Color.black;
        }
    }

    void actualizarJugador()
    {
        if (terminado || muriendo)
            return;

        int segundos = Mathf.Max(0, Mathf.CeilToInt(termina - Time.time));
        if (textTimer != null)
            textTimer.SetText("" + segundos);
        if (segundos == 0)
        {
            if (string.IsNullOrEmpty(escenaAlTerminarTiempo))
                morir();
            else
            {
                terminado = true;
                SceneManager.LoadScene(escenaAlTerminarTiempo);
            }
            return;
        }

        if (num_manzanas >= 5)
        {
            vidas += num_manzanas / 5;
            num_manzanas %= 5;
            guardarVidas();
        }
        if (textManzanas != null)
            textManzanas.SetText("x" + num_manzanas);

        Vector2 velocidad = rigidbody.linearVelocity;
        bool sinDireccion = !Input.GetKey(KeyCode.LeftArrow) && !Input.GetKey(KeyCode.RightArrow);
        if (water)
        {
            velocidad.x = sinDireccion ? 0f : Mathf.Clamp(velocidad.x, -4.2f, 4.2f);
            velocidad.y = Mathf.Max(velocidad.y, -3f);
        }
        else if (sinDireccion && isGrounded() && !hit)
            velocidad.x = 0f;

        if (trampolin)
        {
            velocidad.y = Mathf.Min(velocidad.y, impulsoTrampolin);
            trampolin = false;
        }
        rigidbody.linearVelocity = velocidad;
    }

    void LateUpdate()
    {
        actualizarJugador();
        if (camara == null)
            return;

        Vector3 posicion = camara.position;
        posicion.x = limiteDerecho > limiteIzquierdo
            ? Mathf.Clamp(transform.position.x, limiteIzquierdo, limiteDerecho)
            : transform.position.x;
        posicion.y = Mathf.Max(alturaMinima, transform.position.y);
        camara.position = posicion;
    }

    public void gotoIdle()
    {
        control = true;
        hit = false;

        animator.SetInteger("estado", 0);
    }
}
