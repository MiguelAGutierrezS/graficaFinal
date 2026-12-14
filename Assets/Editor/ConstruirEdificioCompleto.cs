using System.Collections.Generic;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.Rendering;

/// <summary>
/// Construye el edificio completo de 4 pisos (82m x 21m):
/// - Aulas ampliadas (11.4m) con mínimo 6 filas de pupitres (excepto el aula final cerca del baño).
/// - Laboratorios del 4to piso (11.4m) con 6 filas, mesas pegadas a ambas paredes y pasillo central.
/// - Salón Auditorio en el ala oeste del 4to piso.
/// - Ascensores en los 4 niveles frente a las escaleras con muro gris-azulado y puertas dobles.
/// - Escaleras anchas en U rediseñadas (zanca blanca, postes metálicos, pasamanos madera rojiza)
///   y barandilla del último piso sin invadir el descanso.
/// - Fachada exterior blanca con retícula, portal gris, celosía, marco rojo y techo.
/// </summary>
public static class ConstruirEdificioCompleto
{
    const float AnchoTotal = 82.0f;
    const float FondoTotal = 21.0f;
    const float XInicioCuerpo = 19.0f;
    const float AlturaLibre = 3.50f;
    const float GrosorLosa = 0.20f;
    const float PasoPiso = AlturaLibre + GrosorLosa; // 3.70 m por nivel
    const float GrosorPared = 0.22f;
    const float AlturaPuerta = 2.35f;
    const float AlturaAntepecho = 1.05f;
    const float AlturaSupVentana = 2.65f;

    // Caja de escaleras vertical alineada en los 4 niveles (6.4m de ancho -> 3.0m por tramo)
    const float EscXMin = 25.0f;
    const float EscXMax = 31.4f;
    const float EscZMin = 14.0f;
    const float EscZMax = 21.0f;

    // Caja de ascensores alineada verticalmente en los 4 pisos, frente a las escaleras (Z = 7.4 mirando +Z)
    const float AscXMin = 25.4f;
    const float AscXMax = 33.6f;
    const float AscZMin = 3.8f;
    const float AscZMax = 7.4f;

    const string RutaMatPared = "Assets/Materiales/Mat_Pared.mat";
    const string RutaMatPiso = "Assets/Materiales/Mat_Piso.mat";
    const string RutaShaderSenal = "Assets/Shaders/SG_SenalEmergencia.shadergraph";
    const string RutaMatSenal = "Assets/Materiales/Mat_SenalEmergencia.mat";
    const string RutaPrefabFuego = "Assets/Prefabs/Fuego.prefab";
    const string RutaPrefabAlarma = "Assets/Prefabs/Marcador_Alarma.prefab";
    const string RutaPrefabSalida = "Assets/Prefabs/Marcador_Salida.prefab";
    const string CarpetaMatEdificio = "Assets/Materiales/Edificio";

    static Material matPared, matPiso, matLosa, matEscalera, matBarandal, matAscensor, matMuroAscensor, matMarco;
    static Material matMadera, matBarroteTerraza, matPasamanosEscalera, matPuertaMadera, matPilar;
    static Material matFachadaBlanca, matMarcoRojo, matPortalGris, matTechoMetal, matCelosia;
    static Material matVidrioVentana, matVidrioCorrediza, matSenalEmergencia, matEscombros;

    [MenuItem("Evacuaciones/Construir Edificio Completo (4 Pisos)")]
    public static void ConstruirConDialogo()
    {
        if (!EditorUtility.DisplayDialog(
            "Construir Edificio Completo (4 Pisos)",
            "Se reconstruirá 'Edificio_4Pisos' (82m x 21m) con aulas de 6+ filas, laboratorios de pared a pared con pasillo central, ascensores en los 4 pisos frente a las escaleras, escaleras rediseñadas, Auditorio y sistema de incendio.",
            "Construir",
            "Cancelar"))
        {
            return;
        }

        EjecutarConstruccion(true);
    }

    public static void EjecutarConstruccion(bool mostrarDialogo = false)
    {
        CargarMateriales();

        GameObject edificioAnterior = GameObject.Find("Edificio");
        if (edificioAnterior != null)
        {
            Undo.RecordObject(edificioAnterior, "Desactivar Edificio anterior");
            edificioAnterior.SetActive(false);
        }

        GameObject raizExistente = GameObject.Find("Edificio_4Pisos");
        if (raizExistente != null)
        {
            Undo.DestroyObjectImmediate(raizExistente);
        }

        GameObject raiz = new GameObject("Edificio_4Pisos");
        Undo.RegisterCreatedObjectUndo(raiz, "Crear Edificio_4Pisos");

        List<Fuego> fuegosIniciales = new List<Fuego>();
        List<Fuego> fuegosPropagacion = new List<Fuego>();
        List<Light> todasLasLucesAlarma = new List<Light>();
        List<Light> todasLasLucesNormales = new List<Light>();
        List<SenalSalidaEmergencia> todasLasSenales = new List<SenalSalidaEmergencia>();

        // 1. Planta Baja (Nivel 0: Y = 0.00)
        SenalSalidaEmergencia senalPasilloBloqueable = ConstruirPlantaBajaNivel(
            raiz.transform, fuegosIniciales, fuegosPropagacion, todasLasLucesAlarma, todasLasLucesNormales, todasLasSenales);

        // 2. Primer Piso (Nivel 1: Y = 3.70) - Terraza cubierta + Aulas 101..107 + Ascensores
        ConstruirSegundoPisoNivel(
            raiz.transform, fuegosIniciales, fuegosPropagacion, todasLasLucesAlarma, todasLasLucesNormales, todasLasSenales);

        // 3. Segundo Piso (Nivel 2: Y = 7.40) - Aulas 201..209 + Ascensores
        ConstruirPisoSuperior(raiz.transform, "Segundo_Piso", 2, 200, true, false,
            fuegosIniciales, fuegosPropagacion, todasLasLucesAlarma, todasLasLucesNormales, todasLasSenales);

        // 4. Tercer Piso (Nivel 3: Y = 11.10) - Aulas 301..309 + Ascensores (igual a pisos 1 y 2)
        ConstruirPisoSuperior(raiz.transform, "Tercer_Piso", 3, 300, true, false,
            fuegosIniciales, fuegosPropagacion, todasLasLucesAlarma, todasLasLucesNormales, todasLasSenales);

        // 5. Cuarto Piso (Nivel 4: Y = 14.80) - Laboratorios 41..47 + Salón Auditorio + Ascensores
        ConstruirPisoSuperior(raiz.transform, "Cuarto_Piso", 4, 40, false, true,
            fuegosIniciales, fuegosPropagacion, todasLasLucesAlarma, todasLasLucesNormales, todasLasSenales);

        // 6. Fachada Exterior Arquitectónica para Planta Baja + 4 Pisos (5 niveles = 18.50m)
        ConstruirFachadaYTecho(raiz.transform, 5);

        // 6B. Plaza exterior (Norte, Z > 21), zona de ajedrez, cancha con alambrado y parte trasera (Este, X > 82)
        ConstruirPlazaExterior.ConstruirPlazaYParteTrasera(raiz.transform);

        // 6C. Parqueo de la facultad (Sur, Z < 0), motos con calamina, banderas, Caja y pasillo Biblioteca/CI Redes con rejas cerradas
        ConstruirParqueoYPasilloPB.ConstruirTodo(raiz.transform);

        // 6D. Decoración navideña en todos los pasillos, aulas, laboratorios, oficinas y vestíbulos
        DecoradorNavideno.DecorarEdificioCompleto(raiz.transform);

        // 7. Extintores recogibles, Propagador de incendio y Ruta Bloqueada con NavMeshObstacle (carve)
        CrearExtintoresEdificio(raiz.transform);
        PropagadorIncendio propagador = CrearPropagadorIncendio(raiz.transform, fuegosPropagacion);
        RutaBloqueada rutaBloqueada = CrearRutaBloqueadaPasilloEste(raiz.transform, senalPasilloBloqueable);

        // 8. Zona de Encuentro exterior, 24 Personas con NavMesh y horneado del NavMeshSurface
        Transform puntoEncuentro = PobladorPersonas.CrearZonaEncuentro(raiz.transform, matPiso);
        ControladorPrimeraPersona jugadorComp = Object.FindAnyObjectByType<ControladorPrimeraPersona>();
        List<PersonaEvacuando> personas = PobladorPersonas.PoblarPersonas(raiz.transform, puntoEncuentro, jugadorComp != null ? jugadorComp.transform : null);
        NavMeshSurface navSurface = PobladorPersonas.ConfigurarYHornearNavMesh(raiz.transform);

        // 9. Conectar sistema de emergencia, jugador y límites para los 5 niveles
        ConectarSistemaEmergencia(fuegosIniciales, todasLasLucesAlarma, todasLasLucesNormales, personas, todasLasSenales, propagador, rutaBloqueada);
        UbicarJugadorYLimites();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Selection.activeGameObject = raiz;

        Debug.Log($"[Evacuaciones] Edificio completo (PB + 4 pisos = 5 niveles, 82m x 21m) con {personas.Count} personas NavMesh, {fuegosIniciales.Count} fuegos iniciales, {fuegosPropagacion.Count} fuegos de propagación, {todasLasSenales.Count} señales Shader Graph, {todasLasLucesNormales.Count} luces normales (corte en alarma) y {todasLasLucesAlarma.Count} luces de emergencia (NavMesh={(navSurface != null && navSurface.navMeshData != null ? "OK" : "NULL")}).");
        if (mostrarDialogo)
        {
            EditorUtility.DisplayDialog(
                "Edificio Completo Listo (PB + 4 Pisos + Emergencia Completa)",
                $"Se construyó el edificio completo con {personas.Count} personas con NavMesh, extintores recogibles, propagación del fuego/humo, ruta bloqueada con NavMeshObstacle (carve), {todasLasSenales.Count} señales con Shader Graph y corte de luces normales.",
                "Entendido");
        }
    }

    public static void ConstruirYVerificarBatch()
    {
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/Escenario.unity", OpenSceneMode.Single);
        EjecutarConstruccion(false);
        EditorSceneManager.SaveScene(escena);

        // Verificar Shader Graph de señales de emergencia
        Material matSenal = AssetDatabase.LoadAssetAtPath<Material>(RutaMatSenal);
        string shaderName = matSenal != null && matSenal.shader != null ? matSenal.shader.name : "NULL";
        bool shaderOk = matSenal != null && matSenal.shader != null
            && !shaderName.Contains("Error") && matSenal.HasProperty("_Estado");
        Debug.Log($"[ShaderCheck] mat={(matSenal != null ? "OK" : "NULL")} shader='{shaderName}' hasEstado={shaderOk}");

        // Verificar componentes de las 4 nuevas implementaciones
        var extintores = Object.FindObjectsByType<ExtintorRecogible>();
        var ctrlExt = Object.FindAnyObjectByType<ControladorExtintor>();
        var prop = Object.FindAnyObjectByType<PropagadorIncendio>();
        var bloq = Object.FindAnyObjectByType<RutaBloqueada>();
        var obst = bloq != null ? bloq.GetComponent<NavMeshObstacle>() : null;
        var senales = Object.FindObjectsByType<SenalSalidaEmergencia>();
        var puertas = Object.FindObjectsByType<PuertaInteractiva>();
        var ctrlPuertas = Object.FindAnyObjectByType<ControladorPuertas>();
        var lucesAlarma = Object.FindAnyObjectByType<LucesAlarma>();
        int numLucesNormales = 0;
        if (lucesAlarma != null)
        {
            var so = new SerializedObject(lucesAlarma);
            var pNorm = so.FindProperty("lucesNormales");
            if (pNorm != null) numLucesNormales = pNorm.arraySize;
        }
        Debug.Log($"[FeatureCheck] extintores={extintores.Length} ctrlExtintor={(ctrlExt != null)} propagador={(prop != null)} rutaBloqueada={(bloq != null)} obstacleCarve={(obst != null && obst.carving)} senales={senales.Length} lucesNormales={numLucesNormales} puertas={puertas.Length} ctrlPuertas={(ctrlPuertas != null)}");

        GameObject pe = GameObject.Find("Edificio_4Pisos/PuntoEncuentro");
        var modelosMc = Object.FindObjectsByType<AnimacionMinecraft>();
        var saludJ = Object.FindAnyObjectByType<SaludJugador>();
        var humoJ = Object.FindAnyObjectByType<HumoAmbiente>();
        string multsTxt = "NULL";
        if (saludJ != null)
        {
            var soM = new SerializedObject(saludJ).FindProperty("multiplicadorPorPiso");
            multsTxt = "";
            for (int i = 0; i < soM.arraySize; i++) multsTxt += soM.GetArrayElementAtIndex(i).floatValue + ",";
        }
        string humoTxt = humoJ != null ? new SerializedObject(humoJ).FindProperty("segundosHastaMaximo").floatValue + "s" : "NULL";
        Debug.Log($"[MinecraftCheck] personasMinecraft={modelosMc.Length} multiplicadoresHumo={multsTxt} humoSegundos={humoTxt}");
        Vector3 destino = pe != null ? pe.transform.position : new Vector3(38f, 0f, -6.5f);
        NavMesh.SamplePosition(destino, out NavMeshHit hitDest, 3f, NavMesh.AllAreas);

        Vector3[] origenes = new Vector3[]
        {
            new Vector3(52.0f, 0.0f, 4.5f),    // Planta Baja (Pasillo Biblioteca)
            new Vector3(40.8f, 3.7f, 13.5f),   // Primer Piso
            new Vector3(40.9f, 7.4f, 13.0f),   // Segundo Piso
            new Vector3(40.9f, 11.1f, 13.2f),  // Tercer Piso
            new Vector3(17.2f, 14.8f, 10.5f),  // Cuarto Piso (Auditorio)
            new Vector3(44.7f, 14.8f, 13.2f),  // Cuarto Piso (Lab 43)
            new Vector3(22.0f, 0.0f, 4.0f)     // Desvío Oeste alrededor de ascensores
        };

        for (int i = 0; i < origenes.Length; i++)
        {
            bool sampled = NavMesh.SamplePosition(origenes[i], out NavMeshHit hitOrig, 2.5f, NavMesh.AllAreas);
            NavMeshPath path = new NavMeshPath();
            bool ok = sampled && NavMesh.CalculatePath(hitOrig.position, hitDest.position, NavMesh.AllAreas, path);
            Debug.Log($"[NavCheck {i}] sampled={sampled} calc={ok} status={path.status} corners={path.corners.Length} orig={origenes[i]} -> {hitOrig.position}");
        }
    }

    static void CargarMateriales()
    {
        matPared = AssetDatabase.LoadAssetAtPath<Material>(RutaMatPared)
                   ?? ObtenerOCrearMaterial("Mat_Pared_Fallback", new Color(0.90f, 0.89f, 0.87f));
        matPiso = AssetDatabase.LoadAssetAtPath<Material>(RutaMatPiso)
                  ?? ObtenerOCrearMaterial("Mat_Piso_Fallback", new Color(0.68f, 0.68f, 0.66f));

        matLosa = ObtenerOCrearMaterial("Mat_Techo", new Color(0.88f, 0.88f, 0.90f));
        matEscalera = ObtenerOCrearMaterial("Mat_Escalera_Granito", new Color(0.64f, 0.62f, 0.58f), 0.05f, 0.35f);
        matBarandal = ObtenerOCrearMaterial("Mat_Barandal_Plata", new Color(0.72f, 0.74f, 0.76f), 0.75f, 0.65f);
        matPasamanosEscalera = ObtenerOCrearMaterial("Mat_Pasamanos_Madera", new Color(0.56f, 0.28f, 0.20f), 0.05f, 0.45f);
        matAscensor = ObtenerOCrearMaterial("Mat_Ascensor_PuertaBlanca", new Color(0.85f, 0.86f, 0.88f), 0.45f, 0.6f);
        matMuroAscensor = ObtenerOCrearMaterial("Mat_Muro_Ascensor_Grafito", new Color(0.25f, 0.27f, 0.30f), 0.05f, 0.3f);
        matMarco = ObtenerOCrearMaterial("Mat_Marco", new Color(0.24f, 0.25f, 0.28f));
        matMadera = ObtenerOCrearMaterial("Mat_Mobiliario_Madera", new Color(0.55f, 0.37f, 0.21f));
        matBarroteTerraza = ObtenerOCrearMaterial("Mat_Barrote_Terraza", new Color(0.45f, 0.25f, 0.12f));
        matPuertaMadera = ObtenerOCrearMaterial("Mat_Puerta_Madera", new Color(0.78f, 0.58f, 0.24f));
        matPilar = ObtenerOCrearMaterial("Mat_Pilar", new Color(0.82f, 0.82f, 0.82f));

        matFachadaBlanca = ObtenerOCrearMaterial("Mat_Fachada_Blanca", new Color(0.93f, 0.93f, 0.91f), 0f, 0.2f);
        matMarcoRojo = ObtenerOCrearMaterial("Mat_Fachada_Rojo", new Color(0.84f, 0.20f, 0.14f), 0.05f, 0.35f);
        matPortalGris = ObtenerOCrearMaterial("Mat_Portal_GrisOscuro", new Color(0.25f, 0.27f, 0.30f), 0.1f, 0.35f);
        matTechoMetal = ObtenerOCrearMaterial("Mat_Techo_Metal", new Color(0.72f, 0.74f, 0.76f), 0.3f, 0.45f);
        matCelosia = ObtenerOCrearMaterial("Mat_Celosia_Blanca", new Color(0.86f, 0.87f, 0.89f), 0.1f, 0.4f);

        matVidrioVentana = ObtenerOCrearMaterialVidrio("Mat_Vidrio_Ventana", new Color(0.40f, 0.58f, 0.74f, 0.46f));
        matVidrioCorrediza = ObtenerOCrearMaterialVidrio("Mat_Vidrio_PuertaCorrediza", new Color(0.45f, 0.78f, 0.96f, 0.48f));
        matEscombros = ObtenerOCrearMaterial("Mat_Escombros", new Color(0.36f, 0.34f, 0.32f), 0.05f, 0.15f);
        matSenalEmergencia = ObtenerOCrearMaterialSenalEmergencia();
    }

