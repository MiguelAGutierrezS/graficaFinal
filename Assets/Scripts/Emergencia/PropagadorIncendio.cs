using System.Collections;
using UnityEngine;

/// <summary>
/// Propaga el incendio con el tiempo usando corrutinas:
/// enciende nuevos focos de fuego en distintas zonas del edificio cada ciertos segundos.
/// </summary>
public class PropagadorIncendio : MonoBehaviour
{
    [Header("Propagación por oleadas")]
    [SerializeField] Fuego[] focosPropagacion;
    [SerializeField] float retardoInicial = 7f;
    [SerializeField] float intervaloEntreFocos = 8f;

    bool iniciado;

    // Conectado al UnityEvent alIniciarEmergencia del GestorEmergencia.
    public void IniciarPropagacion()
    {
        if (iniciado) return;
        iniciado = true;
        StartCoroutine(CorrutinaPropagacion());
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
}
