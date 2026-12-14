using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>

/// COMPONENTE DE DEFENSA: SistemaPuntajeRescate

/// Responsabilidad única (SRP):
///   1. Descubre todos los <see cref="CivilRescatable"/> de la escena al iniciar.
///   2. Escucha el evento <see cref="CivilRescatable.AlRescatarCivil"/>.

/// </summary>
public class SistemaPuntajeRescate : MonoBehaviour
{
    readonly List<CivilRescatable> todosLosRescatables = new List<CivilRescatable>();
    readonly List<CivilRescatable> rescatados = new List<CivilRescatable>();

    int puntajeTotal;
    bool partidaGanada;
    float tiempoAvisoPuntaje;

    ControladorPrimeraPersona controlador;
    SaludJugador salud;

    // Elementos de interfaz (creados dinámicamente en el Canvas del HUD)
    TextMeshProUGUI textoPuntajeYContador;
    TextMeshProUGUI textoNotificacionPuntos;
    GameObject panelVictoria;
    TextMeshProUGUI textoVictoriaDetalle;

    public int PuntajeTotal => puntajeTotal;
    public int TotalRescatados => rescatados.Count;
    public int TotalPorRescatar => todosLosRescatables.Count;

    void OnEnable()
    {
        // Suscripción al evento del patrón Observer
        CivilRescatable.AlRescatarCivil += OnCivilRescatado;
    }

    void OnDisable()
    {
        // Buena práctica: desuscribirse para evitar fugas de memoria al recargar la escena
        CivilRescatable.AlRescatarCivil -= OnCivilRescatado;
    }

    void Start()
    {
        controlador = GetComponent<ControladorPrimeraPersona>();
        salud = GetComponent<SaludJugador>();

        // Detecta automáticamente a todos los civiles que tengan el componente CivilRescatable
        CivilRescatable[] encontrados = FindObjectsByType<CivilRescatable>();
        foreach (CivilRescatable civil in encontrados)
        {
            if (civil != null) todosLosRescatables.Add(civil);
        }

        CrearHUD();
        ActualizarHUD();
    }

