using UnityEngine;

/// <summary>
/// Permite abrir y cerrar puertas (giratorias de bisagra o corredizas).
/// Conserva su collider físico para el jugador y se abre automáticamente si un NPC con NavMesh necesita cruzar.
/// </summary>
public class PuertaInteractiva : MonoBehaviour
{
    public enum TipoMovimiento
    {
        Giratoria,
        Corrediza
    }

    [Header("Configuración")]
    [SerializeField] TipoMovimiento tipo = TipoMovimiento.Giratoria;
    [SerializeField] bool abiertaAlInicio = false;
    [SerializeField] float velocidad = 260f;

    [Header("Giratoria")]
    [SerializeField] float anguloCerrada = 0f;
    [SerializeField] float anguloAbierta = -85f;

    [Header("Corrediza (dos hojas opcionales)")]
    [SerializeField] Transform hojaPrimaria;
    [SerializeField] Transform hojaSecundaria;
    [SerializeField] Vector3 posCerradaA;
    [SerializeField] Vector3 posAbiertaA;
    [SerializeField] Vector3 posCerradaB;
    [SerializeField] Vector3 posAbiertaB;

    [Header("Paso automático para personas NavMesh")]
    [SerializeField] float radioDeteccionNpc = 1.65f;
    [SerializeField] float tiempoAutoCierreNpc = 2.0f;

    bool estaAbierta;
    float anguloActual;
    float progresoCorrediza;
    float temporizadorNpc;
    float proximoChequeoNpc;
    Vector3 puntoCentroPuerta;
    PuertaInteractiva[] todas;

    public bool EstaAbierta => estaAbierta;
    public Vector3 CentroPuerta => puntoCentroPuerta;

    void Awake()
    {
        estaAbierta = abiertaAlInicio;
        anguloActual = estaAbierta ? anguloAbierta : anguloCerrada;
        progresoCorrediza = estaAbierta ? 1f : 0f;
        AplicarTransform();

        Renderer r = GetComponentInChildren<Renderer>();
        puntoCentroPuerta = r != null ? r.bounds.center : transform.position + Vector3.up * 1.1f;
    }

    void Start()
    {
        proximoChequeoNpc = Random.Range(0.05f, 0.25f);
    }

    public void Alternar()
    {
        estaAbierta = !estaAbierta;
        temporizadorNpc = 0f;
    }

    public void Abrir()
    {
        estaAbierta = true;
    }

    void Update()
    {
        ActualizarPasoNpc();

        if (tipo == TipoMovimiento.Giratoria)
        {
            float objetivo = estaAbierta ? anguloAbierta : anguloCerrada;
            if (!Mathf.Approximately(anguloActual, objetivo))
            {
                anguloActual = Mathf.MoveTowards(anguloActual, objetivo, velocidad * Time.deltaTime);
                AplicarTransform();
            }
        }
        else
        {
            float objetivo = estaAbierta ? 1f : 0f;
            if (!Mathf.Approximately(progresoCorrediza, objetivo))
            {
                progresoCorrediza = Mathf.MoveTowards(progresoCorrediza, objetivo, (velocidad / 120f) * Time.deltaTime);
                AplicarTransform();
            }
        }
    }

    void ActualizarPasoNpc()
    {
        if (temporizadorNpc > 0f)
        {
            temporizadorNpc -= Time.deltaTime;
        }

        if (Time.time < proximoChequeoNpc) return;
        proximoChequeoNpc = Time.time + 0.22f;

        if (!estaAbierta)
        {
            PersonaEvacuando[] personas = FindObjectsByType<PersonaEvacuando>();
            float rSq = radioDeteccionNpc * radioDeteccionNpc;
            for (int i = 0; i < personas.Length; i++)
            {
                PersonaEvacuando p = personas[i];
                if (p == null) continue;
                Vector3 diff = p.transform.position - puntoCentroPuerta;
                if (Mathf.Abs(diff.y) > 2.2f) continue;
                diff.y = 0f;
                if (diff.sqrMagnitude <= rSq)
                {
                    estaAbierta = true;
                    temporizadorNpc = tiempoAutoCierreNpc;
                    break;
                }
            }
        }
    }

    void AplicarTransform()
    {
        if (tipo == TipoMovimiento.Giratoria)
        {
            Vector3 euler = transform.localEulerAngles;
            euler.y = anguloActual;
            transform.localEulerAngles = euler;
        }
        else
        {
            Transform a = hojaPrimaria != null ? hojaPrimaria : transform;
            a.localPosition = Vector3.Lerp(posCerradaA, posAbiertaA, progresoCorrediza);
            if (hojaSecundaria != null)
            {
                hojaSecundaria.localPosition = Vector3.Lerp(posCerradaB, posAbiertaB, progresoCorrediza);
            }
        }
    }
}
