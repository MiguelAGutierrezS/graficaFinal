using System;
using UnityEngine;

/// <summary>

/// COMPONENTE DE DEFENSA: CivilRescatable

///   el evento estático <see cref="AlRescatarCivil"/> para que el
///   <see cref="SistemaPuntajeRescate"/> sume los puntos y actualice el HUD sin
///   necesidad de acoplar directamente la persona con la interfaz gráfica.
/// </summary>
public class CivilRescatable : MonoBehaviour
{
    [Header("Identidad del civil rescatable")]
    [Tooltip("Nombre visible en la etiqueta flotante y en el aviso de puntaje del HUD.")]
    [SerializeField] string nombreCivil = "Civil";

    [Tooltip("Cargo o rol del personaje (ej. Decano FICCT, Invitado Especial, Estudiante).")]
    [SerializeField] string rolCivil = "Estudiante";

    [Header("Recompensa por rescate")]
    [Tooltip("Puntos otorgados al jugador al llevar a esta persona al punto seguro.")]
    [SerializeField] int puntajeRescate = 20;

    bool rescatado;

    /// <summary>Evento global que se dispara una sola vez cuando este civil llega a salvo.</summary>
    public static event Action<CivilRescatable> AlRescatarCivil;

    public string NombreCivil => nombreCivil;
    public string RolCivil => rolCivil;
    public int PuntajeRescate => puntajeRescate;
    public bool EstaRescatado => rescatado;

    /// <summary>
    /// Devuelve el texto que se muestra sobre la cabeza del civil mientras espera ser guiado.
    /// </summary>
    public string ObtenerTextoEtiquetaEspera()
    {
        return $"¡{nombreCivil.ToUpper()}!\n({rolCivil})\nGuíame al punto seguro (+{puntajeRescate} pts)";
    }

    /// <summary>
    /// Invocado por <see cref="PersonaEvacuando"/> cuando el civil guiado alcanza el exterior
    /// o el Punto de Encuentro. Garantiza que el puntaje solo se otorgue una vez.
    /// </summary>
    public void MarcarComoRescatado()
    {
        if (rescatado) return;
        rescatado = true;

        Debug.Log($"[Rescate] ¡{nombreCivil} ({rolCivil}) está a salvo! +{puntajeRescate} pts.");
        AlRescatarCivil?.Invoke(this);
    }
}
