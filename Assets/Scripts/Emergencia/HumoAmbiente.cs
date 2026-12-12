using UnityEngine;

/// <summary>
/// Controla la niebla de humo del incendio.
/// Cuando el jugador está al aire libre (zona segura, parqueo, plaza, entrada con puente,
/// parte trasera o terraza abierta) la niebla se despeja por completo para mantener la vista clara.
/// </summary>
public class HumoAmbiente : MonoBehaviour
{
    [SerializeField] Color colorHumo = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] float densidadMaxima = 0.045f;
    [SerializeField] float segundosHastaMaximo = 150f;
    [SerializeField] float velocidadTransicionExterior = 0.12f;

    bool activo;
    float densidadInterna;
    Transform jugador;

    public bool EstaActivo => activo;
    public float DensidadActual => activo ? RenderSettings.fogDensity : 0f;
    public float IntensidadNormalizada => activo && densidadMaxima > 0f && !JugadorAlAireLibre()
        ? Mathf.Clamp01(densidadInterna / densidadMaxima)
        : 0f;

    void Start()
    {
        ControladorPrimeraPersona ctrl = FindAnyObjectByType<ControladorPrimeraPersona>();
        if (ctrl != null) jugador = ctrl.transform;
    }

    public void Activar()
    {
        activo = true;
        densidadInterna = 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorHumo;
        RenderSettings.fogDensity = 0f;
    }

    bool JugadorAlAireLibre()
    {
        if (jugador == null)
        {
            ControladorPrimeraPersona ctrl = FindAnyObjectByType<ControladorPrimeraPersona>();
            if (ctrl != null) jugador = ctrl.transform;
            if (jugador == null) return false;
        }

        Vector3 p = jugador.position;
        // Fuera de la huella del edificio (parqueo/zona segura Z<0.2, plaza Z>20.8, entrada/puente X<0.2, trasera X>81.8)
        if (p.z < 0.2f || p.z > 20.8f || p.x < 0.2f || p.x > 81.8f) return true;
        // Terraza/azotea abierta del 1er piso (X < 19, Y entre 3.0 y 7.0)
        if (p.y >= 3.0f && p.y < 7.0f && p.x < 19.0f) return true;
        // Planta Baja exterior abierta en zonas sin paredes (Oeste X < 19, Z < 13 o Sur Z < 7.2)
        if (p.y < 2.8f && (p.z < 7.2f || (p.x < 19.0f && p.z < 13.0f))) return true;
        return false;
    }

    void Update()
    {
        if (!activo) return;

        float paso = densidadMaxima / Mathf.Max(1f, segundosHastaMaximo) * Time.deltaTime;
        densidadInterna = Mathf.MoveTowards(densidadInterna, densidadMaxima, paso);

        bool exterior = JugadorAlAireLibre();
        float objetivo = exterior ? 0f : densidadInterna;
        float nuevaDensidad = Mathf.MoveTowards(RenderSettings.fogDensity, objetivo, velocidadTransicionExterior * Time.deltaTime);

        RenderSettings.fogDensity = nuevaDensidad;
        RenderSettings.fog = nuevaDensidad > 0.0005f;
    }
}
