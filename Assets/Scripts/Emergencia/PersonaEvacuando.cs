using TMPro;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Controla el movimiento con NavMesh de cada persona antes y durante la emergencia:
/// - Antes de la alarma: patrulla aulas, pasillos y zonas comunes con pausas y velocidades variadas.
/// - Al sonar la alarma: evacúa al punto de encuentro de forma directa, por ruta alterna,
///   o queda desorientada / quieta esperando a que el jugador se acerque y la guíe hacia la salid
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class PersonaEvacuando : MonoBehaviour
{
    public enum ComportamientoAlarma
    {
        EvacuacionDirecta,
        RutaAlterna,
        DesorientadaHastaGuia,
        QuietaHastaGuia
    }

    enum EstadoPersona
    {
        RutinaPreAlarma,
        EvacuandoRutaAlterna,
        EvacuandoAPunto,
        EsperandoGuia,
        SiguiendoJugador,
        Llegado
    }

    [Header("Referencias")]
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] Transform jugador;

    [Header("Animación de caminata")]
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;

    [Header("Actividad antes de la alarma")]
    [SerializeField] float velocidadRutina = 2.1f;
    [SerializeField] float tiempoEsperaMin = 0.8f;
    [SerializeField] float tiempoEsperaMax = 2.4f;
    [SerializeField] Vector3[] puntosRutina;

    [Header("Comportamiento en alarma")]
    [SerializeField] ComportamientoAlarma comportamientoAlarma = ComportamientoAlarma.EvacuacionDirecta;
    [SerializeField] float velocidadEvacuacion = 4.5f;
    [SerializeField] Vector3[] puntosEvacuacionIntermedios;
    [SerializeField] Vector3 offsetEncuentro;
    [SerializeField] float distanciaGuia = 3.5f;

    [Header("Apariencia")]
    [SerializeField] bool usarColorPersonalizado = false;
    [SerializeField] Color colorPersona = new Color(0.22f, 0.45f, 0.80f);

    NavMeshAgent agente;
    Vector3 posicionCuerpoBase;
    EstadoPersona estado = EstadoPersona.RutinaPreAlarma;
    int indiceRutina;
    int indiceRutaAlterna;
    float temporizadorEspera;
    float temporizadorDesorientado;
    float temporizadorSeguir;
    float temporizadorRecalculo;
    bool rescatado;
    Vector3 centroDesorientado;
    TextMeshPro etiquetaEstado;
    Transform camaraPrincipal;

    public bool RequiereRescate =>
        comportamientoAlarma == ComportamientoAlarma.DesorientadaHastaGuia
        || comportamientoAlarma == ComportamientoAlarma.QuietaHastaGuia;
    public bool FueRescatado => rescatado;

    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        if (cuerpo != null)
        {
            posicionCuerpoBase = cuerpo.localPosition;
            AplicarColor();
        }
    }

    void Start()
    {
        if (jugador == null)
        {
            ControladorPrimeraPersona controlador = FindAnyObjectByType<ControladorPrimeraPersona>();
            if (controlador != null) jugador = controlador.transform;
        }

        if (Camera.main != null) camaraPrincipal = Camera.main.transform;

        AsegurarEnNavMesh();
        ConfigurarVelocidad(velocidadRutina, true);

        if (puntosRutina != null && puntosRutina.Length > 0)
        {
            indiceRutina = Random.Range(0, puntosRutina.Length);
            MoverHacia(puntosRutina[indiceRutina]);
        }
    }

    // Invocado por el UnityEvent alIniciarEmergencia del GestorEmergencia.
    public void Evacuar()
    {
        if (estado != EstadoPersona.RutinaPreAlarma) return;

        switch (comportamientoAlarma)
        {
            case ComportamientoAlarma.EvacuacionDirecta:
                IniciarEvacuacionDirecta();
                break;

            case ComportamientoAlarma.RutaAlterna:
                if (puntosEvacuacionIntermedios != null && puntosEvacuacionIntermedios.Length > 0)
                {
                    estado = EstadoPersona.EvacuandoRutaAlterna;
                    indiceRutaAlterna = 0;
                    ConfigurarVelocidad(velocidadEvacuacion, false);
                    MoverHacia(puntosEvacuacionIntermedios[0]);
                }
                else
                {
                    IniciarEvacuacionDirecta();
                }
                break;

            case ComportamientoAlarma.DesorientadaHastaGuia:
            case ComportamientoAlarma.QuietaHastaGuia:
                estado = EstadoPersona.EsperandoGuia;
                centroDesorientado = transform.position;
                temporizadorDesorientado = 0.2f;
                if (comportamientoAlarma == ComportamientoAlarma.QuietaHastaGuia && agente.isOnNavMesh)
                {
                    agente.ResetPath();
                }
                ConfigurarVelocidad(1.5f, true);
                CivilRescatable compRescate = GetComponent<CivilRescatable>();
                string textoEspera = compRescate != null
                    ? compRescate.ObtenerTextoEtiquetaEspera()
                    : (comportamientoAlarma == ComportamientoAlarma.QuietaHastaGuia
                        ? "¡ASUSTADO!\nAcércate para guiar"
                        : "¡DESORIENTADO!\nAcércate para guiar");
                MostrarEtiqueta(textoEspera, new Color(1f, 0.65f, 0.1f));
                break;
        }
    }

    void Update()
    {
        ActualizarEstado();
        ActualizarAnimacionRebote();
        ActualizarEtiquetaMirandoCamara();
    }

    void ActualizarEstado()
    {
        if (agente == null || !agente.isOnNavMesh) return;

        switch (estado)
        {
            case EstadoPersona.RutinaPreAlarma:
                ActualizarPatrulla();
                break;

            case EstadoPersona.EvacuandoRutaAlterna:
                VerificarRecalculoPorObstaculo(puntosEvacuacionIntermedios[indiceRutaAlterna]);
                if (HaLlegadoADestino())
                {
                    indiceRutaAlterna++;
                    if (indiceRutaAlterna < puntosEvacuacionIntermedios.Length)
                    {
                        MoverHacia(puntosEvacuacionIntermedios[indiceRutaAlterna]);
                    }
                    else
                    {
                        IniciarEvacuacionDirecta();
                    }
                }
                break;

            case EstadoPersona.EvacuandoAPunto:
                if (puntoEncuentro != null)
                {
                    VerificarRecalculoPorObstaculo(puntoEncuentro.position + offsetEncuentro);
                }
                if (HaLlegadoADestino())
                {
                    estado = EstadoPersona.Llegado;
                    if (etiquetaEstado != null) etiquetaEstado.gameObject.SetActive(false);
                }
                break;

            case EstadoPersona.EsperandoGuia:
                if (comportamientoAlarma == ComportamientoAlarma.DesorientadaHastaGuia)
                {
                    temporizadorDesorientado -= Time.deltaTime;
                    if (temporizadorDesorientado <= 0f || HaLlegadoADestino())
                    {
                        Vector2 azar = Random.insideUnitCircle * 2.0f;
                        Vector3 puntoConfuso = centroDesorientado + new Vector3(azar.x, 0f, azar.y);
                        MoverHacia(puntoConfuso, 2.5f);
                        temporizadorDesorientado = Random.Range(1.2f, 2.2f);
                    }
                }
                else
                {
                    // Persona quieta mirando nerviosa alrededor
                    transform.Rotate(0f, Mathf.Sin(Time.time * 2.4f) * 35f * Time.deltaTime, 0f);
                }

                if (JugadorCercaParaGuiar())
                {
                    estado = EstadoPersona.SiguiendoJugador;
                    ConfigurarVelocidad(Mathf.Max(velocidadEvacuacion, 4.8f), true);
                    agente.stoppingDistance = 1.9f;
                    temporizadorSeguir = 0f;
                    MostrarEtiqueta("¡Gracias! Siguiéndote...", new Color(0.25f, 0.9f, 1f));
                }
                break;

            case EstadoPersona.SiguiendoJugador:
                if (jugador != null)
                {
                    temporizadorSeguir -= Time.deltaTime;
                    if (temporizadorSeguir <= 0f)
                    {
                        MoverHacia(jugador.position, 4.0f);
                        temporizadorSeguir = 0.25f;
                    }
                }

                // Cuando ya salió a la zona segura de Planta Baja o está cerca del punto de encuentro, termina solo
                bool enExteriorPlantaBaja = transform.position.y < 1.2f && transform.position.z < 1.2f;
                bool cercaEncuentro = puntoEncuentro != null && Vector3.Distance(transform.position, puntoEncuentro.position) < 14.0f;
                if (enExteriorPlantaBaja || cercaEncuentro)
                {
                    rescatado = true;
                    // Notifica al componente CivilRescatable para otorgar el puntaje al jugador (Patrón Observer)
                    CivilRescatable compRescate = GetComponent<CivilRescatable>();
                    if (compRescate != null) compRescate.MarcarComoRescatado();

                    string msgSalvo = compRescate != null
                        ? $"¡A salvo! (+{compRescate.PuntajeRescate} pts)"
                        : "¡A salvo!";
                    MostrarEtiqueta(msgSalvo, new Color(0.3f, 1f, 0.45f));
                    IniciarEvacuacionDirecta();
                }
                break;
        }
    }

    void ActualizarPatrulla()
    {
        if (puntosRutina == null || puntosRutina.Length == 0) return;

        if (temporizadorEspera > 0f)
        {
            temporizadorEspera -= Time.deltaTime;
            if (temporizadorEspera <= 0f)
            {
                indiceRutina = (indiceRutina + 1) % puntosRutina.Length;
                MoverHacia(puntosRutina[indiceRutina]);
            }
            return;
        }

        if (HaLlegadoADestino())
        {
            temporizadorEspera = Random.Range(tiempoEsperaMin, tiempoEsperaMax);
        }
    }

    void IniciarEvacuacionDirecta()
    {
        estado = EstadoPersona.EvacuandoAPunto;
        ConfigurarVelocidad(velocidadEvacuacion, true);
        agente.stoppingDistance = 0.8f;
        agente.autoBraking = true;

        if (puntoEncuentro != null)
        {
            MoverHacia(puntoEncuentro.position + offsetEncuentro, 4.0f);
        }
    }

    // Invocado cuando un NavMeshObstacle con carve bloquea una salida/pasillo durante la emergencia.
    public void RecalcularRutaEvacuacion()
    {
        if (agente == null || !agente.isOnNavMesh) return;

        if (estado == EstadoPersona.EvacuandoAPunto && puntoEncuentro != null)
        {
            MoverHacia(puntoEncuentro.position + offsetEncuentro, 4.0f);
        }
        else if (estado == EstadoPersona.EvacuandoRutaAlterna)
        {
            // Si el punto intermedio quedó bloqueado, pasa directo a recalcular hacia el punto de encuentro.
            IniciarEvacuacionDirecta();
        }
    }

    void VerificarRecalculoPorObstaculo(Vector3 destinoActual)
    {
        temporizadorRecalculo -= Time.deltaTime;
        if (temporizadorRecalculo > 0f) return;
        temporizadorRecalculo = 1.0f;

        if (!agente.pathPending && (!agente.hasPath || agente.pathStatus != NavMeshPathStatus.PathComplete))
        {
            if (estado == EstadoPersona.EvacuandoRutaAlterna && puntoEncuentro != null)
            {
                IniciarEvacuacionDirecta();
            }
            else
            {
                MoverHacia(destinoActual, 4.0f);
            }
        }
    }

    bool JugadorCercaParaGuiar()
    {
        if (jugador == null) return false;
        float dy = Mathf.Abs(transform.position.y - jugador.position.y);
        if (dy > 2.4f) return false;
        return Vector3.Distance(transform.position, jugador.position) <= distanciaGuia;
    }

    bool HaLlegadoADestino()
    {
        if (agente.pathPending) return false;
        if (!agente.hasPath) return true;
        return agente.remainingDistance <= agente.stoppingDistance + 0.15f;
    }

    void ConfigurarVelocidad(float vel, bool autoBraking)
    {
        agente.speed = vel;
        agente.acceleration = Mathf.Max(8f, vel * 2.8f);
        agente.autoBraking = autoBraking;
    }

    void AsegurarEnNavMesh()
    {
        if (agente.isOnNavMesh) return;
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 3.0f, NavMesh.AllAreas))
        {
            agente.Warp(hit.position);
        }
    }

    void MoverHacia(Vector3 destino, float radioMuestreo = 2.0f)
    {
        if (!agente.isOnNavMesh) return;
        if (NavMesh.SamplePosition(destino, out NavMeshHit hit, radioMuestreo, NavMesh.AllAreas))
        {
            agente.SetDestination(hit.position);
        }
        else
        {
            agente.SetDestination(destino);
        }
    }

    void ActualizarAnimacionRebote()
    {
        if (cuerpo == null || agente == null) return;
        float velMax = Mathf.Max(0.1f, agente.speed);
        float rapidez = Mathf.Clamp01(agente.velocity.magnitude / velMax);
        float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;
        cuerpo.localPosition = posicionCuerpoBase + Vector3.up * rebote;
    }

    void MostrarEtiqueta(string texto, Color color)
    {
        if (etiquetaEstado == null)
        {
            GameObject go = new GameObject("IndicadorEstado");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 2.25f, 0f);
            etiquetaEstado = go.AddComponent<TextMeshPro>();
            etiquetaEstado.alignment = TextAlignmentOptions.Center;
            etiquetaEstado.fontSize = 2.6f;
            etiquetaEstado.rectTransform.sizeDelta = new Vector2(4.5f, 1.4f);
        }

        etiquetaEstado.gameObject.SetActive(true);
        etiquetaEstado.text = texto;
        etiquetaEstado.color = color;
    }

    void ActualizarEtiquetaMirandoCamara()
    {
        if (etiquetaEstado == null || !etiquetaEstado.gameObject.activeSelf) return;
        if (camaraPrincipal == null && Camera.main != null) camaraPrincipal = Camera.main.transform;
        if (camaraPrincipal != null)
        {
            etiquetaEstado.transform.rotation = Quaternion.LookRotation(etiquetaEstado.transform.position - camaraPrincipal.position);
        }
    }

    void AplicarColor()
    {
        if (!usarColorPersonalizado || cuerpo == null) return;
        Renderer r = cuerpo.GetComponent<Renderer>();
        if (r == null) return;
        MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        r.GetPropertyBlock(mpb);
        mpb.SetColor(PropBaseColor, colorPersona);
        r.SetPropertyBlock(mpb);
    }
}