    void Update()
    {
        if (tiempoAvisoPuntaje > 0f)
        {
            tiempoAvisoPuntaje -= Time.deltaTime;
            if (tiempoAvisoPuntaje <= 0f && textoNotificacionPuntos != null)
            {
                textoNotificacionPuntos.text = "";
            }
        }

        if (partidaGanada && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    /// <summary>
    /// Callback ejecutado automáticamente cuando cualquier CivilRescatable llega a la zona segura.
    /// </summary>
    void OnCivilRescatado(CivilRescatable civil)
    {
        if (civil == null || rescatados.Contains(civil)) return;

        rescatados.Add(civil);
        puntajeTotal += civil.PuntajeRescate;

        ActualizarHUD();
        MostrarNotificacion($"¡Rescataste a {civil.NombreCivil}! +{civil.PuntajeRescate} pts");

        // Si ya se rescataron todos los civiles de la escena, se declara victoria
        if (todosLosRescatables.Count > 0 && rescatados.Count >= todosLosRescatables.Count)
        {
            FinalizarConVictoria();
        }
    }

    void ActualizarHUD()
    {
        if (textoPuntajeYContador == null) return;
        textoPuntajeYContador.text = $"Puntaje: {puntajeTotal} pts  |  Rescatados: {rescatados.Count} / {todosLosRescatables.Count}";
    }

    void MostrarNotificacion(string mensaje)
    {
        if (textoNotificacionPuntos == null) return;
        textoNotificacionPuntos.text = mensaje;
        tiempoAvisoPuntaje = 4.0f;
    }

    void FinalizarConVictoria()
    {
        partidaGanada = true;
        if (salud != null) salud.MarcarVictoria();
        if (controlador != null) controlador.enabled = false;

        if (textoVictoriaDetalle != null)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("¡TODOS ESTÁN A SALVO!");
            sb.AppendLine();
            sb.AppendLine($"<size=32>Puntaje Total: {puntajeTotal} pts</size>");
            sb.AppendLine("<size=22>");
            foreach (CivilRescatable c in rescatados)
            {
                sb.AppendLine($"• {c.NombreCivil} ({c.RolCivil}): +{c.PuntajeRescate} pts");
            }
            sb.AppendLine();
            sb.Append("Pulsa [R] para volver a jugar</size>");
            textoVictoriaDetalle.text = sb.ToString();
        }

        if (panelVictoria != null) panelVictoria.SetActive(true);
        Debug.Log($"[SistemaPuntajeRescate] ¡Todos están a salvo! Puntaje final: {puntajeTotal} pts.");
    }

    void CrearHUD()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        // 1. Marcador permanente arriba a la izquierda (Puntaje + Rescatados)
        GameObject contGo = new GameObject("PuntajeRescateHUD");
        contGo.transform.SetParent(canvas.transform, false);
        RectTransform rtC = contGo.AddComponent<RectTransform>();
        rtC.anchorMin = new Vector2(0f, 1f);
        rtC.anchorMax = new Vector2(0f, 1f);
        rtC.pivot = new Vector2(0f, 1f);
        rtC.anchoredPosition = new Vector2(24f, -72f);
        rtC.sizeDelta = new Vector2(560f, 38f);

        textoPuntajeYContador = contGo.AddComponent<TextMeshProUGUI>();
        textoPuntajeYContador.alignment = TextAlignmentOptions.Left;
        textoPuntajeYContador.fontSize = 23f;
        textoPuntajeYContador.fontStyle = FontStyles.Bold;
        textoPuntajeYContador.color = new Color(0.82f, 1f, 0.72f);

        // 2. Aviso flotante central-superior al sumar puntos por rescate
        GameObject notifGo = new GameObject("NotificacionPuntajeHUD");
        notifGo.transform.SetParent(canvas.transform, false);
        RectTransform rtN = notifGo.AddComponent<RectTransform>();
        rtN.anchorMin = new Vector2(0.5f, 1f);
        rtN.anchorMax = new Vector2(0.5f, 1f);
        rtN.pivot = new Vector2(0.5f, 1f);
        rtN.anchoredPosition = new Vector2(0f, -72f);
        rtN.sizeDelta = new Vector2(860f, 44f);

        textoNotificacionPuntos = notifGo.AddComponent<TextMeshProUGUI>();
        textoNotificacionPuntos.alignment = TextAlignmentOptions.Center;
        textoNotificacionPuntos.fontSize = 26f;
        textoNotificacionPuntos.fontStyle = FontStyles.Bold;
        textoNotificacionPuntos.color = new Color(1f, 0.92f, 0.30f);
        textoNotificacionPuntos.text = "";

        // 3. Pantalla de victoria al rescatar a todos
        panelVictoria = new GameObject("PanelVictoriaPuntaje");
        panelVictoria.transform.SetParent(canvas.transform, false);
        RectTransform rtP = panelVictoria.AddComponent<RectTransform>();
        rtP.anchorMin = Vector2.zero;
        rtP.anchorMax = Vector2.one;
        rtP.offsetMin = Vector2.zero;
        rtP.offsetMax = Vector2.zero;

        Image fondo = panelVictoria.AddComponent<Image>();
        fondo.color = new Color(0.05f, 0.28f, 0.14f, 0.86f);

        GameObject txtGo = new GameObject("TextoVictoriaPuntaje");
        txtGo.transform.SetParent(panelVictoria.transform, false);
        RectTransform rtT = txtGo.AddComponent<RectTransform>();
        rtT.anchorMin = new Vector2(0.5f, 0.5f);
        rtT.anchorMax = new Vector2(0.5f, 0.5f);
        rtT.sizeDelta = new Vector2(960f, 420f);

        textoVictoriaDetalle = txtGo.AddComponent<TextMeshProUGUI>();
        textoVictoriaDetalle.alignment = TextAlignmentOptions.Center;
        textoVictoriaDetalle.fontSize = 44f;
        textoVictoriaDetalle.fontStyle = FontStyles.Bold;
        textoVictoriaDetalle.color = Color.white;

        panelVictoria.SetActive(false);
    }
}
