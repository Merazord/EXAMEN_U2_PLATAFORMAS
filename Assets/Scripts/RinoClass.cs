using UnityEngine;

public class RinoClass : MonoBehaviour
{
    Rigidbody2D rigidbody;
    SpriteRenderer sprite;
    public bool esSpikeHead;
    public float recorrido = 1.1f;
    public float velocidad = 2.4f;
    public float distanciaDeteccion = 1.5f;
    public float velocidadCaida = 15f;
    public float velocidadSubida = 2.5f;

    enum Estado { Esperando, Cayendo, Regresando }

    Transform jugador;
    float alturaInicial;
    float proximoMovimiento;
    Estado estado;

    float inicio;
    int par_impar;
    float time_move;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        inicio = rigidbody.position.x;
        if (esSpikeHead)
        {
            alturaInicial = rigidbody.position.y;
            PlayerScript personaje = FindFirstObjectByType<PlayerScript>();
            if (personaje != null)
                jugador = personaje.transform;
            return;
        }

        sprite = GetComponent<SpriteRenderer>();

        par_impar = 1;
        time_move = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (esSpikeHead || !rigidbody.simulated)
            return;

        if (Time.time > time_move)
        {
            if (par_impar % 2 == 0)
            {
                rigidbody.linearVelocity = new Vector2(10, 0);
                sprite.flipX = true;
            }
            else
            {
                rigidbody.linearVelocity = new Vector2(-10, 0);
                sprite.flipX = false;
            }
            
            par_impar++;
            time_move++;
        }
    }

    void LateUpdate()
    {
        if (esSpikeHead || !rigidbody.simulated)
            return;
        float x = rigidbody.position.x;
        float vx = rigidbody.linearVelocity.x;
        float minimo = inicio - recorrido;
        float maximo = inicio + recorrido;
        float paso = Mathf.Clamp(vx, -velocidad, velocidad) * Time.fixedDeltaTime;
        float destino = Mathf.Clamp(x + paso, minimo, maximo);
        rigidbody.linearVelocity = new Vector2((destino - x) / Time.fixedDeltaTime, 0f);
    }

    void FixedUpdate()
    {
        if (!esSpikeHead || Time.fixedTime < proximoMovimiento)
            return;

        Vector2 posicion = rigidbody.position;

        if (estado == Estado.Esperando)
        {
            if (jugador == null
                || jugador.position.y >= alturaInicial
                || Mathf.Abs(jugador.position.x - posicion.x) > distanciaDeteccion)
                return;

            estado = Estado.Cayendo;
        }

        bool cayendo = estado == Estado.Cayendo;
        float destino = cayendo ? alturaInicial - recorrido : alturaInicial;
        float velocidad = cayendo ? velocidadCaida : velocidadSubida;
        posicion.y = Mathf.MoveTowards(posicion.y, destino, velocidad * Time.fixedDeltaTime);
        rigidbody.MovePosition(posicion);

        if (posicion.y == destino)
        {
            estado = cayendo ? Estado.Regresando : Estado.Esperando;
            // Una pausa abajo marca el golpe. La pausa arriba deja tiempo para cruzar.
            proximoMovimiento = Time.fixedTime + (cayendo ? 0.25f : 0.5f);
        }
    }

    public void gotoEnd()
    {
        Destroy(gameObject);
    }
}
