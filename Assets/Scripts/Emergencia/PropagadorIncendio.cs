using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Propaga el incendio con el tiempo usando corrutinas:
/// 1. Enciende los focos de propagación pre-colocados en oleadas.
/// 2. Mientras más tiempo pase, sigue generando poco a poco nuevos fuegos pequeños
///    (que queman al jugador y se pueden apagar con el extintor) en todas las zonas del edificio.
/// </summary>
public class PropagadorIncendio : MonoBehaviour
{
    [Header("Propagación inicial por oleadas")]
    [SerializeField] Fuego[] focosPropagacion;
    [SerializeField] float retardoInicial = 6f;
    [SerializeField] float intervaloEntreFocos = 7f;

    [Header("Generación continua de nuevos fuegos apagables")]
    [SerializeField] GameObject prefabFuego;
    [SerializeField] Vector3[] puntosGeneracionDinamica;
    [SerializeField] float intervaloDinamicoInicial = 9f;
    [SerializeField] float intervaloDinamicoMinimo = 4.5f;
    [SerializeField] int maximoFuegosDinamicosActivos = 28;

    bool iniciado;
    readonly List<Fuego> fuegosDinamicos = new List<Fuego>();

    // Conectado al UnityEvent alIniciarEmergencia del GestorEmergencia.
    public void IniciarPropagacion()
    {
        if (iniciado) return;
        iniciado = true;
        StartCoroutine(CorrutinaPropagacion());
        if (prefabFuego != null && puntosGeneracionDinamica != null && puntosGeneracionDinamica.Length > 0)
        {
            StartCoroutine(CorrutinaGeneracionContinua());
        }
    }

    IEnumerator CorrutinaPropagacion()
    {
        if (focosPropagacion == null || focosPropagacion.Length == 0) yield break;

        yield return new WaitForSeconds(retardoInicial);

        for (int i = 0; i < focosPropagacion.Length; i++)
        {
            Fuego foco = focosPropagacion[i];
            if (foco != null && !foco.EstaEncendido && !foco.EstaApagado)
            {
                foco.Encender();
                Debug.Log($"[Propagación] Nuevo foco encendido en: {foco.name}");
            }

            if (i < focosPropagacion.Length - 1)
            {
                yield return new WaitForSeconds(intervaloEntreFocos);
            }
        }
    }

    IEnumerator CorrutinaGeneracionContinua()
    {
        yield return new WaitForSeconds(retardoInicial + 4f);

        float intervaloActual = intervaloDinamicoInicial;
        int contador = 1;

        while (true)
        {
            // Limpiar referencias de fuegos ya apagados por el jugador
            fuegosDinamicos.RemoveAll(f => f == null || f.EstaApagado);

            if (fuegosDinamicos.Count < maximoFuegosDinamicosActivos)
            {
                Vector3? puntoLibre = ElegirPuntoLibre();
                if (puntoLibre.HasValue)
                {
                    GameObject go = Instantiate(prefabFuego, puntoLibre.Value, Quaternion.identity, transform);
                    go.name = $"Fuego_Dinamico_{contador++}";
                    if (go.TryGetComponent<Fuego>(out var fuego))
                    {
                        fuego.ConfigurarComoPequenoApagable(0.72f, 1.48f, 42f);
                        fuego.Encender();
                        fuegosDinamicos.Add(fuego);
                    }
                }
            }

            yield return new WaitForSeconds(intervaloActual);
            // Cada oleada aparece ligeramente más rápido hasta el mínimo configurado
            intervaloActual = Mathf.Max(intervaloDinamicoMinimo, intervaloActual - 0.35f);
        }
    }

    Vector3? ElegirPuntoLibre()
    {
        int total = puntosGeneracionDinamica.Length;
        int inicio = Random.Range(0, total);
        for (int i = 0; i < total; i++)
        {
            Vector3 candidato = puntosGeneracionDinamica[(inicio + i) % total];
            bool ocupado = false;
            for (int j = 0; j < fuegosDinamicos.Count; j++)
            {
                if (fuegosDinamicos[j] != null && Vector3.Distance(fuegosDinamicos[j].transform.position, candidato) < 2.2f)
                {
                    ocupado = true;
                    break;
                }
            }
            if (!ocupado) return candidato;
        }
        return null;
    }
}
