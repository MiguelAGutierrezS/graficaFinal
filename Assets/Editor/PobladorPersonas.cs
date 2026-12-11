using System.Collections.Generic;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Crea el punto de encuentro exterior, configura el NavMeshSurface del edificio completo
/// y reparte 24 personas con NavMesh en los 5 niveles (Planta Baja + 4 pisos),
/// con rutinas previas por aulas/pasillos, velocidades/rutas variadas y personas desorientadas.
/// </summary>
public static class PobladorPersonas
{
    const float PasoPiso = 3.70f;
    const string RutaPrefabPersona = "Assets/Prefabs/Persona.prefab";

    struct ConfigPersona
    {
        public string nombre;
        public Vector3 posInicial;
        public Vector3[] rutina;
        public PersonaEvacuando.ComportamientoAlarma comportamiento;
        public float velRutina;
        public float velEvacuacion;
        public Vector3[] rutaAlterna;
        public Color color;
    }

    public static Transform CrearZonaEncuentro(Transform raizEdificio, Material matPatio)
    {
        // Patio exterior Sur (Z: -10..0, X: 0..82) para que el NavMesh cubra hasta el punto de encuentro
        GameObject piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
        piso.name = "Patio_Encuentro_Exterior";
        piso.transform.SetParent(raizEdificio, false);
        piso.transform.localPosition = new Vector3(41.0f, -0.10f, -5.0f);
        piso.transform.localScale = new Vector3(82.6f, 0.20f, 10.0f);
        if (matPatio != null && piso.TryGetComponent<Renderer>(out var r)) r.sharedMaterial = matPatio;

        GameObject punto = new GameObject("PuntoEncuentro");
        punto.transform.SetParent(raizEdificio, false);
        punto.transform.localPosition = new Vector3(38.0f, 0.0f, -6.5f);

        // Señalización visual del Punto de Encuentro (disco verde en el suelo + letrero)
        GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pad.name = "Marcador_Zona_Segura";
        pad.transform.SetParent(punto.transform, false);
        pad.transform.localPosition = new Vector3(0f, 0.02f, 0f);
        pad.transform.localScale = new Vector3(5.5f, 0.02f, 5.5f);
        if (pad.TryGetComponent<Collider>(out var c)) Object.DestroyImmediate(c);
        Material matVerde = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Mat_Salida.mat");
        if (matVerde != null && pad.TryGetComponent<Renderer>(out var rp)) rp.sharedMaterial = matVerde;

        GameObject poste = GameObject.CreatePrimitive(PrimitiveType.Cube);
        poste.name = "Poste_PuntoEncuentro";
        poste.transform.SetParent(punto.transform, false);
        poste.transform.localPosition = new Vector3(0f, 1.35f, -2.5f);
        poste.transform.localScale = new Vector3(0.14f, 2.7f, 0.14f);

        GameObject lbl = new GameObject("Letrero_PuntoEncuentro");
        lbl.transform.SetParent(punto.transform, false);
        lbl.transform.localPosition = new Vector3(0f, 2.85f, -2.5f);
        TextMeshPro tmp = lbl.AddComponent<TextMeshPro>();
        tmp.text = "PUNTO DE ENCUENTRO";
        tmp.fontSize = 4.2f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.10f, 0.72f, 0.28f);
        tmp.rectTransform.sizeDelta = new Vector2(8f, 1.8f);

