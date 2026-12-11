using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Balancea brazos y piernas de un personaje estilo Minecraft según la velocidad del NavMeshAgent.
/// </summary>
public class AnimacionMinecraft : MonoBehaviour
{
    [SerializeField] Transform brazoIzq;
    [SerializeField] Transform brazoDer;
    [SerializeField] Transform piernaIzq;
    [SerializeField] Transform piernaDer;
    [SerializeField] float amplitud = 38f;
    [SerializeField] float frecuenciaBase = 1.6f;

    NavMeshAgent agente;
    float fase;

    void Awake()
    {
        agente = GetComponentInParent<NavMeshAgent>();
    }

    void Update()
    {
        float vel = agente != null ? agente.velocity.magnitude : 0f;
        float t = Mathf.Clamp01(vel / 3.0f);
        fase += Time.deltaTime * (frecuenciaBase + vel * 1.1f) * Mathf.PI * 2f * 0.5f;
        float giro = Mathf.Sin(fase) * amplitud * t;

        if (brazoIzq != null) brazoIzq.localRotation = Quaternion.Euler(giro, 0f, 0f);
        if (brazoDer != null) brazoDer.localRotation = Quaternion.Euler(-giro, 0f, 0f);
        if (piernaIzq != null) piernaIzq.localRotation = Quaternion.Euler(-giro, 0f, 0f);
        if (piernaDer != null) piernaDer.localRotation = Quaternion.Euler(giro, 0f, 0f);
    }
}