    static Material ObtenerOCrearMaterialSenalEmergencia()
    {
        AsegurarCarpetaMateriales();
        Shader sh = AssetDatabase.LoadAssetAtPath<Shader>(RutaShaderSenal)
                    ?? Shader.Find("Shader Graphs/SG_SenalEmergencia")
                    ?? Shader.Find("Universal Render Pipeline/Unlit");

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(RutaMatSenal);
        if (mat == null)
        {
            mat = new Material(sh);
            AssetDatabase.CreateAsset(mat, RutaMatSenal);
        }
        else if (sh != null && mat.shader != sh)
        {
            mat.shader = sh;
            EditorUtility.SetDirty(mat);
        }

        if (mat.HasProperty("_ColorNormal")) mat.SetColor("_ColorNormal", new Color(0.05f, 0.85f, 0.25f, 1f));
        if (mat.HasProperty("_ColorEmergencia")) mat.SetColor("_ColorEmergencia", new Color(1.0f, 0.72f, 0.05f, 1f));
        if (mat.HasProperty("_ColorBloqueada")) mat.SetColor("_ColorBloqueada", new Color(1.0f, 0.08f, 0.05f, 1f));
        if (mat.HasProperty("_Estado")) mat.SetFloat("_Estado", 0f);
        if (mat.HasProperty("_VelocidadParpadeo")) mat.SetFloat("_VelocidadParpadeo", 4.5f);
        if (mat.HasProperty("_IntensidadEmision")) mat.SetFloat("_IntensidadEmision", 1.5f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // =========================================================================
    // NIVEL 0: PLANTA BAJA (Y = 0.00, 82m x 21m)
    // =========================================================================
    static SenalSalidaEmergencia ConstruirPlantaBajaNivel(
        Transform raiz,
        List<Fuego> fuegosIniciales,
        List<Fuego> fuegosPropagacion,
        List<Light> lucesAlarma,
        List<Light> lucesNormales,
        List<SenalSalidaEmergencia> senales)
    {
        GameObject nivel = CrearGrupo("Planta_Baja", raiz, Vector3.zero);
        GameObject estructura = CrearGrupo("Estructura", nivel.transform);
        GameObject exteriores = CrearGrupo("Muros_Exteriores", estructura.transform);
        GameObject interiores = CrearGrupo("Muros_Interiores", estructura.transform);
        GameObject pilares = CrearGrupo("Pilares", nivel.transform);
        GameObject escaleras = CrearGrupo("Escaleras_U_PB_P2", nivel.transform);
        GameObject ascensores = CrearGrupo("Ascensores_PB", nivel.transform);
        GameObject etiquetas = CrearGrupo("Etiquetas_Ambientes", nivel.transform);
        GameObject mobiliario = CrearGrupo("Mobiliario_Basico", nivel.transform);
        GameObject emergencia = CrearGrupo("Emergencia_PlantaBaja", nivel.transform);

        // Suelo completo 82 x 21 (sin paredes en zonas abiertas)
        CrearCaja("Piso_PlantaBaja", estructura.transform,
            new Vector3(AnchoTotal * 0.5f, -GrosorLosa * 0.5f, FondoTotal * 0.5f),
            new Vector3(AnchoTotal + 0.6f, GrosorLosa, FondoTotal + 0.6f), matPiso);

        // Muros Norte SOLO en cuartos definidos
        CrearMuroHorizontal("Muro_Ext_Norte_OesteCentro", exteriores.transform, 6.4f, 37.2f, FondoTotal, matPared);
        CrearMuroHorizontalConVentana("Muro_Ext_Norte_CISistemas", exteriores.transform, 37.2f, 46.0f, FondoTotal, 39.2f, 43.8f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontal("Muro_Ext_Norte_Biblioteca", exteriores.transform, 46.0f, 62.0f, FondoTotal, matPared);
        CrearMuroHorizontalConVentana("Muro_Ext_Norte_CIInfo", exteriores.transform, 62.0f, 66.8f, FondoTotal, 63.0f, 65.8f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Ext_Norte_AnexoCIInfo", exteriores.transform, 66.8f, 71.0f, FondoTotal, 67.6f, 70.0f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontal("Muro_Ext_Norte_Bano", exteriores.transform, 76.2f, AnchoTotal, FondoTotal, matPared);
        CrearMuroVertical("Muro_Ext_Este_Bano", exteriores.transform, AnchoTotal, 13.8f, FondoTotal, matPared);
        // Muro trasero de Planta Baja (línea negra del plano, cierra el fondo Este del pasillo)
        CrearMuroVertical("Muro_Ext_Este_Trasero_PB", exteriores.transform, AnchoTotal, 0f, 13.8f, matPared);

        // Cuarto Izquierdo (X: 6.4..19.0, Z: 13.0..21.0)
        CrearMuroVertical("Muro_CuartoIzq_Oeste", interiores.transform, 6.4f, 13.0f, FondoTotal, matPared);
        CrearMuroHorizontalConPuerta("Muro_CuartoIzq_Sur", interiores.transform, 6.4f, 19.0f, 13.0f, 8.8f, 10.4f, matPared, matMarco, matPuertaMadera, true);

        // Sala Maestro (X: 19.0..25.0, Z: 13.0..21.0)
        CrearMuroVertical("Muro_SalaMaestro_Oeste", interiores.transform, 19.0f, 13.0f, FondoTotal, matPared);
        CrearMuroHorizontal("Muro_SalaMaestro_Sur", interiores.transform, 19.0f, 25.0f, 13.0f, matPared);
        CrearMuroVerticalConPuerta("Muro_SalaMaestro_Este", interiores.transform, 25.0f, 13.0f, FondoTotal, 13.05f, 14.0f, matPared, matMarco);

        // Escaleras muro derecho (X: 31.4, Z: 14.0..21.0)
        CrearMuroVertical("Muro_Escaleras_Este", interiores.transform, EscXMax, EscZMin, FondoTotal, matPared);

        // Cuarto de Llaves (X: 31.4..37.2, Z: 16.4..21.0)
        CrearMuroVertical("Muro_CuartoLlaves_Este", interiores.transform, 37.2f, 16.4f, FondoTotal, matPared);
        CrearMuroHorizontalConPuerta("Muro_CuartoLlaves_Sur", interiores.transform, 31.4f, 37.2f, 16.4f, 33.6f, 35.0f, matPared, matMarco, matPuertaMadera, true);

        // CI Sistemas (X: 37.2..46.0, Z: 15.0..21.0) y Sala Auxiliar (Z: 7.4..15.0)
        CrearMuroVerticalConPuerta("Muro_CISistemas_Oeste", interiores.transform, 37.2f, 15.0f, 16.4f, 15.1f, 16.25f, matPared, matMarco);
        CrearMuroHorizontal("Muro_CISistemas_Sur", interiores.transform, 37.2f, 46.0f, 15.0f, matPared);
        CrearMuroVerticalConPuerta("Muro_SalaAux_Oeste", interiores.transform, 37.2f, 7.4f, 15.0f, 8.8f, 10.4f, matPared, matMarco);
        CrearMuroHorizontal("Muro_SalaAux_Sur", interiores.transform, 37.2f, 46.0f, 7.4f, matPared);

        // Biblioteca (X: 46.0..62.0, Z: 7.4..21.0)
        CrearMuroVertical("Muro_Biblioteca_Oeste", interiores.transform, 46.0f, 7.4f, FondoTotal, matPared);
        CrearMuroHorizontalConPuerta("Muro_Biblioteca_Sur", interiores.transform, 46.0f, 62.0f, 7.4f, 52.5f, 55.5f, matPared, matMarco, null, true);
        CrearMuroVertical("Muro_Biblioteca_Este", interiores.transform, 62.0f, 7.4f, FondoTotal, matPared);

        // CI Info + Anexo con Puerta Corrediza de Vidrio + CI Redes + Quiosco
        CrearMuroHorizontal("Muro_CIInfo_Sur", interiores.transform, 62.0f, 71.0f, 13.8f, matPared);
        CrearMuroVerticalConPuerta("Muro_CIInfo_Este", interiores.transform, 66.8f, 13.8f, FondoTotal, 18.2f, 19.6f, matPared, matMarco);
        CrearPuertaCorredizaVidrio("Muro_AnexoCIInfo_PuertaCorrediza", interiores.transform, 71.0f, 13.8f, FondoTotal, 15.4f, 18.8f, matPared, matMarco, matVidrioCorrediza);
        // Puerta CI Redes cerrada con reja de fierros (la construye ConstruirParqueoYPasilloPB)
        CrearMuroHorizontalConPuerta("Muro_CIRedes_Sur", interiores.transform, 62.0f, 66.8f, 7.4f, 63.6f, 65.2f, matPared, matMarco, null, true);
        CrearMuroVertical("Muro_CIRedes_Quiosco_Divisor", interiores.transform, 66.8f, 7.4f, 13.8f, matPared);
        CrearMuroHorizontalConPuerta("Muro_Quiosco_Sur", interiores.transform, 66.8f, 71.0f, 7.4f, 68.2f, 69.7f, matPared, matMarco, matPuertaMadera, true);
        CrearMuroVertical("Muro_Quiosco_Este", interiores.transform, 71.0f, 7.4f, 13.8f, matPared);

        // Baño Planta Baja (X: 76.2..82.0, Z: 13.8..21.0) — Puerta blanca con señal de BAÑO HOMBRES
        CrearMuroVertical("Muro_Bano_Oeste", interiores.transform, 76.2f, 13.8f, FondoTotal, matPared);
        CrearMuroHorizontalConPuerta("Muro_Bano_Sur", interiores.transform, 76.2f, AnchoTotal, 13.8f, 78.3f, 79.8f, matPared, matMarco, matPuertaMadera, true, false, null, 1);
        MobiliarioEdificio.EquiparBano(mobiliario.transform, "Bano_PB", 76.2f, AnchoTotal, 13.8f, FondoTotal, true, true);

        // Losa de Techo (suelo del 2do piso) con hueco exacto en escaleras
        CrearLosaConHuecoEscalera("Losa_Techo_Piso2", estructura.transform, AlturaLibre, 0f, AnchoTotal, matLosa);

        // Escalera ancha en U rediseñada (PB -> P2)
        ConstruirEscaleraEnU(escaleras.transform, "PB_P2", PasoPiso);

        // Ascensores alineados verticalmente en los 4 pisos (X: 25.4..33.6, Z: 3.8..7.4, puertas en Z=7.4 mirando a escaleras)
        ConstruirBloqueAscensores(ascensores.transform, "PB", true);

        // Pilares (2 cuadrados borde oeste + 8 circulares a lo largo de los 82m)
        CrearCaja("Pilar_Cuadrado_Oeste_1", pilares.transform, new Vector3(0.55f, AlturaLibre * 0.5f, 8.6f), new Vector3(0.95f, AlturaLibre, 0.95f), matPilar);
        CrearCaja("Pilar_Cuadrado_Oeste_2", pilares.transform, new Vector3(0.55f, AlturaLibre * 0.5f, 13.8f), new Vector3(0.95f, AlturaLibre, 0.95f), matPilar);

        Vector2[] posPilares =
        {
            new Vector2(21.8f, 10.6f), new Vector2(11.4f, 2.2f), new Vector2(22.2f, 2.2f)
        };
        for (int i = 0; i < posPilares.Length; i++)
            CrearPilarCircular($"Pilar_Circular_{i + 1}", pilares.transform, posPilares[i].x, posPilares[i].y, 0.95f, AlturaLibre, matPilar);

        // Sillas/Bancas de madera y mobiliario
        CrearBancaMadera("Sillas_Madera_1", mobiliario.transform, new Vector3(3.8f, 0f, 6.0f), new Vector3(1.5f, 0.55f, 6.8f), matMadera);
        CrearBancaMadera("Sillas_Madera_2", mobiliario.transform, new Vector3(8.2f, 0f, 6.0f), new Vector3(1.5f, 0.55f, 6.8f), matMadera);
        CrearBancaMadera("Sillas_Madera_3", mobiliario.transform, new Vector3(14.8f, 0f, 6.0f), new Vector3(1.5f, 0.55f, 6.8f), matMadera);
        CrearBancaMadera("Sillas_Madera_Sup", mobiliario.transform, new Vector3(5.2f, 0f, 17.0f), new Vector3(1.1f, 0.55f, 6.8f), matMadera);

        CrearCaja("Estante_Biblio_1", mobiliario.transform, new Vector3(49.0f, 1.1f, 18.0f), new Vector3(4.0f, 2.2f, 0.5f), matMadera);
        CrearCaja("Estante_Biblio_2", mobiliario.transform, new Vector3(49.0f, 1.1f, 14.5f), new Vector3(4.0f, 2.2f, 0.5f), matMadera);
        CrearCaja("Estante_Biblio_3", mobiliario.transform, new Vector3(58.5f, 1.1f, 18.0f), new Vector3(4.0f, 2.2f, 0.5f), matMadera);
        CrearCaja("Estante_Biblio_4", mobiliario.transform, new Vector3(58.5f, 1.1f, 14.5f), new Vector3(4.0f, 2.2f, 0.5f), matMadera);
        CrearCaja("Mesa_Biblio", mobiliario.transform, new Vector3(54.0f, 0.4f, 16.2f), new Vector3(3.6f, 0.8f, 1.4f), matMadera);
        CrearCaja("Mostrador_Quiosco", mobiliario.transform, new Vector3(68.9f, 0.5f, 9.8f), new Vector3(2.4f, 1.0f, 0.6f), matMadera);

        // Etiquetas
        CrearEtiqueta("Label_SalaMaestro", etiquetas.transform, "SALA MAESTRO", new Vector3(22.0f, 2.8f, 17.0f), 0f);
        CrearEtiqueta("Label_Escaleras_PB", etiquetas.transform, "ESCALERAS ↑", new Vector3(29.8f, 2.8f, 13.7f), 0f);
        CrearEtiqueta("Label_CuartoLlaves", etiquetas.transform, "CUARTO DE LLAVES", new Vector3(34.3f, 2.8f, 18.7f), 0f);
        CrearEtiqueta("Label_CISistemas", etiquetas.transform, "CI SISTEMAS", new Vector3(41.6f, 2.8f, 18.0f), 0f);
        CrearEtiqueta("Label_Biblioteca", etiquetas.transform, "BIBLIOTECA", new Vector3(54.0f, 2.9f, 14.2f), 0f);
        CrearEtiqueta("Label_CIInfo", etiquetas.transform, "CI INFO", new Vector3(64.4f, 2.8f, 17.4f), 0f);
        CrearEtiqueta("Label_CIRedes", etiquetas.transform, "CI REDES", new Vector3(64.4f, 2.8f, 10.6f), 0f);
        CrearEtiqueta("Label_Quiosco", etiquetas.transform, "QUIOSCO", new Vector3(68.9f, 2.8f, 10.6f), 0f);
        CrearEtiqueta("Label_Bano_PB", etiquetas.transform, "BAÑO", new Vector3(79.1f, 2.8f, 17.4f), 0f);

        // Emergencia Planta Baja: fuegos pequeños (apagables con extintor), grandes (obligan a evacuar) y de propagación
        AgregarFuegosConfigurados(emergencia.transform, "PB_Peq", new[]
        {
            new Vector3(25.2f, 0f, 10.6f), // Frente al jugador para probar el extintor
            new Vector3(35.0f, 0f, 11.8f),
            new Vector3(10.5f, 0f, 8.6f)
        }, fuegosIniciales, false, 0.72f, 1.35f);

        AgregarFuegosConfigurados(emergencia.transform, "PB_Grande", new[]
        {
            new Vector3(56.0f, 0f, 16.4f),
            new Vector3(41.6f, 0f, 16.8f)
        }, fuegosIniciales, true, 1.45f, 2.25f);

        AgregarFuegosConfigurados(emergencia.transform, "PB_Prop", new[]
        {
            new Vector3(64.4f, 0f, 9.8f),
            new Vector3(73.5f, 0f, 12.2f)
        }, fuegosPropagacion, false, 0.8f, 1.55f);

        InstanciarPrefab(RutaPrefabAlarma, "Marcador_Alarma_PB_1", emergencia.transform, new Vector3(31.55f, 1.45f, 16.25f), Quaternion.identity);
        InstanciarPrefab(RutaPrefabAlarma, "Marcador_Alarma_PB_2", emergencia.transform, new Vector3(51.2f, 1.45f, 7.25f), Quaternion.identity);

        CrearSenalSalida("Marcador_Salida_PB_Sur", emergencia.transform, new Vector3(22.0f, AlturaLibre - 0.28f, 0.25f), Quaternion.identity, senales);
        SenalSalidaEmergencia senalPasilloEste = CrearSenalSalida("Marcador_Salida_PB_PasilloEste", emergencia.transform, new Vector3(35.4f, AlturaLibre - 0.28f, 9.8f), Quaternion.identity, senales);
        CrearSenalSalida("Marcador_Salida_PB_Escaleras", emergencia.transform, new Vector3(28.2f, AlturaLibre - 0.28f, 13.9f), Quaternion.identity, senales);

        AgregarLucesNivel(nivel.transform, emergencia.transform, "PB", lucesAlarma, lucesNormales);
        return senalPasilloEste;
    }

    // =========================================================================
    // NIVEL 1: SEGUNDO PISO (Y = 3.70) - TERRAZA CUBIERTA + AULAS + ASCENSORES
    // =========================================================================
    static void ConstruirSegundoPisoNivel(
        Transform raiz,
        List<Fuego> fuegosIniciales,
        List<Fuego> fuegosPropagacion,
        List<Light> lucesAlarma,
        List<Light> lucesNormales,
        List<SenalSalidaEmergencia> senales)
    {
        GameObject nivel = CrearGrupo("Primer_Piso", raiz, new Vector3(0f, PasoPiso, 0f));
        GameObject estructura = CrearGrupo("Estructura", nivel.transform);
        GameObject terraza = CrearGrupo("Terraza_Azotea_Cubierta", nivel.transform);
        GameObject escaleras = CrearGrupo("Escaleras_U_P1_P2", nivel.transform);
        GameObject ascensores = CrearGrupo("Ascensores_P1", nivel.transform);
        GameObject etiquetas = CrearGrupo("Etiquetas_Ambientes", nivel.transform);
        GameObject mobiliario = CrearGrupo("Mobiliario_Basico", nivel.transform);
        GameObject emergencia = CrearGrupo("Emergencia_PrimerPiso", nivel.transform);

        CrearCaja("Piso_Terraza", terraza.transform,
            new Vector3(XInicioCuerpo * 0.5f, 0.01f, FondoTotal * 0.5f),
            new Vector3(XInicioCuerpo - 0.1f, 0.02f, FondoTotal - 0.1f), matEscalera);

        CrearBarandalTerraza("Barandal_Terraza_Oeste", terraza.transform, new Vector3(0.20f, 0f, 0.20f), new Vector3(0.20f, 0f, FondoTotal - 0.20f));
        CrearBarandalTerraza("Barandal_Terraza_Norte", terraza.transform, new Vector3(0.20f, 0f, FondoTotal - 0.20f), new Vector3(XInicioCuerpo - 0.15f, 0f, FondoTotal - 0.20f));
        CrearBarandalTerraza("Barandal_Terraza_Sur", terraza.transform, new Vector3(0.20f, 0f, 0.20f), new Vector3(XInicioCuerpo - 0.15f, 0f, 0.20f));

        // Terraza / Azotea rediseñada (Fotos 4 y 5: columnas blancas, murales circuitos, bancas listones, barra y basureros)
        MobiliarioEdificio.ConstruirTerrazaCompleta(terraza.transform);

        // Interior estándar ampliado (X: 19..82) + Ascensores frente a escaleras
        ConstruirInteriorEstandar(estructura.transform, mobiliario.transform, etiquetas.transform, 100, true, true, false, false);
        ConstruirBloqueAscensores(ascensores.transform, "P1", false);

        CrearLosaConHuecoEscalera("Losa_Techo_Piso2_SueloP2", estructura.transform, AlturaLibre, 0f, AnchoTotal, matLosa);
        ConstruirEscaleraEnU(escaleras.transform, "P1_P2", PasoPiso);
        // Reja enrollable de cierre SOLO en el Primer Piso en la bajada a Planta Baja (Foto 1)
        MobiliarioEdificio.ConstruirRejaEscaleraPiso1(escaleras.transform);

        CrearEtiqueta("Label_Terraza", etiquetas.transform, "TERRAZA / AZOTEA", new Vector3(9.5f, 2.8f, 10.5f), 0f);

        AgregarFuegosConfigurados(emergencia.transform, "P1_Peq", new[]
        {
            new Vector3(38.0f, 0f, 9.4f)
        }, fuegosIniciales, false, 0.72f, 1.35f);
        AgregarFuegosConfigurados(emergencia.transform, "P1_Grande", new[]
        {
            new Vector3(48.5f, 0f, 15.0f)
        }, fuegosIniciales, true, 1.45f, 2.2f);
        AgregarFuegosConfigurados(emergencia.transform, "P1_Prop", new[]
        {
            new Vector3(62.0f, 0f, 4.5f),
            new Vector3(71.0f, 0f, 12.6f)
        }, fuegosPropagacion, false, 0.8f, 1.55f);

        InstanciarPrefab(RutaPrefabAlarma, "Marcador_Alarma_P1", emergencia.transform, new Vector3(31.55f, 1.45f, 11.25f), Quaternion.identity);
        CrearSenalSalida("Marcador_Salida_P1_Esc", emergencia.transform, new Vector3(28.2f, 2.75f, 11.4f), Quaternion.identity, senales);
        CrearSenalSalida("Marcador_Salida_P1_Terraza", emergencia.transform, new Vector3(23.5f, 3.15f, 10.6f), Quaternion.Euler(0f, 90f, 0f), senales);

        AgregarLucesNivel(nivel.transform, emergencia.transform, "P1", lucesAlarma, lucesNormales);
    }

    // =========================================================================
    // NIVELES 2, 3 Y 4: SEGUNDO, TERCER Y CUARTO PISO
    // =========================================================================
    static void ConstruirPisoSuperior(
        Transform raiz,
        string nombreNivel,
        int indicePiso,
        int baseAula,
        bool tieneEscaleraArriba,
        bool esCuartoPisoLabsYAuditorio,
        List<Fuego> fuegosIniciales,
        List<Fuego> fuegosPropagacion,
        List<Light> lucesAlarma,
        List<Light> lucesNormales,
        List<SenalSalidaEmergencia> senales)
    {
        GameObject nivel = CrearGrupo(nombreNivel, raiz, new Vector3(0f, indicePiso * PasoPiso, 0f));
        GameObject estructura = CrearGrupo("Estructura", nivel.transform);
        GameObject escaleras = CrearGrupo($"Escaleras_U_P{indicePiso}", nivel.transform);
        GameObject ascensores = CrearGrupo($"Ascensores_P{indicePiso}", nivel.transform);
        GameObject etiquetas = CrearGrupo("Etiquetas_Ambientes", nivel.transform);
        GameObject mobiliario = CrearGrupo("Mobiliario_Basico", nivel.transform);
        GameObject emergencia = CrearGrupo($"Emergencia_{nombreNivel}", nivel.transform);

        // Cuerpo principal ampliado (X: 19..82) + Ascensores frente a escaleras
        // Zona de descanso junto al baño SOLO en Pisos 1 y 2; en Pisos 3 y 4 se rellena con Aula / Laboratorio
        bool conZonaDescanso = indicePiso <= 2;
        ConstruirInteriorEstandar(estructura.transform, mobiliario.transform, etiquetas.transform, baseAula, false, conZonaDescanso, esCuartoPisoLabsYAuditorio, esCuartoPisoLabsYAuditorio);
        ConstruirBloqueAscensores(ascensores.transform, $"P{indicePiso}", false);

        // Muros exteriores del ala Oeste sobre la terraza (X: 0..19)
        GameObject alaOeste = CrearGrupo("Ala_Oeste_SobreTerraza", estructura.transform);
        CrearMuroVerticalConVentana("Muro_Oeste_Sur_Vent", alaOeste.transform, 0f, 0f, 7.4f, 1.2f, 6.2f, matPared, matMarco, matVidrioVentana);
        CrearMuroVerticalConVentana("Muro_Oeste_Centro", alaOeste.transform, 0f, 7.4f, 11.4f, 8.2f, 10.6f, matPared, matMarco, matVidrioVentana);
        CrearMuroVerticalConVentana("Muro_Oeste_Norte_Vent", alaOeste.transform, 0f, 11.4f, FondoTotal, 12.6f, 19.6f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Oeste_Norte_Ext", alaOeste.transform, 0f, XInicioCuerpo, FondoTotal, 3.0f, 15.5f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Oeste_Sur_Ext", alaOeste.transform, 0f, XInicioCuerpo, 0f, 3.0f, 15.5f, matPared, matMarco, matVidrioVentana);

        if (esCuartoPisoLabsYAuditorio)
        {
            MobiliarioEdificio.ConstruirAuditorio(estructura.transform, mobiliario.transform, etiquetas.transform, matPared, matMarco, matVidrioVentana);
        }
        else if (indicePiso == 2)
        {
            // Segundo Piso (encima de la terraza del 1er piso): SIN pasillo — gran Oficina del Decano (Ing. Peinado)
            MobiliarioEdificio.EquiparOficinaDecano(estructura.transform, mobiliario.transform, etiquetas.transform, matPared, matMarco);
        }
        else
        {
            // Tercer Piso (ala Oeste): Oficinas Administrativas
            CrearMuroHorizontalConPuerta("Muro_OficinaAdminNorte_Sur", alaOeste.transform, 0f, XInicioCuerpo, 11.4f, 15.0f, 16.5f, matPared, matMarco, matPuertaMadera, true, true, $"ADM-{indicePiso}A");
            CrearMuroHorizontalConPuerta("Muro_OficinaAdminSur_Norte", alaOeste.transform, 0f, XInicioCuerpo, 7.4f, 15.0f, 16.5f, matPared, matMarco, matPuertaMadera, false, true, $"ADM-{indicePiso}B");

            MobiliarioEdificio.EquiparOficinaAdministrativa(mobiliario.transform, $"OficinaAdmin_{indicePiso}N", 0.2f, 18.8f, 11.5f, 20.8f, true);
            MobiliarioEdificio.EquiparOficinaAdministrativa(mobiliario.transform, $"OficinaAdmin_{indicePiso}S", 0.2f, 18.8f, 0.2f, 7.3f, false);

            CrearEtiqueta($"Label_Admin_{indicePiso}N", etiquetas.transform, "OFICINA ADMINISTRATIVA", new Vector3(9.5f, 2.8f, 16.2f), 0f);
            CrearEtiqueta($"Label_Admin_{indicePiso}S", etiquetas.transform, "OFICINA ADMINISTRATIVA", new Vector3(9.5f, 2.8f, 3.7f), 180f);
        }

        if (tieneEscaleraArriba)
        {
            if (indicePiso == 2)
            {
                // Piso 2 -> Piso 3: hueco real de derrumbe en medio del pasillo (X: 52.0..57.5, Z: 7.4..11.4)
                CrearLosaPiso2ConHuecoDerrumbe($"Losa_Techo_Piso{indicePiso}", estructura.transform, AlturaLibre, 0f, AnchoTotal, matLosa);
                ConstruirDerrumbePiso2(estructura.transform);
            }
            else
            {
                CrearLosaConHuecoEscalera($"Losa_Techo_Piso{indicePiso}", estructura.transform, AlturaLibre, 0f, AnchoTotal, matLosa);
            }
            ConstruirEscaleraEnU(escaleras.transform, $"P{indicePiso}_P{indicePiso + 1}", PasoPiso);
        }
        else
        {
            // Último piso (4to): techo cerrado + escalera de granito subiendo hacia el techo con puerta CERRADA (Foto 2)
            CrearCaja("Losa_Techo_Final", estructura.transform,
                new Vector3(AnchoTotal * 0.5f, AlturaLibre + GrosorLosa * 0.5f, FondoTotal * 0.5f),
                new Vector3(AnchoTotal, GrosorLosa, FondoTotal), matLosa);

            MobiliarioEdificio.ConstruirEscaleraTechoPiso4(escaleras.transform);
        }

        if (indicePiso == 3)
        {
            // Bordes fracturados alrededor del hueco de derrumbe en el pasillo del Piso 3
            ConstruirBordesHuecoPiso3(estructura.transform);
        }

        string tag = $"P{indicePiso}";
        AgregarFuegosConfigurados(emergencia.transform, $"{tag}_Peq", new[]
        {
            new Vector3(48.5f, 0f, 9.4f)
        }, fuegosIniciales, false, 0.72f, 1.35f);
        AgregarFuegosConfigurados(emergencia.transform, $"{tag}_Grande", new[]
        {
            new Vector3(62.0f, 0f, 4.2f)
        }, fuegosIniciales, true, 1.45f, 2.2f);
        AgregarFuegosConfigurados(emergencia.transform, $"{tag}_Prop", new[]
        {
            new Vector3(12.0f, 0f, 15.5f)
        }, fuegosPropagacion, indicePiso >= 3, indicePiso >= 3 ? 1.35f : 0.8f, indicePiso >= 3 ? 2.1f : 1.55f);

        InstanciarPrefab(RutaPrefabAlarma, $"Marcador_Alarma_{tag}", emergencia.transform, new Vector3(31.55f, 1.45f, 11.25f), Quaternion.identity);
        CrearSenalSalida($"Marcador_Salida_{tag}_Esc", emergencia.transform, new Vector3(28.2f, 2.75f, 11.4f), Quaternion.identity, senales);

        AgregarLucesNivel(nivel.transform, emergencia.transform, tag, lucesAlarma, lucesNormales);
    }

    // =========================================================================
    // INTERIOR ESTÁNDAR AMPLIADO (X: 19..82)
    // Aulas 1..6 / Labs 41..46 = 11.4 m (6+ filas); Aula 7 / Lab 47 = 8.4 m (se queda igual)
    // =========================================================================
    static void ConstruirInteriorEstandar(Transform estructura, Transform mobiliario, Transform etiquetas, int baseAula, bool tienePuertaTerraza, bool conSillasZonaAbierta, bool esLaboratorio, bool omitirMuroOestePorAuditorio)
    {
        GameObject ext = CrearGrupo("Muros_Exteriores", estructura);
        GameObject intl = CrearGrupo("Muros_Interiores", estructura);

        if (!omitirMuroOestePorAuditorio)
        {
            CrearMuroVertical("Muro_Oeste_Escaleras", ext.transform, XInicioCuerpo, 11.4f, FondoTotal, matPared);
            if (tienePuertaTerraza)
                MobiliarioEdificio.ConstruirEntradaTerrazaVidrio(estructura, mobiliario);
            CrearMuroVertical("Muro_Oeste_Direccion", ext.transform, XInicioCuerpo, 0f, 7.4f, matPared);
        }

        // Muro Este (X = 82.0)
        CrearMuroVertical("Muro_Este", ext.transform, AnchoTotal, 0f, FondoTotal, matPared);

        // --- MURO NORTE (Z = 21.0) ---
        CrearMuroHorizontal("Muro_Norte_Escaleras", ext.transform, XInicioCuerpo, 31.4f, FondoTotal, matPared);
        CrearMuroHorizontalConVentana("Muro_Norte_Aula1", ext.transform, 31.4f, 42.8f, FondoTotal, 33.4f, 40.8f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Norte_Aula3", ext.transform, 42.8f, 54.2f, FondoTotal, 44.8f, 52.2f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Norte_Aula5", ext.transform, 54.2f, 65.6f, FondoTotal, 56.2f, 63.6f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConDosVentanas("Muro_Norte_ZonaAbierta", ext.transform, 65.6f, 76.2f, FondoTotal, 67.2f, 70.2f, 71.8f, 74.8f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Norte_BanoM", ext.transform, 76.2f, AnchoTotal, FondoTotal, 78.2f, 80.0f, matPared, matMarco, matVidrioVentana);

        // --- MURO SUR (Z = 0.0) ---
        CrearMuroHorizontalConVentana("Muro_Sur_Dir1", ext.transform, XInicioCuerpo, 25.4f, 0f, 20.6f, 24.0f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Sur_DetrasAscensores", ext.transform, 25.4f, 33.6f, 0f, 26.6f, 32.4f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Sur_Aula2", ext.transform, 33.6f, 45.0f, 0f, 35.6f, 43.0f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Sur_Aula4", ext.transform, 45.0f, 56.4f, 0f, 47.0f, 54.4f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Sur_Aula6", ext.transform, 56.4f, 67.8f, 0f, 58.4f, 65.8f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Sur_Aula7", ext.transform, 67.8f, 76.2f, 0f, 69.8f, 74.2f, matPared, matMarco, matVidrioVentana);
        CrearMuroHorizontalConVentana("Muro_Sur_BanoF", ext.transform, 76.2f, AnchoTotal, 0f, 78.4f, 79.8f, matPared, matMarco, matVidrioVentana);

        // --- CAJA DE ESCALERAS ABIERTA AL PASILLO (X: 25.0..31.4) ---
        CrearMuroHorizontal("Muro_Escaleras_Sur_Oeste", intl.transform, XInicioCuerpo, EscXMin, 11.4f, matPared);
        CrearMuroVertical("Muro_Escaleras_Oeste_Caja", intl.transform, EscXMin, 11.4f, FondoTotal, matPared);
        CrearMuroVertical("Muro_Escaleras_Este_Caja", intl.transform, EscXMax, 11.4f, FondoTotal, matPared);

        // --- FILA NORTE: AULA 1 (31.4..42.8), AULA 3 (42.8..54.2), AULA 5 (54.2..65.6), BAÑO M (76.2..82.0) ---
        CrearMuroHorizontalConPuerta("Muro_Aula1_Sur", intl.transform, 31.4f, 42.8f, 11.4f, 40.2f, 41.6f, matPared, matMarco, matPuertaMadera, true, true, $"236-{baseAula + 1}");
        CrearMuroVertical("Div_A1_A3", intl.transform, 42.8f, 11.4f, FondoTotal, matPared);

        CrearMuroHorizontalConPuerta("Muro_Aula3_Sur", intl.transform, 42.8f, 54.2f, 11.4f, 44.0f, 45.4f, matPared, matMarco, matPuertaMadera, true, true, $"236-{baseAula + 3}");
        CrearMuroVertical("Div_A3_A5", intl.transform, 54.2f, 11.4f, FondoTotal, matPared);

        CrearMuroHorizontalConPuerta("Muro_Aula5_Sur", intl.transform, 54.2f, 65.6f, 11.4f, 63.0f, 64.4f, matPared, matMarco, matPuertaMadera, true, true, $"236-{baseAula + 5}");
        CrearMuroVertical("Div_A5_Abierta", intl.transform, 65.6f, 11.4f, FondoTotal, matPared);

        CrearMuroVertical("Muro_BanoM_Oeste", intl.transform, 76.2f, 11.4f, FondoTotal, matPared);
        CrearMuroHorizontalConPuerta("Muro_BanoM_Sur", intl.transform, 76.2f, AnchoTotal, 11.4f, 78.2f, 79.6f, matPared, matMarco, matPuertaMadera, true, true, "BAÑO H", 1);

        // --- FILA SUR: DIRECCION (19.0..25.4), ASCENSORES (25.4..33.6), AULA 2 (33.6..45.0), AULA 4 (45.0..56.4), AULA 6 (56.4..67.8), AULA 7 (67.8..76.2), BAÑO F (76.2..82.0) ---
        CrearMuroHorizontalConPuerta("Muro_Dir1_Norte", intl.transform, XInicioCuerpo, 25.4f, 7.4f, 23.0f, 24.4f, matPared, matMarco, matPuertaMadera, false, true, "DIR");
        CrearMuroVertical("Div_D1_Asc", intl.transform, 25.4f, 0f, 7.4f, matPared);
        CrearMuroVertical("Div_Asc_A2", intl.transform, 33.6f, 0f, 7.4f, matPared);

        CrearMuroHorizontalConPuerta("Muro_Aula2_Norte", intl.transform, 33.6f, 45.0f, 7.4f, 42.4f, 43.8f, matPared, matMarco, matPuertaMadera, false, true, $"236-{baseAula + 2}");
        CrearMuroVertical("Div_A2_A4", intl.transform, 45.0f, 0f, 7.4f, matPared);

        CrearMuroHorizontalConPuerta("Muro_Aula4_Norte", intl.transform, 45.0f, 56.4f, 7.4f, 46.2f, 47.6f, matPared, matMarco, matPuertaMadera, false, true, $"236-{baseAula + 4}");
        CrearMuroVertical("Div_A4_A6", intl.transform, 56.4f, 0f, 7.4f, matPared);

        CrearMuroHorizontalConPuerta("Muro_Aula6_Norte", intl.transform, 56.4f, 67.8f, 7.4f, 65.2f, 66.6f, matPared, matMarco, matPuertaMadera, false, true, $"236-{baseAula + 6}");
        CrearMuroVertical("Div_A6_A7", intl.transform, 67.8f, 0f, 7.4f, matPared);

        CrearMuroHorizontalConPuerta("Muro_Aula7_Norte", intl.transform, 67.8f, 76.2f, 7.4f, 69.2f, 70.6f, matPared, matMarco, matPuertaMadera, false, true, $"236-{baseAula + 7}");
        CrearMuroVertical("Div_A7_BF", intl.transform, 76.2f, 0f, 7.4f, matPared);

        CrearMuroHorizontalConPuerta("Muro_BanoF_Norte", intl.transform, 76.2f, AnchoTotal, 7.4f, 78.2f, 79.6f, matPared, matMarco, matPuertaMadera, false, true, "BAÑO M", 2);

        if (conSillasZonaAbierta)
        {
            // Pisos 1 y 2: zona abierta de descanso junto al baño (Fotos 6 y 7)
            MobiliarioEdificio.ConstruirZonaDescansoPiso(estructura, mobiliario, 65.6f, 76.2f, 11.4f, FondoTotal);
        }
        else
        {
            // Pisos 3 y 4: rellenar ese espacio con un Aula (Piso 3) o un Laboratorio (Piso 4)
            CrearMuroHorizontalConPuerta("Muro_ZonaExtra_Sur", intl.transform, 65.6f, 76.2f, 11.4f, 67.2f, 68.6f, matPared, matMarco, matPuertaMadera, true, true, esLaboratorio ? $"LAB-{baseAula + 8}" : $"236-{baseAula + 10}");
            if (esLaboratorio)
            {
                MobiliarioEdificio.EquiparLaboratorio(mobiliario, $"Lab_{baseAula + 8}", 65.7f, 76.1f, 11.5f, 20.8f, true, false);
                CrearEtiqueta("Label_Extra", etiquetas, $"LAB {baseAula + 8}", new Vector3(70.9f, 2.8f, 16.2f), 0f);
            }
            else
            {
                MobiliarioEdificio.EquiparAula(mobiliario, $"Aula_{baseAula + 10}", 65.7f, 76.1f, 11.5f, 20.8f, true, false);
                CrearEtiqueta("Label_Extra", etiquetas, $"AULA {baseAula + 10}", new Vector3(70.9f, 2.8f, 16.2f), 0f);
            }
        }

        // Baños completos en todos los pisos: Hombres (con urinarios) y Mujeres (sin urinarios, mesón hasta el final)
        MobiliarioEdificio.EquiparBano(mobiliario, $"BanoM_{baseAula}", 76.2f, AnchoTotal, 11.4f, FondoTotal, true, true);
        MobiliarioEdificio.EquiparBano(mobiliario, $"BanoF_{baseAula}", 76.2f, AnchoTotal, 0.0f, 7.4f, false, false);

        // Diseño real de pasillos (Foto 3: ventanas altas, LEDs, zócalos) + entrada vidriada de laboratorios 4to piso (Foto 6)
        MobiliarioEdificio.ConstruirDetallesPasilloPiso(estructura, mobiliario, esLaboratorio);
        // Pasillos laterales vidriados y oficina detrás del ascensor (Foto 7)
        MobiliarioEdificio.ConstruirOficinaDetrasAscensor(estructura, mobiliario, AscXMin, AscXMax);

        CrearCaja("Escritorio_Dir1", mobiliario, new Vector3(22.0f, 0.4f, 3.2f), new Vector3(2.2f, 0.8f, 1.0f), matMadera);

        string pref = esLaboratorio ? "LAB" : "AULA";
        if (esLaboratorio)
        {
            MobiliarioEdificio.EquiparLaboratorio(mobiliario, $"LabMac_{baseAula + 1}", 31.5f, 42.7f, 11.5f, 20.8f, true, true, true);
            MobiliarioEdificio.EquiparLaboratorio(mobiliario, $"LabMac_{baseAula + 2}", 33.7f, 44.9f, 0.2f, 7.3f, false, true, true);
            MobiliarioEdificio.EquiparLaboratorio(mobiliario, $"Lab_{baseAula + 3}", 42.9f, 54.1f, 11.5f, 20.8f, true, false);
            MobiliarioEdificio.EquiparLaboratorio(mobiliario, $"Lab_{baseAula + 4}", 45.1f, 56.3f, 0.2f, 7.3f, false, false);
            MobiliarioEdificio.EquiparLaboratorio(mobiliario, $"Lab_{baseAula + 5}", 54.3f, 65.5f, 11.5f, 20.8f, true, true);
            MobiliarioEdificio.EquiparLaboratorio(mobiliario, $"Lab_{baseAula + 6}", 56.5f, 67.7f, 0.2f, 7.3f, false, true);
            MobiliarioEdificio.EquiparLaboratorio(mobiliario, $"Lab_{baseAula + 7}", 67.9f, 76.1f, 0.2f, 7.3f, false, false);
        }
        else
        {
            MobiliarioEdificio.EquiparAula(mobiliario, $"Aula_{baseAula + 1}", 31.5f, 42.7f, 11.5f, 20.8f, true, true);
            MobiliarioEdificio.EquiparAula(mobiliario, $"Aula_{baseAula + 2}", 33.7f, 44.9f, 0.2f, 7.3f, false, true);
            MobiliarioEdificio.EquiparAula(mobiliario, $"Aula_{baseAula + 3}", 42.9f, 54.1f, 11.5f, 20.8f, true, false);
            MobiliarioEdificio.EquiparAula(mobiliario, $"Aula_{baseAula + 4}", 45.1f, 56.3f, 0.2f, 7.3f, false, false);
            MobiliarioEdificio.EquiparAula(mobiliario, $"Aula_{baseAula + 5}", 54.3f, 65.5f, 11.5f, 20.8f, true, true);
            MobiliarioEdificio.EquiparAula(mobiliario, $"Aula_{baseAula + 6}", 56.5f, 67.7f, 0.2f, 7.3f, false, true);
            MobiliarioEdificio.EquiparAula(mobiliario, $"Aula_{baseAula + 7}", 67.9f, 76.1f, 0.2f, 7.3f, false, false);
        }

        CrearEtiqueta("Label_Pasillo", etiquetas, "PASILLO", new Vector3(52.0f, 2.8f, 9.4f), 0f);
        CrearEtiqueta("Label_Dir1", etiquetas, "DIRECCION", new Vector3(22.2f, 2.8f, 4.0f), 180f);
        CrearEtiqueta("Label_A1", etiquetas, esLaboratorio ? $"LAB MAC {baseAula + 1}" : $"{pref} {baseAula + 1}", new Vector3(37.1f, 2.8f, 16.2f), 0f);
        CrearEtiqueta("Label_A2", etiquetas, esLaboratorio ? $"LAB MAC {baseAula + 2}" : $"{pref} {baseAula + 2}", new Vector3(39.3f, 2.8f, 3.7f), 180f);
        CrearEtiqueta("Label_A3", etiquetas, $"{pref} {baseAula + 3}", new Vector3(48.5f, 2.8f, 16.2f), 0f);
        CrearEtiqueta("Label_A4", etiquetas, $"{pref} {baseAula + 4}", new Vector3(50.7f, 2.8f, 3.7f), 180f);
        CrearEtiqueta("Label_A5", etiquetas, $"{pref} {baseAula + 5}", new Vector3(59.9f, 2.8f, 16.2f), 0f);
        CrearEtiqueta("Label_A6", etiquetas, $"{pref} {baseAula + 6}", new Vector3(62.1f, 2.8f, 3.7f), 180f);
        CrearEtiqueta("Label_A7", etiquetas, $"{pref} {baseAula + 7}", new Vector3(72.0f, 2.8f, 3.7f), 180f);
        CrearEtiqueta("Label_BM", etiquetas, "BAÑO M", new Vector3(79.1f, 2.8f, 16.2f), 0f);
        CrearEtiqueta("Label_BF", etiquetas, "BAÑO F", new Vector3(79.1f, 2.8f, 3.7f), 180f);
    }

    // =========================================================================
    // ESCALERAS ANCHAS EN U REDISEÑADAS (FOTO DE REFERENCIA)
    // Granito ancho (3.0m por tramo), zanca blanca lateral, postes plateados,
    // pasamanos grueso de madera rojiza y columna estructural blanca.
    // =========================================================================
    static void ConstruirEscaleraEnU(Transform padre, string sufijo, float alturaTotal)
    {
        float mediaAltura = alturaTotal * 0.5f; // 1.85 m
        int escalonesPorTramo = 10;
        float contrahuella = mediaAltura / escalonesPorTramo; // 0.185 m

        float zInicio = EscZMin;          // 14.0
        float zDescansoInicio = 18.2f;    // recorrido = 4.2 m (huella = 0.42 m)
        float zDescansoFin = EscZMax - 0.15f;
        float huella = (zDescansoInicio - zInicio) / escalonesPorTramo;

        float anchoTramo = 2.95f;
        float xCentro1 = 29.80f; // Tramo 1 (Este: 28.32..31.28) sube hacia +Z
        float xCentro2 = 26.60f; // Tramo 2 (Oeste: 25.12..28.08) sube de vuelta hacia -Z
        float xDivisor = 28.20f;

        // Tramo 1 (Este)
        for (int i = 0; i < escalonesPorTramo; i++)
        {
            float ySup = (i + 1) * contrahuella;
            float zCentro = zInicio + (i + 0.5f) * huella;
            CrearCaja($"T1_{sufijo}_Esc_{i + 1:00}", padre,
                new Vector3(xCentro1, ySup - contrahuella * 0.5f, zCentro),
                new Vector3(anchoTramo, contrahuella, huella + 0.03f), matEscalera);
        }
        CrearLosaInclinada($"T1_{sufijo}_Garganta", padre,
            new Vector3(xCentro1, -0.10f, zInicio), new Vector3(xCentro1, mediaAltura - 0.10f, zDescansoInicio),
            anchoTramo, 0.24f, matFachadaBlanca);

        // Descanso Intermedio ancho (6.15m x 2.65m)
        CrearCaja($"Descanso_Intermedio_{sufijo}", padre,
            new Vector3((25.12f + 31.28f) * 0.5f, mediaAltura - 0.12f, (zDescansoInicio + zDescansoFin) * 0.5f),
            new Vector3(6.16f, 0.24f, zDescansoFin - zDescansoInicio), matEscalera);

        // Columna estructural cuadrada blanca en el centro del arranque (como en la foto)
        CrearCaja($"Columna_Escalera_{sufijo}", padre,
            new Vector3(xDivisor, alturaTotal * 0.5f, zInicio),
            new Vector3(0.36f, alturaTotal, 0.36f), matFachadaBlanca);

        // Tramo 2 (Oeste)
        for (int i = 0; i < escalonesPorTramo; i++)
        {
            float ySup = mediaAltura + (i + 1) * contrahuella;
            float zCentro = zDescansoInicio - (i + 0.5f) * huella;
            CrearCaja($"T2_{sufijo}_Esc_{i + 1:00}", padre,
                new Vector3(xCentro2, ySup - contrahuella * 0.5f, zCentro),
                new Vector3(anchoTramo, contrahuella, huella + 0.03f), matEscalera);
        }
        CrearLosaInclinada($"T2_{sufijo}_Garganta", padre,
            new Vector3(xCentro2, mediaAltura - 0.10f, zDescansoInicio), new Vector3(xCentro2, alturaTotal - 0.10f, zInicio),
            anchoTramo, 0.24f, matFachadaBlanca);

        // Barandal central rediseñado (zanca blanca + postes plateados + pasamanos madera rojiza)
        // Terminando exactamente en zInicio = 14.0 para NO sobrepasar hacia el descanso superior
        CrearBarandalEscaleraInclinado($"Barandal_T1_{sufijo}", padre,
            new Vector3(xDivisor + 0.12f, 0f, zInicio + 0.2f),
            new Vector3(xDivisor + 0.12f, mediaAltura, zDescansoInicio));

        CrearBarandalEscaleraInclinado($"Barandal_T2_{sufijo}", padre,
            new Vector3(xDivisor - 0.12f, mediaAltura, zDescansoInicio),
            new Vector3(xDivisor - 0.12f, alturaTotal, zInicio + 0.2f));
    }

    static void CrearBarandalEscaleraInclinado(string nombre, Transform padre, Vector3 inicioPiso, Vector3 finPiso)
    {
        GameObject g = CrearGrupo(nombre, padre);
        // Zanca lateral blanca baja
        CrearLosaInclinada(nombre + "_Zanca", g.transform,
            inicioPiso + Vector3.up * 0.22f, finPiso + Vector3.up * 0.22f, 0.10f, 0.36f, matFachadaBlanca);

        // 4 postes metálicos plateados verticales
        for (int i = 0; i <= 3; i++)
        {
            Vector3 p = Vector3.Lerp(inicioPiso, finPiso, i / 3f);
            CrearCaja($"{nombre}_Poste_{i}", g.transform, p + Vector3.up * 0.52f, new Vector3(0.05f, 0.90f, 0.05f), matBarandal);
        }

        // Pasamanos grueso de madera marrón-rojizo encima (Foto)
        CrearLosaInclinada(nombre + "_Pasamanos", g.transform,
            inicioPiso + Vector3.up * 0.98f, finPiso + Vector3.up * 0.98f, 0.12f, 0.10f, matPasamanosEscalera);
    }

    static void CrearBarandalEscaleraHorizontal(string nombre, Transform padre, Vector3 inicio, Vector3 fin)
    {
        GameObject g = CrearGrupo(nombre, padre);
        float len = Vector3.Distance(inicio, fin);
        Quaternion rot = Quaternion.LookRotation((fin - inicio).normalized);

        int posts = Mathf.Max(2, Mathf.RoundToInt(len / 1.2f));
        for (int i = 0; i <= posts; i++)
        {
            Vector3 p = Vector3.Lerp(inicio, fin, (float)i / posts);
            CrearCaja($"{nombre}_Poste_{i}", g.transform, p + Vector3.up * 0.52f, new Vector3(0.05f, 1.0f, 0.05f), matBarandal);
        }

        GameObject top = CrearCaja(nombre + "_Pasamanos", g.transform,
            (inicio + fin) * 0.5f + Vector3.up * 1.02f, new Vector3(0.12f, 0.10f, len + 0.1f), matPasamanosEscalera);
        top.transform.localRotation = rot;

        GameObject mid = CrearCaja(nombre + "_BarraMedia", g.transform,
            (inicio + fin) * 0.5f + Vector3.up * 0.52f, new Vector3(0.05f, 0.05f, len), matBarandal);
        mid.transform.localRotation = rot;
    }

    // =========================================================================
    // BLOQUE DE ASCENSORES EN TODOS LOS PISOS (EN FRENTE DE LAS ESCALERAS)
    // Muro frontal gris-azulado + dos puertas metálicas blancas (Foto)
    // =========================================================================
    static void ConstruirBloqueAscensores(Transform padre, string tagPiso, bool incluirMurosLaterales)
    {
        // En pisos superiores (1-4) la caja de ascensores es ligeramente más compacta (26.3..32.5)
        // para dejar los pasillitos laterales vidriados a izquierda y derecha hacia la oficina trasera (Foto 7).
        float xMin = incluirMurosLaterales ? AscXMin : 26.3f;
        float xMax = incluirMurosLaterales ? AscXMax : 32.5f;
        float xCentro = (xMin + xMax) * 0.5f;
        float anchoCabina = (xMax - xMin) * 0.5f;

        // Muros de caja de ascensor pintados en gris grafito oscuro (Foto 7)
        CrearMuroHorizontal($"Asc_{tagPiso}_Muro_Sur", padre, xMin, xMax, AscZMin, matMuroAscensor);
        CrearMuroVertical($"Asc_{tagPiso}_Muro_Oeste", padre, xMin, AscZMin, AscZMax, matMuroAscensor);
        CrearMuroVertical($"Asc_{tagPiso}_Muro_Este", padre, xMax, AscZMin, AscZMax, matMuroAscensor);
        CrearMuroVertical($"Asc_{tagPiso}_Divisor", padre, xCentro, AscZMin, AscZMax, matMuroAscensor);

        // Frente Norte (Z = 7.4) mirando directo a las escaleras (+Z), color gris grafito oscuro como Foto 7
        float[] centrosX = { xMin + anchoCabina * 0.5f, xCentro + anchoCabina * 0.5f };
        for (int i = 0; i < 2; i++)
        {
            float cx = centrosX[i];
            float segMin = i == 0 ? xMin : xCentro;
            float segMax = i == 0 ? xCentro : xMax;

            CrearMuroHorizontalConPuerta($"Asc_{tagPiso}_{i + 1}_Frente", padre, segMin, segMax, AscZMax, cx - 0.72f, cx + 0.72f, matMuroAscensor, matMarco, null, true);
            CrearCaja($"Asc_{tagPiso}_{i + 1}_Puerta_Izq", padre, new Vector3(cx - 0.35f, AlturaPuerta * 0.5f, AscZMax - 0.04f), new Vector3(0.68f, AlturaPuerta - 0.04f, 0.06f), matAscensor);
            CrearCaja($"Asc_{tagPiso}_{i + 1}_Puerta_Der", padre, new Vector3(cx + 0.35f, AlturaPuerta * 0.5f, AscZMax - 0.04f), new Vector3(0.68f, AlturaPuerta - 0.04f, 0.06f), matAscensor);
            CrearEtiqueta($"Label_Asc_{tagPiso}_{i + 1}", padre, $"ASCENSOR {i + 1}", new Vector3(cx, 2.68f, AscZMax + 0.16f), 180f, 2.4f);
        }
        // Botonera y cartel negro entre ambos ascensores (Foto 7)
        CrearCaja($"Asc_{tagPiso}_Botonera", padre, new Vector3(xCentro, 1.35f, AscZMax + 0.13f), new Vector3(0.18f, 0.34f, 0.03f), matAscensor);
        CrearCaja($"Asc_{tagPiso}_CartelNegro", padre, new Vector3(xCentro, 1.85f, AscZMax + 0.13f), new Vector3(0.38f, 0.52f, 0.03f), matMarco);
    }

    // =========================================================================
    // FACHADA EXTERIOR ARQUITECTÓNICA (82m x 21m x N NIVELES)
    // =========================================================================
    static void ConstruirFachadaYTecho(Transform raiz, int numNiveles)
    {
        GameObject fachada = CrearGrupo("Fachada_Exterior_Edificio", raiz);
        float alturaEdificio = numNiveles * PasoPiso; // 5 * 3.70 = 18.50 m

        // Portal gris oscuro de doble altura en la entrada / terraza (PB + 1er piso)
        GameObject portal = CrearGrupo("Portal_Entrada_Gris", fachada.transform);
        float alturaPortal = 2 * PasoPiso + 0.15f;
        CrearCaja("Portal_Columna_Sur", portal.transform, new Vector3(-0.35f, alturaPortal * 0.5f, 6.6f), new Vector3(1.1f, alturaPortal, 1.1f), matPortalGris);
        CrearCaja("Portal_Columna_Norte", portal.transform, new Vector3(-0.35f, alturaPortal * 0.5f, 12.4f), new Vector3(1.1f, alturaPortal, 1.1f), matPortalGris);
        CrearCaja("Portal_Viga_Superior", portal.transform, new Vector3(-0.35f, alturaPortal - 0.55f, 9.5f), new Vector3(1.1f, 1.1f, 6.9f), matPortalGris);

        // Celosía blanca horizontal sobre el portal en pisos 2, 3 y 4
        GameObject celosia = CrearGrupo("Celosia_Oeste", fachada.transform);
        for (float y = 2 * PasoPiso + 0.25f; y < alturaEdificio - 0.25f; y += 0.28f)
            CrearCaja("Lama_Celosia", celosia.transform, new Vector3(-0.22f, y, 9.5f), new Vector3(0.18f, 0.08f, 5.2f), matCelosia);

        // Marco perimetral rojo
        GameObject marcoRojo = CrearGrupo("Marco_Rojo_Exterior", fachada.transform);
        float grosorRojo = 0.85f;
        float alturaTotalMarco = alturaEdificio + 0.9f;

        CrearCaja("MarcoRojo_Col_OesteSur", marcoRojo.transform, new Vector3(-0.25f, alturaTotalMarco * 0.5f, -0.25f), new Vector3(grosorRojo, alturaTotalMarco, grosorRojo), matMarcoRojo);
        CrearCaja("MarcoRojo_Col_OesteNorte", marcoRojo.transform, new Vector3(-0.25f, alturaTotalMarco * 0.5f, FondoTotal + 0.25f), new Vector3(grosorRojo, alturaTotalMarco, grosorRojo), matMarcoRojo);
        CrearCaja("MarcoRojo_Col_EsteSur", marcoRojo.transform, new Vector3(AnchoTotal + 0.25f, alturaTotalMarco * 0.5f, -0.25f), new Vector3(grosorRojo, alturaTotalMarco, grosorRojo), matMarcoRojo);
        CrearCaja("MarcoRojo_Col_EsteNorte", marcoRojo.transform, new Vector3(AnchoTotal + 0.25f, alturaTotalMarco * 0.5f, FondoTotal + 0.25f), new Vector3(grosorRojo, alturaTotalMarco, grosorRojo), matMarcoRojo);

        CrearCaja("MarcoRojo_Corona_Sur", marcoRojo.transform, new Vector3(AnchoTotal * 0.5f, alturaTotalMarco - 0.45f, -0.25f), new Vector3(AnchoTotal + 1.35f, 0.95f, grosorRojo), matMarcoRojo);
        CrearCaja("MarcoRojo_Corona_Norte", marcoRojo.transform, new Vector3(AnchoTotal * 0.5f, alturaTotalMarco - 0.45f, FondoTotal + 0.25f), new Vector3(AnchoTotal + 1.35f, 0.95f, grosorRojo), matMarcoRojo);
        CrearCaja("MarcoRojo_Corona_Oeste", marcoRojo.transform, new Vector3(-0.25f, alturaTotalMarco - 0.45f, FondoTotal * 0.5f), new Vector3(grosorRojo, 0.95f, FondoTotal + 1.35f), matMarcoRojo);
        CrearCaja("MarcoRojo_Corona_Este", marcoRojo.transform, new Vector3(AnchoTotal + 0.25f, alturaTotalMarco - 0.45f, FondoTotal * 0.5f), new Vector3(grosorRojo, 0.95f, FondoTotal + 1.35f), matMarcoRojo);

        // Retícula blanca
        GameObject reticula = CrearGrupo("Reticula_Blanca_Fachada", fachada.transform);
        for (int p = 1; p <= numNiveles; p++)
        {
            float yViga = p * PasoPiso - 0.10f;
            CrearCaja($"VigaBlanca_Sur_P{p}", reticula.transform, new Vector3(AnchoTotal * 0.5f, yViga, -0.22f), new Vector3(AnchoTotal, 0.45f, 0.45f), matFachadaBlanca);
            CrearCaja($"VigaBlanca_Norte_P{p}", reticula.transform, new Vector3(AnchoTotal * 0.5f, yViga, FondoTotal + 0.22f), new Vector3(AnchoTotal, 0.45f, 0.45f), matFachadaBlanca);
        }

        for (float x = 6.0f; x <= AnchoTotal - 6.0f; x += 6.0f)
        {
            float yInicioSur = x < XInicioCuerpo ? 2 * PasoPiso : PasoPiso;
            float altoSur = alturaEdificio - yInicioSur;
            CrearCaja($"ColBlanca_Sur_{x:0}", reticula.transform, new Vector3(x, yInicioSur + altoSur * 0.5f, -0.22f), new Vector3(0.42f, altoSur, 0.45f), matFachadaBlanca);
            CrearCaja($"ColBlanca_Norte_{x:0}", reticula.transform, new Vector3(x, alturaEdificio * 0.5f, FondoTotal + 0.22f), new Vector3(0.42f, alturaEdificio, 0.45f), matFachadaBlanca);
        }

        // Techo a dos aguas + casetas superiores
        GameObject techo = CrearGrupo("Techo_Cubierta", fachada.transform);
        float yBaseTecho = alturaEdificio + 0.05f;
        GameObject faldSur = CrearCaja("Techo_Fald_Sur", techo.transform, new Vector3(AnchoTotal * 0.5f, yBaseTecho + 0.65f, FondoTotal * 0.25f), new Vector3(AnchoTotal - 0.6f, 0.14f, FondoTotal * 0.52f), matTechoMetal);
        faldSur.transform.localRotation = Quaternion.Euler(-7.5f, 0f, 0f);
        GameObject faldNorte = CrearCaja("Techo_Fald_Norte", techo.transform, new Vector3(AnchoTotal * 0.5f, yBaseTecho + 0.65f, FondoTotal * 0.75f), new Vector3(AnchoTotal - 0.6f, 0.14f, FondoTotal * 0.52f), matTechoMetal);
        faldNorte.transform.localRotation = Quaternion.Euler(7.5f, 0f, 0f);

        CrearCaja("Caseta_Techo_Escaleras", techo.transform, new Vector3(28.2f, yBaseTecho + 1.4f, 17.5f), new Vector3(6.8f, 2.4f, 6.8f), matFachadaBlanca);
        CrearCaja("Caseta_Techo_Ascensores", techo.transform, new Vector3(29.5f, yBaseTecho + 1.6f, 5.6f), new Vector3(8.4f, 2.8f, 3.8f), matFachadaBlanca);
    }

    // =========================================================================
    // UTILIDADES Y CONEXIÓN DE EMERGENCIA
    // =========================================================================
    static void CrearLosaConHuecoEscalera(string nombre, Transform padre, float yBase, float xMin, float xMax, Material mat)
    {
        GameObject grupo = CrearGrupo(nombre, padre);
        float yCentro = yBase + GrosorLosa * 0.5f;

        CrearCaja(nombre + "_Sur", grupo.transform, new Vector3((xMin + xMax) * 0.5f, yCentro, EscZMin * 0.5f), new Vector3(xMax - xMin, GrosorLosa, EscZMin), mat);
        CrearCaja(nombre + "_NorteOeste", grupo.transform, new Vector3((xMin + EscXMin) * 0.5f, yCentro, (EscZMin + FondoTotal) * 0.5f), new Vector3(EscXMin - xMin, GrosorLosa, FondoTotal - EscZMin), mat);
        CrearCaja(nombre + "_NorteEste", grupo.transform, new Vector3((EscXMax + xMax) * 0.5f, yCentro, (EscZMin + FondoTotal) * 0.5f), new Vector3(xMax - EscXMax, GrosorLosa, FondoTotal - EscZMin), mat);
    }

    // Losa entre Piso 2 y Piso 3 con hueco real del derrumbe en medio del pasillo (X: 52.0..57.5, Z: 7.4..11.4)
    static void CrearLosaPiso2ConHuecoDerrumbe(string nombre, Transform padre, float yBase, float xMin, float xMax, Material mat)
    {
        GameObject grupo = CrearGrupo(nombre, padre);
        float yCentro = yBase + GrosorLosa * 0.5f;
        float hxMin = 52.0f, hxMax = 57.5f, hzMin = 7.4f, hzMax = 11.4f;

        // Parte Norte (igual, con hueco de escaleras)
        CrearCaja(nombre + "_NorteOeste", grupo.transform, new Vector3((xMin + EscXMin) * 0.5f, yCentro, (EscZMin + FondoTotal) * 0.5f), new Vector3(EscXMin - xMin, GrosorLosa, FondoTotal - EscZMin), mat);
        CrearCaja(nombre + "_NorteEste", grupo.transform, new Vector3((EscXMax + xMax) * 0.5f, yCentro, (EscZMin + FondoTotal) * 0.5f), new Vector3(xMax - EscXMax, GrosorLosa, FondoTotal - EscZMin), mat);

        // Parte Sur (Z: 0..14.0) partida alrededor del hueco de derrumbe (hxMin..hxMax, hzMin..hzMax)
        CrearCaja(nombre + "_Sur_Oeste", grupo.transform, new Vector3((xMin + hxMin) * 0.5f, yCentro, EscZMin * 0.5f), new Vector3(hxMin - xMin, GrosorLosa, EscZMin), mat);
        CrearCaja(nombre + "_Sur_Este", grupo.transform, new Vector3((hxMax + xMax) * 0.5f, yCentro, EscZMin * 0.5f), new Vector3(xMax - hxMax, GrosorLosa, EscZMin), mat);
        CrearCaja(nombre + "_Hueco_FranjaSur", grupo.transform, new Vector3((hxMin + hxMax) * 0.5f, yCentro, hzMin * 0.5f), new Vector3(hxMax - hxMin, GrosorLosa, hzMin), mat);
        CrearCaja(nombre + "_Hueco_FranjaNorte", grupo.transform, new Vector3((hxMin + hxMax) * 0.5f, yCentro, (hzMax + EscZMin) * 0.5f), new Vector3(hxMax - hxMin, GrosorLosa, EscZMin - hzMax), mat);
    }

    // Derrumbe en el pasillo del Piso 2: bloquea paso desde escaleras (Oeste) hacia baños (Este),
    // pero ofrece una losa inclinada de salida unidireccional desde el lado de los baños (Este) hacia las escaleras (Oeste).
    static void ConstruirDerrumbePiso2(Transform padre)
    {
        GameObject d = CrearGrupo("Derrumbe_Piso3_En_Piso2", padre);

        // Muro vertical de escombros en el lado Oeste (X = 52.0..55.4, altura 2.05m): imposible subir desde las escaleras!
        CrearCaja("Bloque_Esc_Oeste_1", d.transform, new Vector3(53.7f, 1.02f, 9.4f), new Vector3(3.4f, 2.04f, 3.92f), matEscombros);
        CrearCaja("Bloque_Esc_Irreg_1", d.transform, new Vector3(52.3f, 0.72f, 8.2f), new Vector3(1.1f, 1.44f, 1.4f), matPortalGris).transform.localRotation = Quaternion.Euler(4f, 12f, -5f);
        CrearCaja("Bloque_Esc_Irreg_2", d.transform, new Vector3(52.4f, 0.85f, 10.6f), new Vector3(1.2f, 1.70f, 1.3f), matEscombros).transform.localRotation = Quaternion.Euler(-5f, -15f, 6f);
        CrearCaja("Viga_Derrumbe_Oeste", d.transform, new Vector3(52.1f, 1.92f, 9.4f), new Vector3(0.45f, 0.35f, 3.85f), matPortalGris);

        // Rampa de losa caída en el lado Este (baños -> cima de escombros: X = 61.6 Y=0 hasta X = 55.2 Y=2.02, ~17.5 grados)
        // Permite subir caminando desde el lado de los baños y caer al lado de las escaleras para escapar!
        Vector3 inicioRampa = new Vector3(61.6f, -0.05f, 9.4f);
        Vector3 finRampa = new Vector3(55.2f, 2.00f, 9.4f);
        CrearLosaInclinada("Rampa_Escape_Escombros", d.transform, inicioRampa, finRampa, 3.85f, 0.24f, matEscombros);

        // Escombros decorativos a los costados de la rampa (sin bloquear el paso)
        CrearCaja("Escombro_Lado_N", d.transform, new Vector3(57.8f, 0.65f, 11.1f), new Vector3(1.2f, 0.9f, 0.55f), matEscombros).transform.localRotation = Quaternion.Euler(8f, 18f, -10f);
        CrearCaja("Escombro_Lado_S", d.transform, new Vector3(58.4f, 0.55f, 7.7f), new Vector3(1.1f, 0.8f, 0.55f), matEscombros).transform.localRotation = Quaternion.Euler(-7f, -20f, 12f);

        // NavMeshLink unidireccional (Este -> Oeste) para que NPCs del lado Este del Piso 2 evacuen por la rampa
        GameObject linkObj = CrearGrupo("Link_Escape_Derrumbe_P2", d.transform);
        NavMeshLink link = linkObj.AddComponent<NavMeshLink>();
        link.startPoint = new Vector3(55.4f, 2.02f, 9.4f);
        link.endPoint = new Vector3(51.0f, 0.0f, 9.4f);
        link.width = 3.2f;
        link.bidirectional = false;
        link.autoUpdate = true;
    }

    // Bordes fracturados y varillas alrededor del hueco del derrumbe en el Piso 3 + NavMeshLink de bajada al Piso 2
    static void ConstruirBordesHuecoPiso3(Transform padre)
    {
        GameObject h = CrearGrupo("Hueco_Derrumbe_Piso3", padre);

        // Trozos de losa fracturada y varillas dobladas en los bordes Oeste (52.0) y Este (57.5) del hueco
        CrearCaja("Borde_Roto_Oeste_1", h.transform, new Vector3(52.05f, 0.06f, 8.2f), new Vector3(0.45f, 0.14f, 1.5f), matEscombros).transform.localRotation = Quaternion.Euler(0f, 12f, -18f);
        CrearCaja("Borde_Roto_Oeste_2", h.transform, new Vector3(52.05f, 0.06f, 10.4f), new Vector3(0.50f, 0.14f, 1.4f), matEscombros).transform.localRotation = Quaternion.Euler(0f, -10f, -22f);
        CrearCaja("Borde_Roto_Este_1", h.transform, new Vector3(57.45f, 0.06f, 8.4f), new Vector3(0.48f, 0.14f, 1.5f), matEscombros).transform.localRotation = Quaternion.Euler(0f, -8f, 16f);
        CrearCaja("Borde_Roto_Este_2", h.transform, new Vector3(57.45f, 0.06f, 10.5f), new Vector3(0.45f, 0.14f, 1.4f), matEscombros).transform.localRotation = Quaternion.Euler(0f, 14f, 20f);

        for (int i = 0; i < 4; i++)
        {
            float zv = 7.9f + i * 1.0f;
            CrearCaja($"Varilla_O_{i}", h.transform, new Vector3(52.35f, -0.08f, zv), new Vector3(0.75f, 0.03f, 0.03f), matMarco).transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
            CrearCaja($"Varilla_E_{i}", h.transform, new Vector3(57.15f, -0.08f, zv), new Vector3(0.75f, 0.03f, 0.03f), matMarco).transform.localRotation = Quaternion.Euler(0f, 0f, 25f);
        }

        // NavMeshLink unidireccional de bajada (Piso 3 lado Este del hueco -> Piso 2 rampa lado Este)
        GameObject linkObj = CrearGrupo("Link_Bajada_Hueco_P3_P2", h.transform);
        NavMeshLink link = linkObj.AddComponent<NavMeshLink>();
        link.startPoint = new Vector3(58.3f, 0.0f, 9.4f);
        link.endPoint = new Vector3(61.8f, -PasoPiso, 9.4f);
        link.width = 3.2f;
        link.bidirectional = false;
        link.autoUpdate = true;
    }

    static void AgregarFuegosConfigurados(Transform padre, string prefijo, Vector3[] posiciones, List<Fuego> destino, bool esGrande, float escalaIni, float escalaMax)
    {
        for (int i = 0; i < posiciones.Length; i++)
        {
            GameObject go = InstanciarPrefab(RutaPrefabFuego, $"Fuego_{prefijo}_{i + 1}", padre, posiciones[i], Quaternion.identity);
            if (go != null && go.TryGetComponent<Fuego>(out var comp))
            {
                SerializedObject so = new SerializedObject(comp);
                var pGrande = so.FindProperty("esFuegoGrande");
                var pCrece = so.FindProperty("creceConElTiempo");
                var pIni = so.FindProperty("escalaInicial");
                var pMax = so.FindProperty("escalaMaxima");
                if (pGrande != null) pGrande.boolValue = esGrande;
                if (pCrece != null) pCrece.boolValue = true;
                if (pIni != null) pIni.floatValue = escalaIni;
                if (pMax != null) pMax.floatValue = escalaMax;
                so.ApplyModifiedPropertiesWithoutUndo();
                destino.Add(comp);
            }
        }
    }

    static SenalSalidaEmergencia CrearSenalSalida(string nombre, Transform padre, Vector3 pos, Quaternion rot, List<SenalSalidaEmergencia> listaSenales)
    {
        GameObject go = InstanciarPrefab(RutaPrefabSalida, nombre, padre, pos, rot);
        if (go == null)
        {
            go = CrearGrupo(nombre, padre, pos);
            go.transform.localRotation = rot;
        }

        // Caja luminosa frontal con material de Shader Graph (SG_SenalEmergencia)
        GameObject panel = CrearCaja("Panel_Luminoso_SG", go.transform, new Vector3(0f, 0f, 0f), new Vector3(0.95f, 0.36f, 0.14f), matSenalEmergencia);
        if (panel.TryGetComponent<Collider>(out var colPanel)) Object.DestroyImmediate(colPanel);

        // Aplicar material Shader Graph también a cualquier renderer del prefab base
        List<Renderer> renderers = new List<Renderer>();
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
        {
            if (r is ParticleSystemRenderer || r.GetComponent<TextMeshPro>() != null) continue;
            r.sharedMaterial = matSenalEmergencia;
            renderers.Add(r);
        }

        // Etiqueta frontal y trasera de la señal
        GameObject txtGo = new GameObject("Texto_Salida");
        txtGo.transform.SetParent(go.transform, false);
        txtGo.transform.localPosition = new Vector3(0f, 0f, -0.09f);
        TextMeshPro tmp = txtGo.AddComponent<TextMeshPro>();
        tmp.text = "SALIDA";
        tmp.fontSize = 2.2f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.rectTransform.sizeDelta = new Vector2(1.4f, 0.45f);

        // Luz auxiliar de emergencia de la señal (permanece encendida al cortarse la luz normal)
        Light luzSenal = CrearLuz("Luz_Senal", go.transform, new Vector3(0f, -0.25f, 0f), new Color(0.15f, 0.9f, 0.3f), 0.7f, 6.5f, true);

        SenalSalidaEmergencia comp = go.GetComponent<SenalSalidaEmergencia>();
        if (comp == null) comp = go.AddComponent<SenalSalidaEmergencia>();

        SerializedObject so = new SerializedObject(comp);
        var pRends = so.FindProperty("renderersSenal");
        if (pRends != null)
        {
            pRends.arraySize = renderers.Count;
            for (int i = 0; i < renderers.Count; i++)
                pRends.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
        }
        var pLuz = so.FindProperty("luzSenal");
        if (pLuz != null) pLuz.objectReferenceValue = luzSenal;
        var pTxt = so.FindProperty("etiquetaTexto");
        if (pTxt != null) pTxt.objectReferenceValue = tmp;
        so.ApplyModifiedPropertiesWithoutUndo();

        listaSenales.Add(comp);
        return comp;
    }

    static void CrearExtintoresEdificio(Transform raiz)
    {
        GameObject grupo = CrearGrupo("Extintores_Edificio", raiz);
        NavMeshModifier mod = grupo.AddComponent<NavMeshModifier>();
        mod.ignoreFromBuild = true;
        mod.applyToChildren = true;

        Material matRojoExt = ObtenerOCrearMaterial("Mat_Extintor_Rojo", new Color(0.84f, 0.10f, 0.08f), 0.25f, 0.65f);
        Material matNegroExt = ObtenerOCrearMaterial("Mat_Extintor_Negro", new Color(0.12f, 0.12f, 0.14f), 0.1f, 0.4f);

        Vector3[] posiciones =
        {
            new Vector3(23.8f, 0f, 11.6f),           // Planta Baja junto al inicio del jugador
            new Vector3(45.2f, 0f, 6.4f),            // Planta Baja entrada Biblioteca
            new Vector3(32.4f, PasoPiso, 10.6f),     // Primer Piso junto a escaleras
            new Vector3(32.4f, PasoPiso * 2, 10.6f), // Segundo Piso junto a escaleras
            new Vector3(32.4f, PasoPiso * 4, 10.6f)  // Cuarto Piso junto a escaleras / labs
        };

        for (int i = 0; i < posiciones.Length; i++)
        {
            GameObject ext = CrearGrupo($"Extintor_{i + 1}", grupo.transform, posiciones[i]);

            GameObject tanque = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tanque.name = "Tanque";
            tanque.transform.SetParent(ext.transform, false);
            tanque.transform.localPosition = new Vector3(0f, 0.36f, 0f);
            tanque.transform.localScale = new Vector3(0.24f, 0.34f, 0.24f);
            tanque.GetComponent<Renderer>().sharedMaterial = matRojoExt;
            if (tanque.TryGetComponent<Collider>(out var c1)) Object.DestroyImmediate(c1);

            GameObject boq = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            boq.name = "Boquilla";
            boq.transform.SetParent(ext.transform, false);
            boq.transform.localPosition = new Vector3(0.08f, 0.72f, 0f);
            boq.transform.localRotation = Quaternion.Euler(0f, 0f, -55f);
            boq.transform.localScale = new Vector3(0.06f, 0.16f, 0.06f);
            boq.GetComponent<Renderer>().sharedMaterial = matNegroExt;
            if (boq.TryGetComponent<Collider>(out var c2)) Object.DestroyImmediate(c2);

            GameObject lblGo = new GameObject("Etiqueta_Extintor");
            lblGo.transform.SetParent(ext.transform, false);
            lblGo.transform.localPosition = new Vector3(0f, 1.18f, 0f);
            TextMeshPro tmp = lblGo.AddComponent<TextMeshPro>();
            tmp.text = "EXTINTOR [E]";
            tmp.fontSize = 2.4f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(1f, 0.35f, 0.25f);
            tmp.rectTransform.sizeDelta = new Vector2(2.6f, 0.6f);

            ExtintorRecogible comp = ext.AddComponent<ExtintorRecogible>();
            SerializedObject so = new SerializedObject(comp);
            var pEtiq = so.FindProperty("etiqueta");
            if (pEtiq != null) pEtiq.objectReferenceValue = tmp;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    static PropagadorIncendio CrearPropagadorIncendio(Transform raiz, List<Fuego> focosPropagacion)
    {
        GameObject go = CrearGrupo("Propagacion_Incendio", raiz);
        PropagadorIncendio prop = go.AddComponent<PropagadorIncendio>();

        GameObject prefabFuego = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefabFuego);
        float y0 = 0f, y1 = PasoPiso, y2 = PasoPiso * 2f, y3 = PasoPiso * 3f, y4 = PasoPiso * 4f;
        Vector3[] puntosDinamicos =
        {
            // Planta Baja
            new Vector3(16.0f, y0, 9.5f), new Vector3(31.0f, y0, 10.5f), new Vector3(44.0f, y0, 5.0f),
            new Vector3(58.0f, y0, 5.0f), new Vector3(72.0f, y0, 6.0f), new Vector3(21.5f, y0, 15.5f),
            // Primer Piso
            new Vector3(24.0f, y1, 9.4f), new Vector3(44.5f, y1, 9.4f), new Vector3(56.0f, y1, 9.4f),
            new Vector3(38.0f, y1, 15.5f), new Vector3(50.0f, y1, 4.2f), new Vector3(69.5f, y1, 15.0f),
            // Segundo Piso
            new Vector3(24.0f, y2, 9.4f), new Vector3(42.0f, y2, 9.4f), new Vector3(64.0f, y2, 9.4f),
            new Vector3(12.0f, y2, 4.5f), new Vector3(39.0f, y2, 15.5f), new Vector3(62.0f, y2, 15.5f),
            // Tercer Piso
            new Vector3(24.0f, y3, 9.4f), new Vector3(42.0f, y3, 9.4f), new Vector3(64.0f, y3, 9.4f),
            new Vector3(12.0f, y3, 15.5f), new Vector3(49.0f, y3, 15.5f), new Vector3(70.0f, y3, 15.5f),
            // Cuarto Piso (Labs y Auditorio)
            new Vector3(24.0f, y4, 9.4f), new Vector3(42.0f, y4, 9.4f), new Vector3(58.0f, y4, 9.4f),
            new Vector3(12.0f, y4, 10.5f), new Vector3(38.0f, y4, 15.5f), new Vector3(52.0f, y4, 4.0f)
        };

        SerializedObject so = new SerializedObject(prop);
        var pFocos = so.FindProperty("focosPropagacion");
        if (pFocos != null)
        {
            pFocos.arraySize = focosPropagacion.Count;
            for (int i = 0; i < focosPropagacion.Count; i++)
                pFocos.GetArrayElementAtIndex(i).objectReferenceValue = focosPropagacion[i];
        }
        var pPref = so.FindProperty("prefabFuego");
        if (pPref != null) pPref.objectReferenceValue = prefabFuego;
        var pPts = so.FindProperty("puntosGeneracionDinamica");
        if (pPts != null)
        {
            pPts.arraySize = puntosDinamicos.Length;
            for (int i = 0; i < puntosDinamicos.Length; i++)
                pPts.GetArrayElementAtIndex(i).vector3Value = puntosDinamicos[i];
        }
        var pRet = so.FindProperty("retardoInicial");
        if (pRet != null) pRet.floatValue = 6f;
        var pInt = so.FindProperty("intervaloEntreFocos");
        if (pInt != null) pInt.floatValue = 7f;
        so.ApplyModifiedPropertiesWithoutUndo();
        return prop;
    }

    static RutaBloqueada CrearRutaBloqueadaPasilloEste(Transform raiz, SenalSalidaEmergencia senalAsociada)
    {
        // Bloquea el pasillo Este entre los ascensores (X=33.6) y SalaAux (X=37.2) en Planta Baja.
        // Antes del derrumbe el paso está abierto en el NavMesh; a los 9s se activa NavMeshObstacle (carving)
        // obligando a las personas a recalcular la ruta por el lado Oeste de los ascensores (X < 25.4).
        GameObject go = CrearGrupo("Bloqueo_Ruta_PasilloEste", raiz, new Vector3(35.4f, 0f, 7.6f));
        NavMeshModifier mod = go.AddComponent<NavMeshModifier>();
        mod.ignoreFromBuild = true;
        mod.applyToChildren = true;

        NavMeshObstacle obst = go.AddComponent<NavMeshObstacle>();
        obst.shape = NavMeshObstacleShape.Box;
        obst.center = new Vector3(0f, 1.5f, 0f);
        obst.size = new Vector3(3.8f, 3.0f, 2.8f);
        obst.carving = true;
        obst.carveOnlyStationary = false;
        obst.enabled = false;

        GameObject escombros = CrearGrupo("Visual_Derrumbe", go.transform);
        CrearCaja("Bloque_Derrumbe_1", escombros.transform, new Vector3(-0.75f, 0.55f, 0.25f), new Vector3(1.5f, 1.1f, 1.3f), matEscombros).transform.localRotation = Quaternion.Euler(4f, 14f, -8f);
        CrearCaja("Bloque_Derrumbe_2", escombros.transform, new Vector3(0.85f, 0.48f, -0.2f), new Vector3(1.4f, 0.96f, 1.4f), matEscombros).transform.localRotation = Quaternion.Euler(-6f, -18f, 7f);
        CrearCaja("Viga_Caida", escombros.transform, new Vector3(0f, 1.28f, 0f), new Vector3(3.45f, 0.36f, 0.48f), matPortalGris).transform.localRotation = Quaternion.Euler(0f, 8f, -11f);
        CrearCaja("Bloque_Derrumbe_3", escombros.transform, new Vector3(0.1f, 0.42f, 0.65f), new Vector3(1.2f, 0.85f, 0.9f), matEscombros).transform.localRotation = Quaternion.Euler(10f, 26f, 5f);

        GameObject fuegoGo = InstanciarPrefab(RutaPrefabFuego, "Fuego_Bloqueo_PasilloEste", go.transform, new Vector3(0f, 0.2f, 0f), Quaternion.identity);
        Fuego fuegoComp = null;
        if (fuegoGo != null && fuegoGo.TryGetComponent<Fuego>(out fuegoComp))
        {
            SerializedObject soF = new SerializedObject(fuegoComp);
            var pGr = soF.FindProperty("esFuegoGrande");
            var pIn = soF.FindProperty("escalaInicial");
            var pMx = soF.FindProperty("escalaMaxima");
            if (pGr != null) pGr.boolValue = true;
            if (pIn != null) pIn.floatValue = 1.6f;
            if (pMx != null) pMx.floatValue = 2.3f;
            soF.ApplyModifiedPropertiesWithoutUndo();
        }

        escombros.SetActive(false);

        RutaBloqueada ruta = go.AddComponent<RutaBloqueada>();
        SerializedObject so = new SerializedObject(ruta);
        var pSeg = so.FindProperty("segundosHastaBloqueo");
        if (pSeg != null) pSeg.floatValue = 9f;
        var pObs = so.FindProperty("obstaculoNavMesh");
        if (pObs != null) pObs.objectReferenceValue = obst;
        var pVis = so.FindProperty("visualDerrumbe");
        if (pVis != null) pVis.objectReferenceValue = escombros;
        var pFue = so.FindProperty("fuegoBloqueo");
        if (pFue != null) pFue.objectReferenceValue = fuegoComp;
        var pSen = so.FindProperty("senalesAsociadas");
        if (pSen != null && senalAsociada != null)
        {
            pSen.arraySize = 1;
            pSen.GetArrayElementAtIndex(0).objectReferenceValue = senalAsociada;
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        return ruta;
    }

    static void AgregarLucesNivel(Transform padreNivel, Transform padreEmergencia, string prefijo, List<Light> lucesAlarma, List<Light> lucesNormales)
    {
        GameObject grupoLuz = CrearGrupo($"Iluminacion_{prefijo}", padreNivel);
        Vector3[] posAmb =
        {
            new Vector3(9.5f, 3.1f, 9.5f), new Vector3(28.5f, 3.1f, 9.5f),
            new Vector3(48.0f, 3.1f, 9.5f), new Vector3(68.0f, 3.1f, 9.5f)
        };
        for (int i = 0; i < posAmb.Length; i++)
            lucesNormales.Add(CrearLuz($"Luz_{prefijo}_{i + 1}", grupoLuz.transform, posAmb[i], new Color(1f, 0.96f, 0.88f), 1.4f, 20f, true));

        Vector3[] posAlarma =
        {
            new Vector3(27.0f, 3.1f, 9.5f), new Vector3(50.0f, 3.1f, 9.5f), new Vector3(70.0f, 3.1f, 10.5f)
        };
        for (int i = 0; i < posAlarma.Length; i++)
            lucesAlarma.Add(CrearLuz($"LuzAlarma_{prefijo}_{i + 1}", padreEmergencia, posAlarma[i], Color.red, 0f, 20f, false));
    }

    static void ConectarSistemaEmergencia(
        List<Fuego> fuegosIniciales,
        List<Light> lucesEmergencia,
        List<Light> lucesNormales,
        List<PersonaEvacuando> personas,
        List<SenalSalidaEmergencia> senales,
        PropagadorIncendio propagador,
        RutaBloqueada rutaBloqueada)
    {
        GameObject emergenciaRoot = GameObject.Find("Emergencia");
        if (emergenciaRoot != null)
        {
            foreach (Fuego fViejo in emergenciaRoot.GetComponentsInChildren<Fuego>(true))
            {
                Undo.RecordObject(fViejo.gameObject, "Desactivar fuego anterior");
                fViejo.gameObject.SetActive(false);
            }
        }

        LucesAlarma lucesAlarma = Object.FindAnyObjectByType<LucesAlarma>();
        if (lucesAlarma != null)
        {
            SerializedObject soLuces = new SerializedObject(lucesAlarma);
            SerializedProperty propEmer = soLuces.FindProperty("luces");
            if (propEmer != null && lucesEmergencia.Count > 0)
            {
                propEmer.arraySize = lucesEmergencia.Count;
                for (int i = 0; i < lucesEmergencia.Count; i++)
                    propEmer.GetArrayElementAtIndex(i).objectReferenceValue = lucesEmergencia[i];
            }
            SerializedProperty propNorm = soLuces.FindProperty("lucesNormales");
            if (propNorm != null && lucesNormales.Count > 0)
            {
                propNorm.arraySize = lucesNormales.Count;
                for (int i = 0; i < lucesNormales.Count; i++)
                    propNorm.GetArrayElementAtIndex(i).objectReferenceValue = lucesNormales[i];
            }
            soLuces.ApplyModifiedProperties();
            EditorUtility.SetDirty(lucesAlarma);
        }

        GestorEmergencia gestor = Object.FindAnyObjectByType<GestorEmergencia>();
        if (gestor != null)
        {
            SerializedObject soGestor = new SerializedObject(gestor);
            SerializedProperty propEvento = soGestor.FindProperty("alIniciarEmergencia");
            SerializedProperty calls = propEvento?.FindPropertyRelative("m_PersistentCalls.m_Calls");
            if (calls != null)
            {
                for (int i = calls.arraySize - 1; i >= 0; i--)
                {
                    Object t = calls.GetArrayElementAtIndex(i).FindPropertyRelative("m_Target")?.objectReferenceValue;
                    if (t == null || t is Fuego || t is PersonaEvacuando || t is SenalSalidaEmergencia || t is PropagadorIncendio || t is RutaBloqueada)
                        calls.DeleteArrayElementAtIndex(i);
                }
                soGestor.ApplyModifiedProperties();
            }

            var field = typeof(GestorEmergencia).GetField("alIniciarEmergencia",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field?.GetValue(gestor) is UnityEvent evento)
            {
                foreach (Fuego f in fuegosIniciales) UnityEventTools.AddVoidPersistentListener(evento, f.Encender);
                foreach (PersonaEvacuando p in personas) UnityEventTools.AddVoidPersistentListener(evento, p.Evacuar);
                foreach (SenalSalidaEmergencia s in senales) UnityEventTools.AddVoidPersistentListener(evento, s.ActivarEmergencia);
                if (propagador != null) UnityEventTools.AddVoidPersistentListener(evento, propagador.IniciarPropagacion);
                if (rutaBloqueada != null) UnityEventTools.AddVoidPersistentListener(evento, rutaBloqueada.ProgramarBloqueo);
                EditorUtility.SetDirty(gestor);
            }
        }
    }

    static void UbicarJugadorYLimites()
    {
        ControladorPrimeraPersona jugador = Object.FindAnyObjectByType<ControladorPrimeraPersona>();
        if (jugador != null)
        {
            Undo.RecordObject(jugador.transform, "Ubicar Jugador");
            jugador.transform.position = new Vector3(22.5f, 0.05f, 9.5f);
            jugador.transform.rotation = Quaternion.Euler(0f, 55f, 0f);
            if (jugador.GetComponent<ControladorExtintor>() == null)
            {
                jugador.gameObject.AddComponent<ControladorExtintor>();
                EditorUtility.SetDirty(jugador.gameObject);
            }
            if (jugador.GetComponent<ControladorPuertas>() == null)
            {
                jugador.gameObject.AddComponent<ControladorPuertas>();
                EditorUtility.SetDirty(jugador.gameObject);
            }
            // Reemplazar GestorRescateCiviles antiguo por el nuevo componente modular SistemaPuntajeRescate
            GestorRescateCiviles viejoGestor = jugador.GetComponent<GestorRescateCiviles>();
            if (viejoGestor != null) Object.DestroyImmediate(viejoGestor);
            if (jugador.GetComponent<SistemaPuntajeRescate>() == null)
            {
                jugador.gameObject.AddComponent<SistemaPuntajeRescate>();
                EditorUtility.SetDirty(jugador.gameObject);
            }

            // Humo m\u00e1s jugable: da\u00f1o m\u00e1s lento y escalado por piso (PB = 0, P1 < P2 < P3 < P4)
            SaludJugador salud = jugador.GetComponent<SaludJugador>();
            if (salud != null)
            {
                SerializedObject soS = new SerializedObject(salud);
                soS.FindProperty("danoHumoDePie").floatValue = 2.2f;
                soS.FindProperty("danoHumoAgachado").floatValue = 0.5f;
                SerializedProperty pMult = soS.FindProperty("multiplicadorPorPiso");
                float[] mults = { 0f, 0.35f, 0.65f, 1f, 1.25f };
                pMult.arraySize = mults.Length;
                for (int i = 0; i < mults.Length; i++) pMult.GetArrayElementAtIndex(i).floatValue = mults[i];
                soS.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(salud);
            }
        }

        // El humo se expande mucho m\u00e1s lento (150 s hasta el m\u00e1ximo y densidad menor)
        HumoAmbiente humo = Object.FindAnyObjectByType<HumoAmbiente>();
        if (humo != null)
        {
            SerializedObject soH = new SerializedObject(humo);
            soH.FindProperty("densidadMaxima").floatValue = 0.045f;
            soH.FindProperty("segundosHastaMaximo").floatValue = 150f;
            soH.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(humo);
        }

        LimiteEscenario limite = Object.FindAnyObjectByType<LimiteEscenario>();
        if (limite != null)
        {
            SerializedObject so = new SerializedObject(limite);
            SerializedProperty prop = so.FindProperty("limites");
            if (prop != null)
            {
                prop.boundsValue = new Bounds(new Vector3(40f, 12f, 12.0f), new Vector3(148f, 44f, 112f));
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(limite);
            }
        }
    }

    static void CrearLosaInclinada(string nombre, Transform padre, Vector3 inicio, Vector3 fin, float ancho, float espesor, Material mat)
    {
        float largo = Vector3.Distance(inicio, fin);
        Vector3 dir = (fin - inicio).normalized;
        GameObject losa = CrearCaja(nombre, padre, (inicio + fin) * 0.5f, new Vector3(ancho, espesor, largo), mat);
        losa.transform.localRotation = Quaternion.LookRotation(dir);
    }

    static void CrearBarandalTerraza(string nombre, Transform padre, Vector3 inicio, Vector3 fin)
    {
        GameObject grupo = CrearGrupo(nombre, padre);
        float longitud = Vector3.Distance(inicio, fin);
        Quaternion rot = Quaternion.LookRotation((fin - inicio).normalized);
        int segmentos = Mathf.Max(1, Mathf.RoundToInt(longitud / 2.5f));
        for (int i = 0; i <= segmentos; i++)
        {
            Vector3 p = Vector3.Lerp(inicio, fin, (float)i / segmentos);
            CrearCaja($"{nombre}_Poste_{i}", grupo.transform, new Vector3(p.x, 0.58f, p.z), new Vector3(0.09f, 1.16f, 0.09f), matBarroteTerraza);
        }
        GameObject top = CrearCaja(nombre + "_Pasamanos", grupo.transform,
            new Vector3((inicio.x + fin.x) * 0.5f, 1.12f, (inicio.z + fin.z) * 0.5f),
            new Vector3(0.14f, 0.14f, longitud + 0.1f), matBarroteTerraza);
        top.transform.localRotation = rot;

        float[] ys = { 0.30f, 0.58f, 0.85f };
        for (int b = 0; b < ys.Length; b++)
        {
            GameObject r = CrearCaja($"{nombre}_Barrote_{b + 1}", grupo.transform,
                new Vector3((inicio.x + fin.x) * 0.5f, ys[b], (inicio.z + fin.z) * 0.5f),
                new Vector3(0.04f, 0.04f, longitud + 0.04f), matBarandal);
            r.transform.localRotation = rot;
        }
    }

    static void CrearMuroHorizontal(string nombre, Transform padre, float x1, float x2, float z, Material mat)
    {
        float largo = Mathf.Abs(x2 - x1);
        if (largo < 0.02f) return;
        CrearCaja(nombre, padre, new Vector3((x1 + x2) * 0.5f, AlturaLibre * 0.5f, z), new Vector3(largo + GrosorPared, AlturaLibre, GrosorPared), mat);
    }

    static void CrearMuroVertical(string nombre, Transform padre, float x, float z1, float z2, Material mat)
    {
        float largo = Mathf.Abs(z2 - z1);
        if (largo < 0.02f) return;
        CrearCaja(nombre, padre, new Vector3(x, AlturaLibre * 0.5f, (z1 + z2) * 0.5f), new Vector3(GrosorPared, AlturaLibre, largo + GrosorPared), mat);
    }

    static void CrearMuroHorizontalConPuerta(string nombre, Transform padre, float x1, float x2, float z, float px1, float px2, Material mat, Material marco, Material matHoja, bool abrirNorte, bool estiloFacultadPisos = false, string codigoPlaca = null, int tipoBano = 0)
    {
        GameObject grupo = CrearGrupo(nombre, padre);
        if (px1 > x1 + 0.02f) CrearMuroHorizontal(nombre + "_Izq", grupo.transform, x1, px1, z, mat);
        if (x2 > px2 + 0.02f) CrearMuroHorizontal(nombre + "_Der", grupo.transform, px2, x2, z, mat);

        float ancho = px2 - px1;
        float cx = (px1 + px2) * 0.5f;
        float yInicioDintel = estiloFacultadPisos ? 3.05f : AlturaPuerta;
        float altoDintel = AlturaLibre - yInicioDintel;
        CrearCaja(nombre + "_Dintel", grupo.transform, new Vector3(cx, yInicioDintel + altoDintel * 0.5f, z), new Vector3(ancho, altoDintel, GrosorPared), mat);
        CrearCaja(nombre + "_Marco", grupo.transform, new Vector3(cx, AlturaPuerta - 0.03f, z), new Vector3(ancho, 0.06f, GrosorPared + 0.04f), marco);

        if (matHoja != null)
        {
            GameObject pivote = CrearGrupo(nombre + "_PuertaPivote", grupo.transform, new Vector3(px1 + 0.04f, 0f, z));
            NavMeshModifier modPuerta = pivote.AddComponent<NavMeshModifier>();
            modPuerta.ignoreFromBuild = true;
            modPuerta.applyToChildren = true;

            GameObject hoja = CrearCaja(nombre + "_HojaMadera", pivote.transform,
                new Vector3(ancho * 0.48f, AlturaPuerta * 0.5f, 0f), new Vector3(ancho * 0.94f, AlturaPuerta - 0.06f, 0.05f), matHoja);

            if (estiloFacultadPisos)
            {
                MobiliarioEdificio.AgregarDetallesPuertaFacultad(grupo.transform, hoja.transform, ancho, cx, z, abrirNorte, codigoPlaca);
            }
            else
            {
                CrearCaja(nombre + "_ManijaFront", hoja.transform, new Vector3(0.36f, -0.15f, 0.5f), new Vector3(0.10f, 0.08f, 1.4f), marco);
            }

            // Puerta blanca con señal "BAÑO" y figura de hombre (1) o mujer (2)
            if (tipoBano == 1 || tipoBano == 2)
            {
                MobiliarioEdificio.AplicarEstiloPuertaBano(grupo.transform, hoja.transform, cx, z, abrirNorte, tipoBano == 1);
            }

            float angAbierta = abrirNorte ? -85f : 85f;
            PuertaInteractiva puertaComp = pivote.AddComponent<PuertaInteractiva>();
            SerializedObject soP = new SerializedObject(puertaComp);
            soP.FindProperty("tipo").enumValueIndex = (int)PuertaInteractiva.TipoMovimiento.Giratoria;
            soP.FindProperty("abiertaAlInicio").boolValue = false;
            soP.FindProperty("anguloCerrada").floatValue = 0f;
            soP.FindProperty("anguloAbierta").floatValue = angAbierta;
            soP.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    static void CrearMuroVerticalConPuerta(string nombre, Transform padre, float x, float z1, float z2, float pz1, float pz2, Material mat, Material marco)
    {
        GameObject grupo = CrearGrupo(nombre, padre);
        if (pz1 > z1 + 0.02f) CrearMuroVertical(nombre + "_Sur", grupo.transform, x, z1, pz1, mat);
        if (z2 > pz2 + 0.02f) CrearMuroVertical(nombre + "_Norte", grupo.transform, x, pz2, z2, mat);

        float ancho = pz2 - pz1;
        float cz = (pz1 + pz2) * 0.5f;
        float altoDintel = AlturaLibre - AlturaPuerta;
        CrearCaja(nombre + "_Dintel", grupo.transform, new Vector3(x, AlturaPuerta + altoDintel * 0.5f, cz), new Vector3(GrosorPared, altoDintel, ancho), mat);
        CrearCaja(nombre + "_Marco", grupo.transform, new Vector3(x, AlturaPuerta - 0.03f, cz), new Vector3(GrosorPared + 0.04f, 0.06f, ancho), marco);
    }

    static void CrearMuroHorizontalConVentana(string nombre, Transform padre, float x1, float x2, float z, float vx1, float vx2, Material mat, Material marco, Material vidrio)
    {
        GameObject grupo = CrearGrupo(nombre, padre);
        if (vx1 > x1 + 0.02f) CrearMuroHorizontal(nombre + "_Izq", grupo.transform, x1, vx1, z, mat);
        if (x2 > vx2 + 0.02f) CrearMuroHorizontal(nombre + "_Der", grupo.transform, vx2, x2, z, mat);
        AgregarVentanaHorizontal(nombre, grupo.transform, vx1, vx2, z, mat, marco, vidrio);
    }

    static void CrearMuroHorizontalConDosVentanas(string nombre, Transform padre, float x1, float x2, float z, float v1x1, float v1x2, float v2x1, float v2x2, Material mat, Material marco, Material vidrio)
    {
        GameObject grupo = CrearGrupo(nombre, padre);
        CrearMuroHorizontal(nombre + "_T1", grupo.transform, x1, v1x1, z, mat);
        CrearMuroHorizontal(nombre + "_T2", grupo.transform, v1x2, v2x1, z, mat);
        CrearMuroHorizontal(nombre + "_T3", grupo.transform, v2x2, x2, z, mat);
        AgregarVentanaHorizontal(nombre + "_V1", grupo.transform, v1x1, v1x2, z, mat, marco, vidrio);
        AgregarVentanaHorizontal(nombre + "_V2", grupo.transform, v2x1, v2x2, z, mat, marco, vidrio);
    }

    static void AgregarVentanaHorizontal(string prefijo, Transform padre, float vx1, float vx2, float z, Material mat, Material marco, Material vidrio)
    {
        float ancho = vx2 - vx1;
        float cx = (vx1 + vx2) * 0.5f;
        float altoV = AlturaSupVentana - AlturaAntepecho;
        CrearCaja(prefijo + "_Antep", padre, new Vector3(cx, AlturaAntepecho * 0.5f, z), new Vector3(ancho, AlturaAntepecho, GrosorPared), mat);
        CrearCaja(prefijo + "_Dintel", padre, new Vector3(cx, AlturaSupVentana + (AlturaLibre - AlturaSupVentana) * 0.5f, z), new Vector3(ancho, AlturaLibre - AlturaSupVentana, GrosorPared), mat);
        CrearCaja(prefijo + "_MInf", padre, new Vector3(cx, AlturaAntepecho + 0.03f, z), new Vector3(ancho, 0.06f, GrosorPared + 0.04f), marco);
        CrearCaja(prefijo + "_MSup", padre, new Vector3(cx, AlturaSupVentana - 0.03f, z), new Vector3(ancho, 0.06f, GrosorPared + 0.04f), marco);
        CrearCaja(prefijo + "_Vidrio", padre, new Vector3(cx, AlturaAntepecho + altoV * 0.5f, z), new Vector3(ancho - 0.08f, altoV - 0.08f, 0.04f), vidrio);
    }

    static void CrearMuroVerticalConVentana(string nombre, Transform padre, float x, float z1, float z2, float vz1, float vz2, Material mat, Material marco, Material vidrio)
    {
        GameObject grupo = CrearGrupo(nombre, padre);
        if (vz1 > z1 + 0.02f) CrearMuroVertical(nombre + "_Sur", grupo.transform, x, z1, vz1, mat);
        if (z2 > vz2 + 0.02f) CrearMuroVertical(nombre + "_Norte", grupo.transform, x, vz2, z2, mat);

        float ancho = vz2 - vz1;
        float cz = (vz1 + vz2) * 0.5f;
        float altoV = AlturaSupVentana - AlturaAntepecho;
        CrearCaja(nombre + "_Antep", grupo.transform, new Vector3(x, AlturaAntepecho * 0.5f, cz), new Vector3(GrosorPared, AlturaAntepecho, ancho), mat);
        CrearCaja(nombre + "_Dintel", grupo.transform, new Vector3(x, AlturaSupVentana + (AlturaLibre - AlturaSupVentana) * 0.5f, cz), new Vector3(GrosorPared, AlturaLibre - AlturaSupVentana, ancho), mat);
        CrearCaja(nombre + "_MInf", grupo.transform, new Vector3(x, AlturaAntepecho + 0.03f, cz), new Vector3(GrosorPared + 0.04f, 0.06f, ancho), marco);
        CrearCaja(nombre + "_MSup", grupo.transform, new Vector3(x, AlturaSupVentana - 0.03f, cz), new Vector3(GrosorPared + 0.04f, 0.06f, ancho), marco);
        CrearCaja(nombre + "_Vidrio", grupo.transform, new Vector3(x, AlturaAntepecho + altoV * 0.5f, cz), new Vector3(0.04f, altoV - 0.08f, ancho - 0.08f), vidrio);
    }

    static void CrearPuertaCorredizaVidrio(string nombre, Transform padre, float x, float z1, float z2, float pz1, float pz2, Material mat, Material marco, Material vidrio)
    {
        GameObject grupo = CrearGrupo(nombre, padre);
        if (pz1 > z1 + 0.02f) CrearMuroVertical(nombre + "_Sur", grupo.transform, x, z1, pz1, mat);
        if (z2 > pz2 + 0.02f) CrearMuroVertical(nombre + "_Norte", grupo.transform, x, pz2, z2, mat);

        float ancho = pz2 - pz1;
        float cz = (pz1 + pz2) * 0.5f;
        float altoDintel = AlturaLibre - AlturaPuerta;
        CrearCaja(nombre + "_Dintel", grupo.transform, new Vector3(x, AlturaPuerta + altoDintel * 0.5f, cz), new Vector3(GrosorPared, altoDintel, ancho), mat);
        CrearCaja(nombre + "_Riel", grupo.transform, new Vector3(x, AlturaPuerta - 0.04f, cz), new Vector3(GrosorPared + 0.06f, 0.08f, ancho), marco);

        float hojaAncho = ancho * 0.28f;
        Vector3 posAbiertaS = new Vector3(x - 0.03f, AlturaPuerta * 0.5f, pz1 + hojaAncho * 0.5f);
        Vector3 posCerradaS = new Vector3(x - 0.03f, AlturaPuerta * 0.5f, cz - hojaAncho * 0.5f);
        Vector3 posAbiertaN = new Vector3(x + 0.03f, AlturaPuerta * 0.5f, pz2 - hojaAncho * 0.5f);
        Vector3 posCerradaN = new Vector3(x + 0.03f, AlturaPuerta * 0.5f, cz + hojaAncho * 0.5f);

        GameObject conjunto = CrearGrupo(nombre + "_CorredizaInteractiva", grupo.transform);
        conjunto.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
        conjunto.GetComponent<NavMeshModifier>().applyToChildren = true;

        GameObject h1 = CrearCaja(nombre + "_HojaSur", conjunto.transform, posAbiertaS, new Vector3(0.04f, AlturaPuerta - 0.08f, hojaAncho), vidrio);
        GameObject h2 = CrearCaja(nombre + "_HojaNorte", conjunto.transform, posAbiertaN, new Vector3(0.04f, AlturaPuerta - 0.08f, hojaAncho), vidrio);

        PuertaInteractiva corr = conjunto.AddComponent<PuertaInteractiva>();
        SerializedObject soC = new SerializedObject(corr);
        soC.FindProperty("tipo").enumValueIndex = (int)PuertaInteractiva.TipoMovimiento.Corrediza;
        soC.FindProperty("abiertaAlInicio").boolValue = true;
        soC.FindProperty("hojaPrimaria").objectReferenceValue = h1.transform;
        soC.FindProperty("hojaSecundaria").objectReferenceValue = h2.transform;
        soC.FindProperty("posCerradaA").vector3Value = posCerradaS;
        soC.FindProperty("posAbiertaA").vector3Value = posAbiertaS;
        soC.FindProperty("posCerradaB").vector3Value = posCerradaN;
        soC.FindProperty("posAbiertaB").vector3Value = posAbiertaN;
        soC.ApplyModifiedPropertiesWithoutUndo();
    }

    static void CrearPilarCircular(string nombre, Transform padre, float x, float z, float diametro, float altura, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = nombre;
        go.transform.SetParent(padre, false);
        go.transform.localPosition = new Vector3(x, altura * 0.5f, z);
        go.transform.localScale = new Vector3(diametro, altura * 0.5f, diametro);
        if (mat != null && go.TryGetComponent<Renderer>(out var r)) r.sharedMaterial = mat;
    }

    static void CrearBancaMadera(string nombre, Transform padre, Vector3 pos, Vector3 tam, Material mat)
    {
        GameObject grupo = CrearGrupo(nombre, padre, pos);
        CrearCaja(nombre + "_Asiento", grupo.transform, new Vector3(0f, tam.y - 0.05f, 0f), new Vector3(tam.x, 0.10f, tam.z), mat);
        float xp = tam.x * 0.35f;
        float[] zps = { -tam.z * 0.42f, 0f, tam.z * 0.42f };
        for (int i = 0; i < zps.Length; i++)
        {
            CrearCaja($"{nombre}_PI_{i}", grupo.transform, new Vector3(-xp, (tam.y - 0.10f) * 0.5f, zps[i]), new Vector3(0.12f, tam.y - 0.10f, 0.18f), mat);
            CrearCaja($"{nombre}_PD_{i}", grupo.transform, new Vector3(xp, (tam.y - 0.10f) * 0.5f, zps[i]), new Vector3(0.12f, tam.y - 0.10f, 0.18f), mat);
        }
    }

    static GameObject CrearGrupo(string nombre, Transform padre, Vector3? posLocal = null)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        if (posLocal.HasValue) go.transform.localPosition = posLocal.Value;
        return go;
    }

    static GameObject CrearCaja(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localScale = escala;
        if (mat != null && go.TryGetComponent<Renderer>(out var r)) r.sharedMaterial = mat;
        return go;
    }

    static GameObject InstanciarPrefab(string ruta, string nombre, Transform padre, Vector3 pos, Quaternion rot)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
        if (prefab == null) return null;
        GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre);
        inst.name = nombre;
        inst.transform.localPosition = pos;
        inst.transform.localRotation = rot;
        return inst;
    }

    static Light CrearLuz(string nombre, Transform padre, Vector3 pos, Color color, float intensidad, float rango, bool encendida)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        Light luz = go.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = color;
        luz.intensity = intensidad;
        luz.range = rango;
        luz.enabled = encendida;
        return luz;
    }

    static void CrearEtiqueta(string nombre, Transform padre, string texto, Vector3 pos, float rotY, float tam = 3.8f)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.fontSize = tam;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.15f, 0.15f, 0.18f);
        tmp.rectTransform.sizeDelta = new Vector2(5f, 1.5f);
    }

    static void AsegurarCarpetaMateriales()
    {
        if (!AssetDatabase.IsValidFolder(CarpetaMatEdificio))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materiales"))
                AssetDatabase.CreateFolder("Assets", "Materiales");
            AssetDatabase.CreateFolder("Assets/Materiales", "Edificio");
        }
    }

    static Material ObtenerOCrearMaterial(string nombre, Color color, float metallic = 0f, float smoothness = 0.25f)
    {
        AsegurarCarpetaMateriales();
        string ruta = $"{CarpetaMatEdificio}/{nombre}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        mat = new Material(shader);
        mat.color = color;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        AssetDatabase.CreateAsset(mat, ruta);
        return mat;
    }

    static Material ObtenerOCrearMaterialVidrio(string nombre, Color color)
    {
        AsegurarCarpetaMateriales();
        string ruta = $"{CarpetaMatEdificio}/{nombre}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        mat = new Material(shader);
        mat.color = color;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.9f);
        if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
        if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
        if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)RenderQueue.Transparent;
        AssetDatabase.CreateAsset(mat, ruta);
        return mat;
    }
}
