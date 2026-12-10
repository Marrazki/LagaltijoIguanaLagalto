using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VidaPlayer : MonoBehaviour
{
    [Header("Vida")]
    [Min(1)] public int vidasMaximas = 3;
    [Min(0f)] public float tiempoInvulnerable = 0.8f;

    [Header("Feedback visual")]
    public Color colorDano = Color.red;
    [Min(0.05f)] public float duracionFlashRojo = 0.2f;

    public int VidasActuales { get; private set; }
    public event Action<int, int> OnVidaCambiada;
    public event Action OnMuerte;

    Renderer renderizador;
    Color colorOriginal;
    Coroutine rutinaFlash;
    float finInvulnerabilidad = -999f;
    bool muerto;

    void Awake()
    {
        VidasActuales = vidasMaximas;
        renderizador = GetComponentInChildren<MeshRenderer>();
        if (renderizador != null && renderizador.material != null)
        {
            colorOriginal = renderizador.material.color;
        }
        OnVidaCambiada?.Invoke(VidasActuales, vidasMaximas);
    }

    public void RecibirDano(int cantidad = 1)
    {
        if (muerto || cantidad <= 0) return;
        if (Time.time < finInvulnerabilidad) return;

        VidasActuales = Mathf.Max(0, VidasActuales - cantidad);
        finInvulnerabilidad = Time.time + tiempoInvulnerable;
        Debug.Log($"[VidaPlayer] Daño recibido: -{cantidad} | Vidas: {VidasActuales}/{vidasMaximas}");
        OnVidaCambiada?.Invoke(VidasActuales, vidasMaximas);

        if (VidasActuales <= 0)
        {
            muerto = true;
            Debug.Log("[VidaPlayer] Jugador sin vidas. Reiniciando nivel...");
            OnMuerte?.Invoke();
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

    public void Curar(int cantidad = 1)
    {
        if (muerto || cantidad <= 0) return;
        VidasActuales = Mathf.Min(vidasMaximas, VidasActuales + cantidad);
        OnVidaCambiada?.Invoke(VidasActuales, vidasMaximas);
    }

    void ReiniciarNivel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    bool EsEnemigo(GameObject obj)
    {
        return obj.CompareTag("Enemigo") || obj.GetComponentInParent<EnemyMovement>() != null;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (muerto) return;
        if (EsEnemigo(collision.gameObject))
        {
            Debug.Log($"[VidaPlayer] Colisión con enemigo: {collision.gameObject.name}");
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