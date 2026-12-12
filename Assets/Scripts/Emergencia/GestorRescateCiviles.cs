using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Supervisa el rescate de los 3 civiles desorientados/quietos.
/// Muestra el contador en pantalla y, al rescatar a todos, termina la partida
/// mostrando "¡TODOS ESTÁN A SALVO!" con opción de reiniciar con [R].
/// </summary>
public class GestorRescateCiviles : MonoBehaviour
{
    List<PersonaEvacuando> civilesPorRescatar = new List<PersonaEvacuando>();
    TextMeshProUGUI textoContador;
    GameObject panelVictoria;
    bool completado;
    ControladorPrimeraPersona controlador;
    SaludJugador salud;

    void Start()
    {
        controlador = GetComponent<ControladorPrimeraPersona>();
        salud = GetComponent<SaludJugador>();

        PersonaEvacuando[] todas = FindObjectsByType<PersonaEvacuando>();
        foreach (PersonaEvacuando p in todas)
        {
            if (p != null && p.RequiereRescate) civilesPorRescatar.Add(p);
        }

        CrearHUDRescate();
        ActualizarContador(0);
    }

    void Update()
    {
        if (completado)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        if (civilesPorRescatar.Count == 0) return;

        int rescatados = 0;
        for (int i = 0; i < civilesPorRescatar.Count; i++)
        {
            if (civilesPorRescatar[i] != null && civilesPorRescatar[i].FueRescatado)
                rescatados++;
        }

        ActualizarContador(rescatados);

        if (rescatados >= civilesPorRescatar.Count)
        {
            CompletarRescate();
        }
    }

    void ActualizarContador(int rescatados)
    {
        if (textoContador == null) return;
        textoContador.text = $"Civiles rescatados: {rescatados} / {civilesPorRescatar.Count}";
    }

    void CompletarRescate()
    {
        completado = true;
        if (salud != null) salud.MarcarVictoria();
        if (controlador != null) controlador.enabled = false;
        if (panelVictoria != null) panelVictoria.SetActive(true);
        Debug.Log("[Evacuaciones] ¡Todos los civiles están a salvo! Victoria.");
    }

    void CrearHUDRescate()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        // Contador discreto arriba a la izquierda
        GameObject contGo = new GameObject("ContadorRescateHUD");
        contGo.transform.SetParent(canvas.transform, false);
        RectTransform rtC = contGo.AddComponent<RectTransform>();
        rtC.anchorMin = new Vector2(0f, 1f);
        rtC.anchorMax = new Vector2(0f, 1f);
        rtC.pivot = new Vector2(0f, 1f);
        rtC.anchoredPosition = new Vector2(24f, -72f);
        rtC.sizeDelta = new Vector2(360f, 36f);

        textoContador = contGo.AddComponent<TextMeshProUGUI>();
        textoContador.alignment = TextAlignmentOptions.Left;
        textoContador.fontSize = 22f;
        textoContador.fontStyle = FontStyles.Bold;
        textoContador.color = new Color(0.75f, 1f, 0.78f);

        // Panel central de victoria "¡TODOS ESTÁN A SALVO!"
        panelVictoria = new GameObject("PanelVictoriaTodosASalvo");
        panelVictoria.transform.SetParent(canvas.transform, false);
        RectTransform rtP = panelVictoria.AddComponent<RectTransform>();
        rtP.anchorMin = Vector2.zero;
        rtP.anchorMax = Vector2.one;
        rtP.offsetMin = Vector2.zero;
        rtP.offsetMax = Vector2.zero;

        Image fondo = panelVictoria.AddComponent<Image>();
        fondo.color = new Color(0.05f, 0.28f, 0.14f, 0.82f);

        GameObject txtGo = new GameObject("TextoVictoria");
        txtGo.transform.SetParent(panelVictoria.transform, false);
        RectTransform rtT = txtGo.AddComponent<RectTransform>();
        rtT.anchorMin = new Vector2(0.5f, 0.5f);
        rtT.anchorMax = new Vector2(0.5f, 0.5f);
        rtT.sizeDelta = new Vector2(900f, 260f);

        TextMeshProUGUI tmp = txtGo.AddComponent<TextMeshProUGUI>();
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 46f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.text = "¡TODOS ESTÁN A SALVO!\n\n<size=28>Rescataste a los 3 civiles.\nPulsa [R] para volver a jugar</size>";

        panelVictoria.SetActive(false);
    }
}
