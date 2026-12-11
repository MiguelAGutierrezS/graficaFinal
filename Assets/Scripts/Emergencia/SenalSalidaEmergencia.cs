using TMPro;
using UnityEngine;

/// <summary>
/// Controla una señal de salida con el material de Shader Graph SG_SenalEmergencia.
/// Cambia color y parpadeo según el estado: Normal (verde fijo), Emergencia (ámbar pulsante)
/// o Bloqueada (rojo con parpadeo rápido de alerta).
/// </summary>
public class SenalSalidaEmergencia : MonoBehaviour
{
    public enum EstadoSenal
    {
        Normal = 0,
        Emergencia = 1,
        Bloqueada = 2
    }

    [Header("Componentes")]
    [SerializeField] Renderer[] renderersSenal;
    [SerializeField] Light luzSenal;
    [SerializeField] TextMeshPro etiquetaTexto;

    [Header("Colores de luz auxiliar")]
    [SerializeField] Color colorLuzNormal = new Color(0.15f, 0.9f, 0.3f);
    [SerializeField] Color colorLuzEmergencia = new Color(1.0f, 0.72f, 0.1f);
    [SerializeField] Color colorLuzBloqueada = new Color(1.0f, 0.12f, 0.08f);
    [SerializeField] float intensidadLuzNormal = 0.6f;
    [SerializeField] float intensidadLuzEmergencia = 1.8f;
    [SerializeField] float intensidadLuzBloqueada = 2.6f;

    [Header("Velocidad de parpadeo")]
    [SerializeField] float velocidadParpadeoEmergencia = 4.5f;
    [SerializeField] float velocidadParpadeoBloqueada = 7.0f;

    EstadoSenal estadoActual = EstadoSenal.Normal;
    MaterialPropertyBlock mpb;

    static readonly int PropEstado = Shader.PropertyToID("_Estado");
    static readonly int PropVelocidad = Shader.PropertyToID("_VelocidadParpadeo");
    static readonly int PropIntensidad = Shader.PropertyToID("_IntensidadEmision");

    public EstadoSenal EstadoActual => estadoActual;

    void Awake()
    {
        if (renderersSenal == null || renderersSenal.Length == 0)
        {
            renderersSenal = GetComponentsInChildren<Renderer>(true);
        }
        if (luzSenal == null)
        {
            luzSenal = GetComponentInChildren<Light>(true);
        }
        mpb = new MaterialPropertyBlock();
        AplicarEstado(EstadoSenal.Normal);
    }

    // Conectado al UnityEvent alIniciarEmergencia del GestorEmergencia.
    public void ActivarEmergencia()
    {
        if (estadoActual == EstadoSenal.Bloqueada) return;
        AplicarEstado(EstadoSenal.Emergencia);
    }

    // Invocado por RutaBloqueada cuando el pasillo/salida asociada se bloquea.
    public void MarcarBloqueada()
    {
        AplicarEstado(EstadoSenal.Bloqueada);
    }

    public void AplicarEstado(EstadoSenal nuevoEstado)
    {
        estadoActual = nuevoEstado;
        if (mpb == null) mpb = new MaterialPropertyBlock();

        float vel = nuevoEstado == EstadoSenal.Bloqueada ? velocidadParpadeoBloqueada : velocidadParpadeoEmergencia;
        float emision = nuevoEstado == EstadoSenal.Normal ? 1.15f : (nuevoEstado == EstadoSenal.Emergencia ? 1.65f : 2.1f);

        if (renderersSenal != null)
        {
            foreach (Renderer r in renderersSenal)
            {
                if (r == null || r is ParticleSystemRenderer) continue;
                if (r.GetComponent<TextMeshPro>() != null) continue;
                r.GetPropertyBlock(mpb);
                mpb.SetFloat(PropEstado, (float)nuevoEstado);
                mpb.SetFloat(PropVelocidad, vel);
                mpb.SetFloat(PropIntensidad, emision);
                r.SetPropertyBlock(mpb);
            }
        }

        if (etiquetaTexto != null)
        {
            switch (nuevoEstado)
            {
                case EstadoSenal.Normal:
                    etiquetaTexto.text = "SALIDA";
                    etiquetaTexto.color = Color.white;
                    break;
                case EstadoSenal.Emergencia:
                    etiquetaTexto.text = "SALIDA ->";
                    etiquetaTexto.color = new Color(1f, 0.96f, 0.7f);
                    break;
                case EstadoSenal.Bloqueada:
                    etiquetaTexto.text = "BLOQUEADA";
                    etiquetaTexto.color = new Color(1f, 0.85f, 0.85f);
                    break;
            }
        }

        if (luzSenal != null)
        {
            luzSenal.enabled = true;
            switch (nuevoEstado)
            {
                case EstadoSenal.Normal:
                    luzSenal.color = colorLuzNormal;
                    luzSenal.intensity = intensidadLuzNormal;
                    break;
                case EstadoSenal.Emergencia:
                    luzSenal.color = colorLuzEmergencia;
                    luzSenal.intensity = intensidadLuzEmergencia;
                    break;
                case EstadoSenal.Bloqueada:
                    luzSenal.color = colorLuzBloqueada;
                    luzSenal.intensity = intensidadLuzBloqueada;
                    break;
            }
        }
    }

    void Update()
    {
        if (luzSenal == null || estadoActual == EstadoSenal.Normal) return;

        if (estadoActual == EstadoSenal.Emergencia)
        {
            float s = 0.5f + 0.5f * Mathf.Sin(Time.time * velocidadParpadeoEmergencia);
            luzSenal.intensity = Mathf.Lerp(0.45f, intensidadLuzEmergencia, s);
        }
        else if (estadoActual == EstadoSenal.Bloqueada)
        {
            float s = 0.5f + 0.5f * Mathf.Sin(Time.time * velocidadParpadeoBloqueada * 2.2f);
            luzSenal.intensity = s > 0.45f ? intensidadLuzBloqueada : 0.2f;
        }
    }
}
