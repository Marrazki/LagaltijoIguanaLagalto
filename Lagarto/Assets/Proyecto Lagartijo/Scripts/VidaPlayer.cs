using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VidaPlayer : MonoBehaviour
{
    public int vidasMaximas = 3;
    public float tiempoInvulnerable = 0.8f;
    public float alturaVacio = -10f;
    public Color colorDano = Color.red;
    public float duracionFlashRojo = 0.2f;
    public UIVidaCorazones uiCorazones;

    public int VidasActuales { get; private set; }

    [SerializeField] Renderer renderizador;
    Color colorOriginal;
    Coroutine rutinaFlash;
    float finInvulnerabilidad = -999f;
    bool muerto;

    void Awake()
    {
        VidasActuales = vidasMaximas;
        if (!renderizador) renderizador = GetComponentInChildren<MeshRenderer>();
        if (renderizador != null && renderizador.material != null)
        {
            colorOriginal = renderizador.material.color;
        }
        if (uiCorazones != null)
        {
            uiCorazones.ActualizarCorazones(VidasActuales);
        }
    }

    void Update()
    {
        if (muerto) return;

        if (transform.position.y <= alturaVacio)
        {
            muerto = true;
            VidasActuales = 0;
            if (uiCorazones != null)
            {
                uiCorazones.ActualizarCorazones(VidasActuales);
            }
            ReiniciarNivel();
        }
    }

    //Funcion para recibir daño jugador
    public void RecibirDano(int cantidad = 1)
    {
        if (muerto || cantidad <= 0) return;
        if (Time.time < finInvulnerabilidad) return;

        VidasActuales = Mathf.Max(0, VidasActuales - cantidad);
        finInvulnerabilidad = Time.time + tiempoInvulnerable;

        if (uiCorazones != null)
        {
            uiCorazones.ActualizarCorazones(VidasActuales);
        }

        if (VidasActuales <= 0)
        {
            muerto = true;
            ReiniciarNivel();
            return;
        }

        if (rutinaFlash != null) StopCoroutine(rutinaFlash);
        rutinaFlash = StartCoroutine(FlashDano());
    }

    IEnumerator FlashDano()
    {
        if (renderizador != null && renderizador.material != null)
        {
            renderizador.material.color = colorDano;
        }

        yield return new WaitForSeconds(duracionFlashRojo);

        if (renderizador != null && renderizador.material != null)
        {
            renderizador.material.color = colorOriginal;
        }
        rutinaFlash = null;
    }

    //Funcion para devolver las vidas al jugador al revivir despues de morir
    public void Curar(int cantidad = 1)
    {
        if (muerto || cantidad <= 0) return;
        VidasActuales = Mathf.Min(vidasMaximas, VidasActuales + cantidad);
        if (uiCorazones != null)
        {
            uiCorazones.ActualizarCorazones(VidasActuales);
        }
    }

    void ReiniciarNivel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    //Comproba por tag si el obejto es obstaculo o enemigo
    bool EsEnemigo(GameObject obj)
    {
        return obj.CompareTag("Enemigo") || obj.GetComponentInParent<EnemyMovement>() != null;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (muerto) return;
        if (EsEnemigo(collision.gameObject))
        {
            RecibirDano(1);
        }
    }

    void OnDisable()
    {
        if (renderizador != null && renderizador.material != null)
        {
            renderizador.material.color = colorOriginal;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("LASER"))
        {
            RecibirDano(1);
            Debug.Log("PEIOLASERDANO");
        }
    }
}