        return punto.transform;
    }

    public static NavMeshSurface ConfigurarYHornearNavMesh(Transform raizEdificio)
    {
        GameObject navObj = GameObject.Find("Navegacion");
        if (navObj == null)
        {
            navObj = new GameObject("Navegacion");
            Undo.RegisterCreatedObjectUndo(navObj, "Crear Navegacion");
        }
        navObj.transform.SetParent(raizEdificio, false);
        navObj.transform.localPosition = Vector3.zero;

        NavMeshSurface surface = navObj.GetComponent<NavMeshSurface>();
        if (surface == null) surface = navObj.AddComponent<NavMeshSurface>();

        surface.agentTypeID = 0;
        surface.collectObjects = CollectObjects.All;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.BuildNavMesh();
        EditorUtility.SetDirty(surface);
        return surface;
    }

    public static List<PersonaEvacuando> PoblarPersonas(Transform raizEdificio, Transform puntoEncuentro, Transform jugador)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefabPersona);
        List<PersonaEvacuando> creadas = new List<PersonaEvacuando>();
        if (prefab == null)
        {
            Debug.LogWarning($"[Evacuaciones] No se encontró {RutaPrefabPersona}");
            return creadas;
        }

        GameObject grupo = new GameObject("Personas_Edificio");
        grupo.transform.SetParent(raizEdificio, false);

        // Excluir las cápsulas de las personas al hornear el NavMesh para no perforar el suelo
        NavMeshModifier mod = grupo.AddComponent<NavMeshModifier>();
        mod.overrideArea = false;
        mod.ignoreFromBuild = true;
        mod.applyToChildren = true;

        ConfigPersona[] lista = Definir24Personas();
        for (int i = 0; i < lista.Length; i++)
        {
            ConfigPersona cfg = lista[i];
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, grupo.transform);
            inst.name = cfg.nombre;
            inst.transform.localPosition = cfg.posInicial;

            PersonaEvacuando comp = inst.GetComponent<PersonaEvacuando>();
            if (comp == null) continue;

            // Variar ligeramente la inclinación/escala en el offset del punto de encuentro
            float ang = (i / (float)lista.Length) * Mathf.PI * 2f;
            float rad = 1.6f + (i % 3) * 1.1f;
            Vector3 offset = new Vector3(Mathf.Cos(ang) * rad, 0f, Mathf.Sin(ang) * rad);

            SerializedObject so = new SerializedObject(comp);
            so.FindProperty("puntoEncuentro").objectReferenceValue = puntoEncuentro;
            if (jugador != null) so.FindProperty("jugador").objectReferenceValue = jugador;
            so.FindProperty("velocidadRutina").floatValue = cfg.velRutina;
            so.FindProperty("velocidadEvacuacion").floatValue = cfg.velEvacuacion;
            so.FindProperty("comportamientoAlarma").enumValueIndex = (int)cfg.comportamiento;
            so.FindProperty("offsetEncuentro").vector3Value = offset;
            so.FindProperty("tiempoEsperaMin").floatValue = 0.6f + (i % 3) * 0.4f;
            so.FindProperty("tiempoEsperaMax").floatValue = 1.8f + (i % 4) * 0.5f;
            so.FindProperty("usarColorPersonalizado").boolValue = true;
            so.FindProperty("colorPersona").colorValue = cfg.color;

            SerializedProperty pRutina = so.FindProperty("puntosRutina");
            pRutina.arraySize = cfg.rutina.Length;
            for (int r = 0; r < cfg.rutina.Length; r++)
                pRutina.GetArrayElementAtIndex(r).vector3Value = cfg.rutina[r];

            SerializedProperty pAlt = so.FindProperty("puntosEvacuacionIntermedios");
            if (cfg.rutaAlterna != null && cfg.rutaAlterna.Length > 0)
            {
                pAlt.arraySize = cfg.rutaAlterna.Length;
                for (int a = 0; a < cfg.rutaAlterna.Length; a++)
                    pAlt.GetArrayElementAtIndex(a).vector3Value = cfg.rutaAlterna[a];
            }
            else
            {
                pAlt.arraySize = 0;
            }
            so.ApplyModifiedProperties();

            if (inst.TryGetComponent<NavMeshAgent>(out var agente))
            {
                SerializedObject soAg = new SerializedObject(agente);
                soAg.FindProperty("avoidancePriority").intValue = 30 + (i % 40);
                soAg.ApplyModifiedProperties();
            }

            creadas.Add(comp);
        }

        return creadas;
    }

    static ConfigPersona[] Definir24Personas()
    {
        float y0 = 0f;
        float y1 = PasoPiso;        // 3.70
        float y2 = 2f * PasoPiso;   // 7.40
        float y3 = 3f * PasoPiso;   // 11.10
        float y4 = 4f * PasoPiso;   // 14.80

        Color azul = new Color(0.18f, 0.42f, 0.82f);
        Color verde = new Color(0.18f, 0.62f, 0.42f);
        Color celeste = new Color(0.20f, 0.65f, 0.78f);
        Color gris = new Color(0.38f, 0.42f, 0.48f);
        Color morado = new Color(0.48f, 0.30f, 0.72f);
        Color alerta = new Color(0.95f, 0.55f, 0.12f);

        return new ConfigPersona[]
        {
            // ================= PLANTA BAJA (4 personas) =================
            new ConfigPersona {
                nombre = "Persona_01_PB_Biblioteca",
                posInicial = new Vector3(52.0f, y0, 11.5f),
                rutina = new[] { new Vector3(52.0f, y0, 11.5f), new Vector3(54.0f, y0, 5.5f), new Vector3(40.5f, y0, 5.5f), new Vector3(40.5f, y0, 11.0f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 1.9f, velEvacuacion = 4.6f, color = azul
            },
            new ConfigPersona {
                nombre = "Persona_02_PB_SalaMaestro",
                posInicial = new Vector3(22.0f, y0, 14.2f),
                rutina = new[] { new Vector3(22.0f, y0, 14.2f), new Vector3(26.2f, y0, 12.2f), new Vector3(14.0f, y0, 11.2f), new Vector3(9.6f, y0, 15.0f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.RutaAlterna,
                rutaAlterna = new[] { new Vector3(14.0f, y0, 4.0f), new Vector3(24.0f, y0, -2.0f) },
                velRutina = 2.2f, velEvacuacion = 3.8f, color = verde
            },
            new ConfigPersona {
                nombre = "Persona_03_PB_PasilloEste",
                posInicial = new Vector3(68.5f, y0, 5.0f),
                rutina = new[] { new Vector3(68.5f, y0, 5.0f), new Vector3(68.9f, y0, 11.5f), new Vector3(74.0f, y0, 16.5f), new Vector3(78.5f, y0, 11.5f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.RutaAlterna,
                rutaAlterna = new[] { new Vector3(74.0f, y0, 2.0f), new Vector3(58.0f, y0, -2.5f) },
                velRutina = 2.4f, velEvacuacion = 5.4f, color = celeste
            },
            new ConfigPersona {
                nombre = "Persona_04_PB_BancasOeste",
                posInicial = new Vector3(11.5f, y0, 6.0f),
                rutina = new[] { new Vector3(11.5f, y0, 6.0f), new Vector3(19.0f, y0, 5.5f), new Vector3(28.0f, y0, 11.0f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 1.7f, velEvacuacion = 3.5f, color = gris
            },

            // ================= PRIMER PISO (5 personas) =================
            new ConfigPersona {
                nombre = "Persona_05_P1_Aula101",
                posInicial = new Vector3(40.8f, y1, 13.5f),
                rutina = new[] { new Vector3(40.8f, y1, 13.5f), new Vector3(40.8f, y1, 9.4f), new Vector3(43.0f, y1, 9.4f), new Vector3(43.0f, y1, 5.5f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 2.0f, velEvacuacion = 4.9f, color = azul
            },
            new ConfigPersona {
                nombre = "Persona_06_P1_DesorientadaTerraza",
                posInicial = new Vector3(15.0f, y1, 9.4f),
                rutina = new[] { new Vector3(15.0f, y1, 9.4f), new Vector3(7.0f, y1, 9.4f), new Vector3(18.0f, y1, 9.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.DesorientadaHastaGuia,
                velRutina = 1.8f, velEvacuacion = 4.6f, color = alerta
            },
            new ConfigPersona {
                nombre = "Persona_07_P1_Aula103_Pasillo",
                posInicial = new Vector3(44.8f, y1, 13.0f),
                rutina = new[] { new Vector3(44.8f, y1, 13.0f), new Vector3(44.8f, y1, 9.4f), new Vector3(56.0f, y1, 9.4f), new Vector3(63.6f, y1, 13.0f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.RutaAlterna,
                rutaAlterna = new[] { new Vector3(22.0f, y1, 9.4f), new Vector3(28.2f, y1, 12.2f) },
                velRutina = 2.5f, velEvacuacion = 5.6f, color = verde
            },
            new ConfigPersona {
                nombre = "Persona_08_P1_Aula104_106",
                posInicial = new Vector3(46.9f, y1, 5.4f),
                rutina = new[] { new Vector3(46.9f, y1, 5.4f), new Vector3(46.9f, y1, 9.4f), new Vector3(65.9f, y1, 9.4f), new Vector3(65.9f, y1, 5.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 2.1f, velEvacuacion = 4.1f, color = morado
            },
            new ConfigPersona {
                nombre = "Persona_09_P1_ZonaSillas",
                posInicial = new Vector3(69.5f, y1, 12.5f),
                rutina = new[] { new Vector3(69.5f, y1, 12.5f), new Vector3(69.5f, y1, 9.4f), new Vector3(79.0f, y1, 9.4f), new Vector3(50.0f, y1, 9.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 1.9f, velEvacuacion = 3.7f, color = celeste
            },

            // ================= SEGUNDO PISO (5 personas) =================
            new ConfigPersona {
                nombre = "Persona_10_P2_Aula201_202",
                posInicial = new Vector3(40.9f, y2, 13.0f),
                rutina = new[] { new Vector3(40.9f, y2, 13.0f), new Vector3(40.9f, y2, 9.4f), new Vector3(43.1f, y2, 9.4f), new Vector3(43.1f, y2, 5.5f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 2.2f, velEvacuacion = 5.2f, color = azul
            },
            new ConfigPersona {
                nombre = "Persona_11_P2_Aula208_Pasillo",
                posInicial = new Vector3(15.8f, y2, 13.2f),
                rutina = new[] { new Vector3(15.8f, y2, 13.2f), new Vector3(15.8f, y2, 9.4f), new Vector3(26.0f, y2, 9.4f), new Vector3(15.8f, y2, 5.5f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.RutaAlterna,
                rutaAlterna = new[] { new Vector3(36.0f, y2, 9.4f), new Vector3(28.2f, y2, 12.2f) },
                velRutina = 2.0f, velEvacuacion = 4.3f, color = verde
            },
            new ConfigPersona {
                nombre = "Persona_12_P2_Aula205",
                posInicial = new Vector3(63.7f, y2, 13.2f),
                rutina = new[] { new Vector3(63.7f, y2, 13.2f), new Vector3(63.7f, y2, 9.4f), new Vector3(70.0f, y2, 9.4f), new Vector3(69.9f, y2, 5.5f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 2.6f, velEvacuacion = 5.8f, color = celeste
            },
            new ConfigPersona {
                nombre = "Persona_13_P2_QuietaPasillo",
                posInicial = new Vector3(44.5f, y2, 9.4f),
                rutina = new[] { new Vector3(44.5f, y2, 9.4f), new Vector3(44.7f, y2, 13.2f), new Vector3(38.0f, y2, 9.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.QuietaHastaGuia,
                velRutina = 1.7f, velEvacuacion = 4.7f, color = alerta
            },
            new ConfigPersona {
                nombre = "Persona_14_P2_Direccion",
                posInicial = new Vector3(23.7f, y2, 5.5f),
                rutina = new[] { new Vector3(23.7f, y2, 5.5f), new Vector3(23.7f, y2, 9.4f), new Vector3(34.0f, y2, 9.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 1.8f, velEvacuacion = 3.4f, color = gris
            },

            // ================= TERCER PISO (5 personas) =================
            new ConfigPersona {
                nombre = "Persona_15_P3_Aula301",
                posInicial = new Vector3(40.9f, y3, 13.2f),
                rutina = new[] { new Vector3(40.9f, y3, 13.2f), new Vector3(40.9f, y3, 9.4f), new Vector3(46.9f, y3, 9.4f), new Vector3(46.9f, y3, 5.5f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 2.3f, velEvacuacion = 5.3f, color = azul
            },
            new ConfigPersona {
                nombre = "Persona_16_P3_Aula306_307",
                posInicial = new Vector3(65.9f, y3, 5.5f),
                rutina = new[] { new Vector3(65.9f, y3, 5.5f), new Vector3(65.9f, y3, 9.4f), new Vector3(69.9f, y3, 9.4f), new Vector3(69.9f, y3, 5.5f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 2.0f, velEvacuacion = 4.2f, color = morado
            },
            new ConfigPersona {
                nombre = "Persona_17_P3_Aula308_309",
                posInicial = new Vector3(15.8f, y3, 5.5f),
                rutina = new[] { new Vector3(15.8f, y3, 5.5f), new Vector3(15.8f, y3, 9.4f), new Vector3(15.8f, y3, 13.2f), new Vector3(24.0f, y3, 9.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.RutaAlterna,
                rutaAlterna = new[] { new Vector3(28.2f, y3, 12.2f), new Vector3(28.2f, y1, 12.2f) },
                velRutina = 2.1f, velEvacuacion = 5.0f, color = verde
            },
            new ConfigPersona {
                nombre = "Persona_18_P3_PasilloCentro",
                posInicial = new Vector3(54.0f, y3, 9.4f),
                rutina = new[] { new Vector3(54.0f, y3, 9.4f), new Vector3(63.7f, y3, 9.4f), new Vector3(63.7f, y3, 13.2f), new Vector3(36.0f, y3, 9.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 2.7f, velEvacuacion = 6.0f, color = celeste
            },
            new ConfigPersona {
                nombre = "Persona_19_P3_Banos",
                posInicial = new Vector3(78.9f, y3, 9.4f),
                rutina = new[] { new Vector3(78.9f, y3, 9.4f), new Vector3(78.9f, y3, 13.0f), new Vector3(78.9f, y3, 5.5f), new Vector3(60.0f, y3, 9.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 1.6f, velEvacuacion = 3.6f, color = gris
            },

            // ================= CUARTO PISO: LABS + AUDITORIO (5 personas) =================
            new ConfigPersona {
                nombre = "Persona_20_P4_Lab41",
                posInicial = new Vector3(40.9f, y4, 13.2f),
                rutina = new[] { new Vector3(40.9f, y4, 13.2f), new Vector3(35.5f, y4, 16.2f), new Vector3(40.9f, y4, 9.4f), new Vector3(43.1f, y4, 5.5f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 2.1f, velEvacuacion = 4.9f, color = azul
            },
            new ConfigPersona {
                nombre = "Persona_21_P4_Lab43_45",
                posInicial = new Vector3(44.7f, y4, 13.2f),
                rutina = new[] { new Vector3(44.7f, y4, 13.2f), new Vector3(50.5f, y4, 16.2f), new Vector3(44.7f, y4, 9.4f), new Vector3(63.7f, y4, 13.2f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.RutaAlterna,
                rutaAlterna = new[] { new Vector3(36.0f, y4, 9.4f), new Vector3(28.2f, y4, 12.2f) },
                velRutina = 2.4f, velEvacuacion = 5.5f, color = verde
            },
            new ConfigPersona {
                nombre = "Persona_22_P4_DesorientadaAuditorio",
                posInicial = new Vector3(17.2f, y4, 10.5f),
                rutina = new[] { new Vector3(17.2f, y4, 10.5f), new Vector3(11.0f, y4, 10.5f), new Vector3(21.5f, y4, 9.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.DesorientadaHastaGuia,
                velRutina = 1.9f, velEvacuacion = 4.8f, color = alerta
            },
            new ConfigPersona {
                nombre = "Persona_23_P4_Auditorio",
                posInicial = new Vector3(8.5f, y4, 10.5f),
                rutina = new[] { new Vector3(8.5f, y4, 10.5f), new Vector3(4.0f, y4, 10.5f), new Vector3(16.0f, y4, 10.5f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 1.8f, velEvacuacion = 4.4f, color = morado
            },
            new ConfigPersona {
                nombre = "Persona_24_P4_Lab46",
                posInicial = new Vector3(65.9f, y4, 5.5f),
                rutina = new[] { new Vector3(65.9f, y4, 5.5f), new Vector3(61.0f, y4, 3.7f), new Vector3(65.9f, y4, 9.4f), new Vector3(52.0f, y4, 9.4f) },
                comportamiento = PersonaEvacuando.ComportamientoAlarma.EvacuacionDirecta,
                velRutina = 2.2f, velEvacuacion = 5.7f, color = celeste
            }
        };
    }
}
