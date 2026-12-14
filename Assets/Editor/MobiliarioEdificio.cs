using System.IO;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Genera el equipamiento interior realista del edificio:
/// </summary>
public static class MobiliarioEdificio
{
    const string CarpetaMat = "Assets/Materiales/Edificio";

    static Material matMesaBlanca, matSillaAzul, matMetalGris, matCortinaAzul, matCortinaRoja;
    static Material matPizarra, matProyeccion, matPcNegro, matPantallaEncendida, matAluminio, matRojoGabinete, matVidrioClaro;
    static Material matMacBlanco, matPantallaMac;
    static Material matGranito, matEspejo, matCeramicaBlanca, matMetalCromado, matMaderaOscura;
    static Material matAzulDescanso, matGuindoDescanso, matVidrioEsmerilado, matCorcho;
    static Material matBasuraAmarillo, matBasuraVerde;
    static Material matMuralVerde, matMuralAzul, matCasilleroOsc, matPlacaAzulAula, matGalvanizado;

    public static void CargarMateriales()
    {
        matMesaBlanca = ObtenerOCrear("Mat_Mesa_Blanca", new Color(0.94f, 0.93f, 0.89f), 0f, 0.35f);
        matSillaAzul = ObtenerOCrear("Mat_Silla_Azul", new Color(0.08f, 0.32f, 0.78f), 0.05f, 0.5f);
        matMetalGris = ObtenerOCrear("Mat_Metal_Gris", new Color(0.62f, 0.64f, 0.67f), 0.65f, 0.55f);
        matCortinaAzul = ObtenerOCrear("Mat_Cortina_Azul", new Color(0.07f, 0.24f, 0.52f), 0f, 0.1f);
        matCortinaRoja = ObtenerOCrear("Mat_Cortina_Roja", new Color(0.68f, 0.09f, 0.11f), 0f, 0.1f);
        matPizarra = ObtenerOCrear("Mat_Pizarra_Blanca", new Color(0.97f, 0.98f, 0.99f), 0.05f, 0.75f);
        matProyeccion = ObtenerOCrear("Mat_Pantalla_Proyeccion", new Color(0.86f, 0.92f, 0.98f), 0f, 0.25f, new Color(0.18f, 0.28f, 0.42f));
        matPcNegro = ObtenerOCrear("Mat_PC_Negro", new Color(0.11f, 0.12f, 0.14f), 0.2f, 0.4f);
        matPantallaEncendida = ObtenerOCrear("Mat_Pantalla_Lab", new Color(0.10f, 0.48f, 0.82f), 0.1f, 0.65f, new Color(0.08f, 0.32f, 0.60f));
        matAluminio = ObtenerOCrear("Mat_Aluminio", new Color(0.76f, 0.78f, 0.80f), 0.75f, 0.7f);
        matRojoGabinete = ObtenerOCrear("Mat_Gabinete_Incendio", new Color(0.78f, 0.10f, 0.10f), 0.2f, 0.45f);
        matVidrioClaro = ObtenerOCrearVidrio("Mat_Vidrio_Auditorio", new Color(0.70f, 0.86f, 0.94f, 0.32f));
        matMacBlanco = ObtenerOCrear("Mat_iMac_Blanco", new Color(0.95f, 0.96f, 0.97f), 0.15f, 0.65f);
        matPantallaMac = ObtenerOCrear("Mat_iMac_Pantalla", new Color(0.18f, 0.55f, 0.86f), 0.1f, 0.75f, new Color(0.14f, 0.38f, 0.68f));

        matGranito = ObtenerOCrearGranito();
        matEspejo = ObtenerOCrear("Mat_Espejo_Bano", new Color(0.82f, 0.88f, 0.92f), 0.92f, 0.96f);
        matCeramicaBlanca = ObtenerOCrear("Mat_Ceramica_Blanca", new Color(0.96f, 0.96f, 0.97f), 0.05f, 0.78f);
        matMetalCromado = ObtenerOCrear("Mat_Metal_Cromado", new Color(0.80f, 0.82f, 0.85f), 0.88f, 0.85f);
        matMaderaOscura = ObtenerOCrear("Mat_Madera_BancaDescanso", new Color(0.44f, 0.24f, 0.12f), 0.05f, 0.45f);
        matAzulDescanso = ObtenerOCrear("Mat_Pared_AzulDescanso", new Color(0.02f, 0.44f, 0.76f), 0f, 0.22f);
        matGuindoDescanso = ObtenerOCrear("Mat_Pared_Guindo", new Color(0.62f, 0.14f, 0.24f), 0f, 0.22f);
        matVidrioEsmerilado = ObtenerOCrearVidrio("Mat_Vidrio_Esmerilado", new Color(0.56f, 0.78f, 0.76f, 0.72f));
        matCorcho = ObtenerOCrear("Mat_Corcho_Terraza", new Color(0.64f, 0.48f, 0.30f), 0f, 0.12f);
        matBasuraAmarillo = ObtenerOCrear("Mat_Basura_Amarillo", new Color(0.92f, 0.76f, 0.12f), 0f, 0.35f);
        matBasuraVerde = ObtenerOCrear("Mat_Basura_Verde", new Color(0.10f, 0.54f, 0.26f), 0f, 0.35f);
        matMuralVerde = ObtenerOCrearMuralCircuito("Mat_Mural_CircuitoVerde", "Tex_Mural_Verde.png", new Color(0.28f, 0.85f, 0.25f));
        matMuralAzul = ObtenerOCrearMuralCircuito("Mat_Mural_CircuitoAzul", "Tex_Mural_Azul.png", new Color(0.12f, 0.58f, 0.92f));
        matCasilleroOsc = ObtenerOCrear("Mat_Casillero_Oscuro", new Color(0.22f, 0.27f, 0.32f), 0.35f, 0.4f);
        matPlacaAzulAula = ObtenerOCrear("Mat_Placa_AzulAula", new Color(0.08f, 0.36f, 0.72f), 0f, 0.35f);
        matGalvanizado = ObtenerOCrear("Mat_Metal_Galvanizado", new Color(0.72f, 0.74f, 0.76f), 0.72f, 0.55f);
    }

    static Material ObtenerOCrearMuralCircuito(string nombreMat, string nombreTex, Color colorLinea)
    {
        string rutaTex = $"{CarpetaMat}/{nombreTex}";
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(rutaTex);
        if (tex == null)
        {
            if (!AssetDatabase.IsValidFolder(CarpetaMat))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Materiales")) AssetDatabase.CreateFolder("Assets", "Materiales");
                AssetDatabase.CreateFolder("Assets/Materiales", "Edificio");
            }
            int w = 128, h = 128;
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, true);
            Color fondo = new Color(0.09f, 0.12f, 0.15f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool traza = ((x % 16 == 4 || x % 16 == 5) && (y > 20 && y < 110))
                              || ((y % 24 == 10 || y % 24 == 11) && ((x / 16) % 2 == 0))
                              || ((Mathf.Abs((x % 32) - (y % 32)) <= 1) && (x % 32 > 8 && x % 32 < 24));
                    t.SetPixel(x, y, traza ? colorLinea : fondo);
                }
            }
            t.Apply();
            File.WriteAllBytes(rutaTex, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(rutaTex);
            tex = AssetDatabase.LoadAssetAtPath<Texture2D>(rutaTex);
        }

        string rutaMat = $"{CarpetaMat}/{nombreMat}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(rutaMat);
        if (mat == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(sh);
            AssetDatabase.CreateAsset(mat, rutaMat);
        }
        if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material ObtenerOCrearGranito()
    {
        string rutaTex = $"{CarpetaMat}/Tex_Granito_Meson.png";
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(rutaTex);
        if (tex == null)
        {
            if (!AssetDatabase.IsValidFolder(CarpetaMat))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Materiales")) AssetDatabase.CreateFolder("Assets", "Materiales");
                AssetDatabase.CreateFolder("Assets/Materiales", "Edificio");
            }
            int w = 128, h = 128;
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, true);
            var rnd = new System.Random(42);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float v = (float)rnd.NextDouble();
                    Color c = v < 0.25f ? new Color(0.18f, 0.19f, 0.20f)
                            : v < 0.65f ? new Color(0.52f, 0.52f, 0.50f)
                            : new Color(0.80f, 0.80f, 0.78f);
                    t.SetPixel(x, y, c);
                }
            }
            t.Apply();
            File.WriteAllBytes(rutaTex, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(rutaTex);
            tex = AssetDatabase.LoadAssetAtPath<Texture2D>(rutaTex);
        }

        string rutaMat = $"{CarpetaMat}/Mat_Granito_Meson.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(rutaMat);
        if (mat == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(sh);
            AssetDatabase.CreateAsset(mat, rutaMat);
        }
        if (mat.HasProperty("_BaseMap")) { mat.SetTexture("_BaseMap", tex); mat.SetTextureScale("_BaseMap", new Vector2(4f, 1f)); }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.72f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // =========================================================================
    // 1. AULAS DE PISOS 2 Y 3 (FOTOS 1 Y 2)
    //    Frente (pizarra + proyector) en el extremo opuesto a la puerta;
    //    las filas de pupitres terminan ANTES de la zona de la puerta.
    // =========================================================================
    public static void EquiparAula(Transform padre, string nombre, float xMin, float xMax, float zMin, float zMax, bool ventanaAlNorte, bool frenteEnXMin = true)
    {
        CargarMateriales();
        GameObject grupo = CrearGrupo($"Equip_{nombre}", padre);

        float anchoX = xMax - xMin;
        float fondoZ = zMax - zMin;
        float zCentro = (zMin + zMax) * 0.5f;

        // Frente del aula (pizarra + proyector) en xMin o xMax según dónde esté la puerta
        float xParedFrente = frenteEnXMin ? xMin + 0.16f : xMax - 0.16f;
        ConstruirFrenteClase(grupo.transform, xParedFrente, zCentro, fondoZ, frenteEnXMin);

        // Cortinas azules sobre la pared de ventana (Norte o Sur)
        float zCortina = ventanaAlNorte ? zMax - 0.18f : zMin + 0.18f;
        CrearCortina(grupo.transform, "Cortinas_Azules", new Vector3((xMin + xMax) * 0.5f, 1.80f, zCortina), anchoX - 1.4f, 2.30f, true, matCortinaAzul);

        // Ventilador de techo en el centro del aula
        CrearVentiladorTecho(grupo.transform, new Vector3((xMin + xMax) * 0.5f, 3.25f, zCentro));

        // Escritorio del docente cerca del frente, en el lado de las ventanas
        float zDocente = ventanaAlNorte ? zMax - 1.5f : zMin + 1.5f;
        float xDocente = frenteEnXMin ? xMin + 1.45f : xMax - 1.45f;
        float rotDocente = frenteEnXMin ? 90f : -90f;
        CrearPupitreConSilla(grupo.transform, "Escritorio_Docente", new Vector3(xDocente, 0f, zDocente), rotDocente, 1.25f, 0.65f);

        // Dejar libre la zona de entrada antes de la puerta (~2.45m desde la pared trasera)
        // y margen libre junto a la pared del pasillo donde abre la puerta
        float dirDesdeFrente = frenteEnXMin ? 1f : -1f;
        float xInicioFilas = frenteEnXMin ? xMin + 2.15f : xMax - 2.15f;
        float xFinFilas = frenteEnXMin ? xMax - 2.45f : xMin + 2.45f;
        float largoZonaPupitres = Mathf.Abs(xFinFilas - xInicioFilas);

        // Aulas largas (>= 10.5m) tenían 6-8 filas -> se quita 1 fila (5-6); aula corta (~8m) baja 1 fila (min 2)
        int filas = anchoX >= 10.2f
            ? Mathf.Max(6, Mathf.FloorToInt(largoZonaPupitres / 1.12f) + 1)
            : Mathf.Clamp(Mathf.FloorToInt(largoZonaPupitres / 1.25f) + 1, 2, 4);
        filas = Mathf.Clamp(filas - 1, 2, 7);
        float pasoX = filas > 1 ? largoZonaPupitres / (filas - 1) : 0f;

        // Margen mayor en el lado de la puerta (zMin si ventanaAlNorte, zMax si !ventanaAlNorte)
        float zStart = ventanaAlNorte ? zMin + 1.35f : zMin + 0.95f;
        float zEnd = ventanaAlNorte ? zMax - 0.95f : zMax - 1.35f;
        int columnas = Mathf.Clamp(Mathf.FloorToInt((zEnd - zStart) / 1.15f) + 1, 3, 5);
        float pasoZ = columnas > 1 ? (zEnd - zStart) / (columnas - 1) : 0f;
        float rotPupitre = frenteEnXMin ? -90f : 90f;

        for (int f = 0; f < filas; f++)
        {
            float px = xInicioFilas + dirDesdeFrente * (f * pasoX);
            for (int c = 0; c < columnas; c++)
            {
                if (columnas == 5 && c == 2) continue; // pasillo central
                float pz = zStart + c * pasoZ;
                CrearPupitreConSilla(grupo.transform, $"Pupitre_{f}_{c}", new Vector3(px, 0f, pz), rotPupitre, 0.82f, 0.48f);
            }
        }
    }

    // =========================================================================
    // 2. LABORATORIOS DEL 4TO PISO
    //    Mesas pegadas hasta la pared de ambos lados (zMin y zMax), pasillo central
    //    para caminar por en medio, 6 filas en labs grandes y espacio libre antes de la puerta.
    // =========================================================================
    public static void EquiparLaboratorio(Transform padre, string nombre, float xMin, float xMax, float zMin, float zMax, bool ventanaAlNorte, bool frenteEnXMin = true, bool esMac = false)
    {
        CargarMateriales();
        GameObject grupo = CrearGrupo($"Equip_{nombre}", padre);

        float anchoX = xMax - xMin;
        float fondoZ = zMax - zMin;
        float zCentro = (zMin + zMax) * 0.5f;

        // Frente con pizarra blanca + proyector en el lado opuesto a la puerta
        float xParedFrente = frenteEnXMin ? xMin + 0.16f : xMax - 0.16f;
        ConstruirFrenteClase(grupo.transform, xParedFrente, zCentro, fondoZ, frenteEnXMin);

        // Cortinas azules sobre la ventana
        float zCortina = ventanaAlNorte ? zMax - 0.18f : zMin + 0.18f;
        CrearCortina(grupo.transform, "Cortinas_Lab", new Vector3((xMin + xMax) * 0.5f, 1.80f, zCortina), anchoX - 1.4f, 2.30f, true, matCortinaAzul);

        // Filas de mesas partidas por un pasillo central (Z) y con margen amplio antes de la puerta (X) para no chocar
        float dirDesdeFrente = frenteEnXMin ? 1f : -1f;
        float xInicio = frenteEnXMin ? xMin + 2.05f : xMax - 2.05f;
        float margenPuerta = anchoX >= 10.2f ? 3.65f : 3.15f;
        float xFin = frenteEnXMin ? xMax - margenPuerta : xMin + margenPuerta;
        float largoZona = Mathf.Abs(xFin - xInicio);

        // Laboratorios: se quita la última fila para que nunca choque con la puerta (4 filas en labs largos, 2 en el corto)
        int numFilas = anchoX >= 10.2f ? 4 : 2;
        float pasoX = numFilas > 1 ? largoZona / (numFilas - 1) : 0f;

        // Mesas pegadas hasta las paredes de ambos lados (zMin y zMax), con pasillo central de 1.50m
        float zParedSur = zMin + 0.08f;
        float zParedNorte = zMax - 0.08f;
        float anchoPasilloCentral = 1.50f;

        float largoMesaSur = Mathf.Max(1.8f, (zCentro - anchoPasilloCentral * 0.5f) - zParedSur);
        float zCentroSur = zParedSur + largoMesaSur * 0.5f;

        float largoMesaNorte = Mathf.Max(1.8f, zParedNorte - (zCentro + anchoPasilloCentral * 0.5f));
        float zCentroNorte = zCentro + anchoPasilloCentral * 0.5f + largoMesaNorte * 0.5f;

        float rotFila = frenteEnXMin ? 0f : 180f;

        for (int f = 0; f < numFilas; f++)
        {
            float px = xInicio + dirDesdeFrente * (f * pasoX);
            CrearMediaMesaLab(grupo.transform, $"Fila_Lab_{f + 1}_Izq", px, zCentroSur, largoMesaSur, rotFila, esMac);
            CrearMediaMesaLab(grupo.transform, $"Fila_Lab_{f + 1}_Der", px, zCentroNorte, largoMesaNorte, rotFila, esMac);
        }
    }

    static void CrearMediaMesaLab(Transform padre, string nombre, float x, float zCentro, float largoMesa, float rotY, bool esMac)
    {
        GameObject filaObj = CrearGrupo(nombre, padre, new Vector3(x, 0f, zCentro));
        filaObj.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

        CrearCaja("Mesa_Larga", filaObj.transform, new Vector3(0f, 0.74f, 0f), new Vector3(0.68f, 0.05f, largoMesa), matMesaBlanca, true);
        if (esMac)
        {
            // Filo azul característico del borde de mesa del laboratorio Mac (foto)
            CrearCaja("Borde_Azul_Frontal", filaObj.transform, new Vector3(0.34f, 0.74f, 0f), new Vector3(0.018f, 0.052f, largoMesa), matSillaAzul, false);
        }
        CrearCaja("Pata_1", filaObj.transform, new Vector3(0f, 0.36f, -largoMesa * 0.44f), new Vector3(0.58f, 0.72f, 0.06f), matMetalGris, false);
        CrearCaja("Pata_2", filaObj.transform, new Vector3(0f, 0.36f, largoMesa * 0.44f), new Vector3(0.58f, 0.72f, 0.06f), matMetalGris, false);

        int pcs = Mathf.Clamp(Mathf.FloorToInt(largoMesa / 1.05f), 2, 3);
        float zStart = -largoMesa * 0.32f;
        float zEnd = largoMesa * 0.32f;
        float zStep = pcs > 1 ? (zEnd - zStart) / (pcs - 1) : 0f;

        for (int p = 0; p < pcs; p++)
        {
            float pz = pcs == 1 ? 0f : zStart + p * zStep;
            if (esMac)
                CrearEstacionMac(filaObj.transform, $"iMac_{p + 1}", new Vector3(0f, 0.765f, pz));
            else
                CrearEstacionPC(filaObj.transform, $"PC_{p + 1}", new Vector3(0f, 0.765f, pz));

            CrearSillaSimple(filaObj.transform, $"Silla_Lab_{p + 1}", new Vector3(0.56f, 0f, pz), -90f);
        }
    }

    // =========================================================================
    // 2B. ENTRADA VIDRIADA DEL 1ER PISO HACIA LA TERRAZA / AZOTEA (FOTO 8)
    //     4 hojas de vidrio con marcos aluminio, tragaluz superior, puertas laterales
    //     esmeriladas celeste-verdoso (CPD y UAGD) con escudos y cartelera de corcho.
    // =========================================================================
    public static void ConstruirEntradaTerrazaVidrio(Transform padreEstructura, Transform padreMobiliario)
    {
        CargarMateriales();
        GameObject est = CrearGrupo("Entrada_Terraza_Vidrio", padreEstructura);
        GameObject mob = CrearGrupo("Entrada_Terraza_Detalles", padreMobiliario);

        float x = 19.0f;
        float zMin = 7.4f;
        float zMax = 11.4f; // 4.0 m de ancho de pasillo
        float mod = 1.0f;   // 4 hojas de 1.0 m

        // Travesaños horizontales de aluminio (a 2.35 m y 3.45 m) y poste central vertical
        CrearCaja("EntTer_MarcoMedio", est.transform, new Vector3(x, 2.35f, 9.4f), new Vector3(0.12f, 0.08f, 4.0f), matAluminio, false);
        CrearCaja("EntTer_MarcoSup", est.transform, new Vector3(x, 3.45f, 9.4f), new Vector3(0.12f, 0.08f, 4.0f), matAluminio, false);
        CrearCaja("EntTer_Tragaluz", est.transform, new Vector3(x, 2.90f, 9.4f), new Vector3(0.04f, 1.02f, 3.9f), matVidrioClaro, false);

        for (int i = 0; i < 4; i++)
        {
            float zm = zMin + i * mod;
            CrearCaja($"EntTer_Perfil_{i}", est.transform, new Vector3(x, 1.75f, zm), new Vector3(0.12f, 3.5f, 0.07f), matAluminio, false);

            if (i == 1)
            {
                // Hoja central sur abrible/cerrable hacia la terraza (-X)
                GameObject piv = CrearGrupo("EntTer_Puerta_Izq", est.transform, new Vector3(x, 0f, zm + 0.03f));
                CrearCaja("Hoja", piv.transform, new Vector3(0f, 1.17f, mod * 0.48f), new Vector3(0.05f, 2.32f, mod - 0.08f), matVidrioClaro, true);
                CrearCaja("Marco_Ext", piv.transform, new Vector3(0f, 1.17f, mod * 0.94f), new Vector3(0.08f, 2.32f, 0.06f), matAluminio, false);
                CrearCaja("Marco_Sup", piv.transform, new Vector3(0f, 2.30f, mod * 0.48f), new Vector3(0.08f, 0.06f, mod - 0.04f), matAluminio, false);
                CrearCaja("Marco_Inf", piv.transform, new Vector3(0f, 0.05f, mod * 0.48f), new Vector3(0.08f, 0.08f, mod - 0.04f), matAluminio, false);
                CrearCaja("Manija", piv.transform, new Vector3(0.05f, 1.08f, mod * 0.85f), new Vector3(0.05f, 0.36f, 0.03f), matPcNegro, false);
                ConfigurarPuertaGiratoria(piv, 0f, 75f, true);
            }
            else if (i == 2)
            {
                // Hoja central norte abrible/cerrable hacia la terraza (-X)
                GameObject piv = CrearGrupo("EntTer_Puerta_Der", est.transform, new Vector3(x, 0f, zm + mod - 0.03f));
                CrearCaja("Hoja", piv.transform, new Vector3(0f, 1.17f, -mod * 0.48f), new Vector3(0.05f, 2.32f, mod - 0.08f), matVidrioClaro, true);
                CrearCaja("Marco_Ext", piv.transform, new Vector3(0f, 1.17f, -mod * 0.94f), new Vector3(0.08f, 2.32f, 0.06f), matAluminio, false);
                CrearCaja("Marco_Sup", piv.transform, new Vector3(0f, 2.30f, -mod * 0.48f), new Vector3(0.08f, 0.06f, mod - 0.04f), matAluminio, false);
                CrearCaja("Marco_Inf", piv.transform, new Vector3(0f, 0.05f, -mod * 0.48f), new Vector3(0.08f, 0.08f, mod - 0.04f), matAluminio, false);
                CrearCaja("Manija", piv.transform, new Vector3(0.05f, 1.08f, -mod * 0.85f), new Vector3(0.05f, 0.36f, 0.03f), matPcNegro, false);
                ConfigurarPuertaGiratoria(piv, 0f, -75f, true);
            }
            else
            {
                // Hojas laterales fijas con marco perimetral de aluminio (Foto 8)
                CrearCaja($"EntTer_Vidrio_{i}", est.transform, new Vector3(x, 1.17f, zm + mod * 0.5f), new Vector3(0.05f, 2.32f, mod - 0.08f), matVidrioClaro, true);
                CrearCaja($"EntTer_Inf_{i}", est.transform, new Vector3(x, 0.05f, zm + mod * 0.5f), new Vector3(0.08f, 0.08f, mod), matAluminio, false);
            }
        }
        CrearCaja("EntTer_Perfil_Final", est.transform, new Vector3(x, 1.75f, zMax), new Vector3(0.12f, 3.5f, 0.07f), matAluminio, false);

        // Pared izquierda (Sur Z=7.52): mampara de vidrio esmerilado celeste-verdoso CPD + cartelera de corcho (Foto 8)
        CrearCaja("VidrioEsm_Izq_CPD", mob.transform, new Vector3(20.4f, 1.18f, 7.53f), new Vector3(2.4f, 2.34f, 0.05f), matVidrioEsmerilado, false);
        CrearCaja("Manija_CPD", mob.transform, new Vector3(21.1f, 1.08f, 7.58f), new Vector3(0.04f, 0.42f, 0.06f), matPcNegro, false);
        CrearCaja("Escudo_CPD_1", mob.transform, new Vector3(19.9f, 1.32f, 7.57f), new Vector3(0.45f, 0.52f, 0.02f), matSillaAzul, false);
        CrearEtiqueta("Label_CPD", mob.transform, "CPD", new Vector3(21.2f, 2.58f, 7.55f), 180f, 1.5f, new Color(0.14f, 0.42f, 0.72f));

        // Cartelera grande de corcho con afiches a la izquierda (Foto 8)
        CrearCaja("Cartelera_Corcho_Terraza", mob.transform, new Vector3(22.4f, 1.55f, 7.54f), new Vector3(1.35f, 1.55f, 0.06f), matCorcho, false);
        CrearCaja("Afiche_Corcho_1", mob.transform, new Vector3(22.15f, 1.80f, 7.58f), new Vector3(0.32f, 0.42f, 0.01f), matMesaBlanca, false);
        CrearCaja("Afiche_Corcho_2", mob.transform, new Vector3(22.65f, 1.45f, 7.58f), new Vector3(0.36f, 0.46f, 0.01f), matMesaBlanca, false);
        CrearCaja("Afiche_Corcho_3", mob.transform, new Vector3(22.25f, 1.15f, 7.58f), new Vector3(0.34f, 0.38f, 0.01f), matMesaBlanca, false);

        // Pared derecha (Norte Z=11.27): mampara de vidrio esmerilado UAGD + escudos + cartel azul (Foto 8)
        CrearCaja("VidrioEsm_Der_UAGD", mob.transform, new Vector3(20.6f, 1.18f, 11.27f), new Vector3(2.8f, 2.34f, 0.05f), matVidrioEsmerilado, false);
        CrearCaja("Manija_UAGD", mob.transform, new Vector3(21.3f, 1.08f, 11.22f), new Vector3(0.04f, 0.42f, 0.06f), matPcNegro, false);
        CrearCaja("Escudo_UAGD_1", mob.transform, new Vector3(20.0f, 1.32f, 11.23f), new Vector3(0.45f, 0.52f, 0.02f), matSillaAzul, false);
        CrearCaja("Escudo_UAGD_2", mob.transform, new Vector3(20.8f, 1.32f, 11.23f), new Vector3(0.45f, 0.52f, 0.02f), matSillaAzul, false);
        CrearCaja("Afiche_Dedtef", mob.transform, new Vector3(21.6f, 1.98f, 11.23f), new Vector3(0.42f, 0.34f, 0.02f), matSillaAzul, false);
        CrearEtiqueta("Label_UAGD", mob.transform, "UAGD", new Vector3(21.5f, 2.58f, 11.25f), 0f, 1.5f, new Color(0.14f, 0.42f, 0.72f));

        // Basurero amarillo (izq) y basurero verde (der) afuera en la terraza frente al vidrio (Foto 8)
        CrearCaja("Basurero_Terraza_Amarillo", mob.transform, new Vector3(17.6f, 0.42f, 8.1f), new Vector3(0.45f, 0.84f, 0.45f), matBasuraAmarillo, true);
        CrearCaja("Basurero_Terraza_Verde", mob.transform, new Vector3(17.6f, 0.42f, 10.7f), new Vector3(0.45f, 0.84f, 0.45f), matBasuraVerde, true);
    }

    // =========================================================================
    // 2C. BAÑOS COMPLETOS
    //     Hombres: mesón de granito con lavamanos/espejos + 2 urinarios al fondo.
    //     Mujeres: sin urinarios, mesón de granito + espejos hasta el final de la pared.
    //     En ambos: 4 cubículos con puertas de aluminio e inodoros, bebedero y puerta de limpieza.
    // =========================================================================
    public static void EquiparBano(Transform padre, string nombre, float xMin, float xMax, float zMin, float zMax, bool entradaAlSur, bool esHombres)
    {
        CargarMateriales();
        GameObject g = CrearGrupo($"Equip_{nombre}", padre);

        float fondoZ = zMax - zMin;
        float zEntrada = entradaAlSur ? zMin : zMax;
        float zFondo = entradaAlSur ? zMax : zMin;
        float dirAdentro = entradaAlSur ? 1f : -1f;

        // 1. Entrada del baño (Foto 1): bebedero metálico y puerta de limpieza con persianas de aluminio
        float zVest = zEntrada + dirAdentro * 0.45f;
        CrearBebedero(g.transform, "Bebedero_Bano", new Vector3(xMax - 0.55f, 0f, zVest));
        CrearArmarioLimpieza(g.transform, "Armario_Limpieza", new Vector3(xMin + 0.55f, 0f, zEntrada + dirAdentro * 0.14f), entradaAlSur ? 0f : 180f);

        // 2. Mesón largo de granito + lavamanos + espejos en pared Oeste (X = xMin + 0.35, Foto 2)
        float zInicioMeson = zEntrada + dirAdentro * 1.45f;
        // En Hombres deja 1.65m al fondo para los 2 urinarios; en Mujeres llega hasta el final de la pared!
        float zFinMeson = esHombres ? (zFondo - dirAdentro * 1.75f) : (zFondo - dirAdentro * 0.18f);
        float largoMeson = Mathf.Abs(zFinMeson - zInicioMeson);
        float zCentroMeson = (zInicioMeson + zFinMeson) * 0.5f;

        CrearCaja("Meson_Granito", g.transform, new Vector3(xMin + 0.38f, 0.84f, zCentroMeson), new Vector3(0.62f, 0.08f, largoMeson), matGranito, true);

        int numLavamanos = esHombres ? Mathf.Clamp(Mathf.FloorToInt(largoMeson / 1.35f), 3, 4)
                                     : Mathf.Clamp(Mathf.FloorToInt(largoMeson / 1.30f), 4, 5);
        for (int i = 0; i < numLavamanos; i++)
        {
            float t = (i + 0.5f) / numLavamanos;
            float zl = Mathf.Lerp(zInicioMeson, zFinMeson, t);
            // Lavamanos ovalado blanco + grifo metálico + soporte/tubo debajo
            CrearCaja($"Lavamanos_{i + 1}", g.transform, new Vector3(xMin + 0.38f, 0.885f, zl), new Vector3(0.36f, 0.03f, 0.46f), matCeramicaBlanca, false);
            CrearCaja($"Grifo_{i + 1}", g.transform, new Vector3(xMin + 0.18f, 0.96f, zl), new Vector3(0.14f, 0.14f, 0.04f), matMetalCromado, false);
            CrearCaja($"Soporte_{i + 1}", g.transform, new Vector3(xMin + 0.32f, 0.68f, zl), new Vector3(0.44f, 0.06f, 0.05f), matAluminio, false);
            // Espejo rectangular con marco de aluminio encima del lavamanos
            CrearCaja($"Espejo_Marco_{i + 1}", g.transform, new Vector3(xMin + 0.13f, 1.58f, zl), new Vector3(0.03f, 0.96f, 0.72f), matAluminio, false);
            CrearCaja($"Espejo_{i + 1}", g.transform, new Vector3(xMin + 0.15f, 1.58f, zl), new Vector3(0.02f, 0.90f, 0.66f), matEspejo, false);
        }

        // Urinarios blancos al fondo SOLO en baño de hombres
        if (esHombres)
        {
            for (int u = 0; u < 2; u++)
            {
                float zu = zFondo - dirAdentro * (0.48f + u * 0.68f);
                CrearCaja($"Urinario_Cuerpo_{u + 1}", g.transform, new Vector3(xMin + 0.28f, 0.86f, zu), new Vector3(0.32f, 0.68f, 0.36f), matCeramicaBlanca, true);
                CrearCaja($"Urinario_Valvula_{u + 1}", g.transform, new Vector3(xMin + 0.16f, 1.32f, zu), new Vector3(0.08f, 0.10f, 0.08f), matMetalCromado, false);
            }
        }

        // 3. Cubículos con puertas de aluminio e inodoros en pared Este (X = xMax - 0.15)
        float zInicioCub = zEntrada + dirAdentro * 1.45f;
        float zFinCub = zFondo - dirAdentro * 0.25f;
        float largoCubs = Mathf.Abs(zFinCub - zInicioCub);
        int numCubiculos = Mathf.Clamp(Mathf.FloorToInt(largoCubs / 1.35f), 3, 4);
        float pasoCub = largoCubs / numCubiculos;
        float profCub = 1.55f;
        float xFrenteCub = xMax - profCub;

        for (int c = 0; c < numCubiculos; c++)
        {
            float zA = zInicioCub + dirAdentro * (c * pasoCub);
            float zB = zInicioCub + dirAdentro * ((c + 1) * pasoCub);
            float zC = (zA + zB) * 0.5f;

            // División lateral blanca elevada 15cm del suelo 
            CrearCaja($"Cubiculo_Div_{c + 1}", g.transform, new Vector3(xMax - profCub * 0.5f, 1.15f, zA), new Vector3(profCub, 2.02f, 0.06f), matCeramicaBlanca, true);
            // Pilastra frontal de aluminio + puerta de cubículo blanca con travesaño plateado
            CrearCaja($"Cubiculo_Poste_{c + 1}", g.transform, new Vector3(xFrenteCub, 1.08f, zA), new Vector3(0.08f, 2.16f, 0.08f), matAluminio, false);

            float anchoPuerta = pasoCub - 0.24f;
            GameObject piv = CrearGrupo($"Cubiculo_Puerta_{c + 1}", g.transform, new Vector3(xFrenteCub, 0f, zA + dirAdentro * 0.12f));
            CrearCaja("Hoja_Blanca", piv.transform, new Vector3(0f, 1.12f, dirAdentro * anchoPuerta * 0.5f), new Vector3(0.04f, 1.94f, anchoPuerta), matCeramicaBlanca, true);
            CrearCaja("Travesano_Alum", piv.transform, new Vector3(-0.025f, 1.12f, dirAdentro * anchoPuerta * 0.5f), new Vector3(0.02f, 0.07f, anchoPuerta), matAluminio, false);
            ConfigurarPuertaGiratoria(piv, 0f, entradaAlSur ? -75f : 75f, c == 0);

            // Inodoro blanco + pulsador cromado en la pared trasera 
            CrearInodoro(g.transform, $"Inodoro_{c + 1}", new Vector3(xMax - 0.45f, 0f, zC));
        }
        // Dintel superior común de aluminio sobre las cabinas
        CrearCaja("Cubiculos_Dintel", g.transform, new Vector3(xFrenteCub, 2.18f, (zInicioCub + zFinCub) * 0.5f), new Vector3(0.09f, 0.08f, largoCubs), matAluminio, false);
    }

    static void CrearInodoro(Transform padre, string nombre, Vector3 pos)
    {
        GameObject ino = CrearGrupo(nombre, padre, pos);
        CrearCaja("Base", ino.transform, new Vector3(0.06f, 0.18f, 0f), new Vector3(0.32f, 0.36f, 0.28f), matCeramicaBlanca, true);
        CrearCaja("Taza", ino.transform, new Vector3(-0.04f, 0.38f, 0f), new Vector3(0.46f, 0.12f, 0.38f), matCeramicaBlanca, false);
        CrearCaja("Tapa_Abierta", ino.transform, new Vector3(0.18f, 0.64f, 0f), new Vector3(0.05f, 0.42f, 0.36f), matCeramicaBlanca, false);
        // Pulsador cromado de descarga en la pared 
        CrearCaja("Pulsador_Descarga", ino.transform, new Vector3(0.30f, 0.96f, 0f), new Vector3(0.03f, 0.12f, 0.14f), matMetalCromado, false);
    }

    static void CrearBebedero(Transform padre, string nombre, Vector3 pos)
    {
        GameObject b = CrearGrupo(nombre, padre, pos);
        CrearCaja("Cuerpo_Acero", b.transform, new Vector3(0f, 0.52f, 0f), new Vector3(0.40f, 1.04f, 0.40f), matAluminio, true);
        CrearCaja("Pileta", b.transform, new Vector3(0f, 1.05f, 0f), new Vector3(0.36f, 0.04f, 0.36f), matCeramicaBlanca, false);
        CrearCaja("Grifo_Agua", b.transform, new Vector3(0.08f, 1.16f, 0f), new Vector3(0.04f, 0.18f, 0.04f), matMetalCromado, false);
    }

    static void CrearArmarioLimpieza(Transform padre, string nombre, Vector3 pos, float rotY)
    {
        GameObject a = CrearGrupo(nombre, padre, pos);
        a.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        CrearCaja("Marco_Limpieza", a.transform, new Vector3(0f, 1.15f, 0f), new Vector3(1.10f, 2.30f, 0.08f), matAluminio, false);
        for (int i = 0; i < 12; i++)
        {
            float y = 0.18f + i * 0.175f;
            CrearCaja($"Persiana_{i}", a.transform, new Vector3(0f, y, 0.03f), new Vector3(1.02f, 0.06f, 0.04f), matMetalGris, false);
        }
    }

    // =========================================================================
    // 2D. ZONA DE DESCANSO JUNTO AL BAÑO — SOLO PISOS 1 Y 2 
    //     Pared azul intensa, antepecho guindo, barra larga de estudio con banca,
    //     bancas dobles de listones de madera oscura, gabinete rojo y basurero rojo.
    // =========================================================================
    public static void ConstruirZonaDescansoPiso(Transform padreEstructura, Transform padreMobiliario, float xMin, float xMax, float zMin, float zMax)
    {
        CargarMateriales();
        GameObject g = CrearGrupo("Zona_Descanso_Piso", padreMobiliario);

        float zCentro = (zMin + zMax) * 0.5f;
        float largoZ = zMax - zMin;

        // Revestimiento AZUL intenso en la pared Este hacia el baño (X = xMax - 0.12,)
        CrearCaja("Pared_Azul_Descanso", g.transform, new Vector3(xMax - 0.13f, 1.75f, zCentro), new Vector3(0.04f, 3.50f, largoZ - 0.1f), matAzulDescanso, false);

        // Antepecho y columna ROJO GUINDO bajo las ventanas Norte (Z = zMax - 0.13)
        CrearCaja("Antepecho_Guindo_Norte", g.transform, new Vector3((xMin + xMax) * 0.5f, 0.52f, zMax - 0.13f), new Vector3(xMax - xMin - 0.1f, 1.05f, 0.05f), matGuindoDescanso, false);
        CrearCaja("Columna_Guindo_Norte", g.transform, new Vector3((xMin + xMax) * 0.5f, 1.75f, zMax - 0.14f), new Vector3(0.45f, 3.50f, 0.08f), matGuindoDescanso, false);

        // Barra larga de estudio pegada a la pared azul + banca larga delante 
        float largoBarra = largoZ - 1.4f;
        CrearCaja("Barra_Estudio_Tablero", g.transform, new Vector3(xMax - 0.52f, 0.78f, zCentro), new Vector3(0.68f, 0.06f, largoBarra), matMetalGris, true);
        for (int i = 0; i < 4; i++)
        {
            float zp = Mathf.Lerp(zMin + 0.9f, zMax - 0.9f, i / 3f);
            CrearCaja($"Barra_Pata_{i}", g.transform, new Vector3(xMax - 0.52f, 0.39f, zp), new Vector3(0.62f, 0.78f, 0.06f), matAluminio, false);
        }
        CrearBancaListonesMadera("Banca_Barra_Azul", g.transform, new Vector3(xMax - 1.25f, 0f, zCentro), 0.42f, largoBarra);

        // 2 Bancas dobles largas de listones de madera oscura con patas metálicas en el centro 
        CrearBancaListonesMadera("Banca_Descanso_Centro_1", g.transform, new Vector3(xMin + 5.2f, 0f, zCentro + 0.5f), 0.92f, 5.4f);
        CrearBancaListonesMadera("Banca_Descanso_Centro_2", g.transform, new Vector3(xMin + 1.8f, 0f, zCentro + 0.8f), 0.55f, 5.0f);

        // Mesita de estudio con banquito al frente 
        CrearCaja("Mesita_Descanso_Tab", g.transform, new Vector3(xMin + 2.6f, 0.74f, zMin + 1.2f), new Vector3(1.10f, 0.05f, 0.62f), matMesaBlanca, true);
        CrearCaja("Mesita_Descanso_Patas", g.transform, new Vector3(xMin + 2.6f, 0.37f, zMin + 1.2f), new Vector3(1.02f, 0.74f, 0.56f), matAluminio, false);
        CrearBancaListonesMadera("Banquito_Mesita", g.transform, new Vector3(xMin + 2.6f, 0f, zMin + 1.75f), 0.36f, 0.95f);

        // Gabinete rojo contra incendio + tubería roja + basurero rojo hacia el pasillo del baño 
        CrearCaja("Gabinete_Incendio_Bano", g.transform, new Vector3(xMax + 0.14f, 1.48f, zMin - 0.14f), new Vector3(0.55f, 0.75f, 0.22f), matRojoGabinete, false);
        CrearCaja("Tuberia_Incendio_Bano", g.transform, new Vector3(xMax - 0.35f, 1.75f, zMin - 0.12f), new Vector3(0.08f, 3.50f, 0.08f), matRojoGabinete, false);
        CrearCaja("Basurero_Rojo_Pasillo", g.transform, new Vector3(xMax + 4.8f, 0.38f, zMin - 2.6f), new Vector3(0.42f, 0.76f, 0.42f), matRojoGabinete, true);
    }

    static void CrearBancaListonesMadera(string nombre, Transform padre, Vector3 pos, float anchoX, float largoZ)
    {
        GameObject b = CrearGrupo(nombre, padre, pos);
        int listones = anchoX > 0.7f ? 6 : 3;
        float anchoListon = (anchoX / listones) * 0.84f;
        for (int i = 0; i < listones; i++)
        {
            float lx = Mathf.Lerp(-anchoX * 0.5f + anchoListon * 0.5f, anchoX * 0.5f - anchoListon * 0.5f, listones == 1 ? 0.5f : (float)i / (listones - 1));
            CrearCaja($"Liston_{i}", b.transform, new Vector3(lx, 0.45f, 0f), new Vector3(anchoListon, 0.05f, largoZ), matMaderaOscura, i == 0);
        }
        // Patas metálicas grises rectangulares 
        int patas = largoZ > 3.5f ? 3 : 2;
        for (int p = 0; p < patas; p++)
        {
            float zp = Mathf.Lerp(-largoZ * 0.42f, largoZ * 0.42f, patas == 1 ? 0.5f : (float)p / (patas - 1));
            CrearCaja($"Pata_M_{p}", b.transform, new Vector3(0f, 0.22f, zp), new Vector3(anchoX * 0.88f, 0.44f, 0.07f), matAluminio, false);
        }
        // Collider único limpio para la banca
        BoxCollider bc = b.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 0.24f, 0f);
        bc.size = new Vector3(anchoX, 0.48f, largoZ);
    }

    // =========================================================================
    // 2E. REJA ENROLLABLE DE ESCALERA SOLO EN 1ER PISO 
    //     Cajón galvanizado arriba, cortina metálica semi-abierta (deja paso libre
    //     para bajar a Planta Baja), letrero "PISO #1", cámara y casilleros oscuros.
    // =========================================================================
    public static void ConstruirRejaEscaleraPiso1(Transform padre)
    {
        CargarMateriales();
        GameObject g = CrearGrupo("Reja_Cierre_Escalera_P1", padre);

        // Cajón metálico galvanizado superior cubriendo el vano de bajada a PB (X: 25.1..28.2, Z: 14.0)
        CrearCaja("Cajon_Enrollable_Sup", g.transform, new Vector3(26.65f, 2.86f, 13.85f), new Vector3(3.15f, 0.62f, 0.52f), matGalvanizado, false);
        // Marco metálico lateral y central
        CrearCaja("Marco_Izq", g.transform, new Vector3(25.14f, 1.28f, 13.95f), new Vector3(0.06f, 2.55f, 0.08f), matMetalGris, false);
        CrearCaja("Marco_Centro", g.transform, new Vector3(26.45f, 1.28f, 13.95f), new Vector3(0.06f, 2.55f, 0.08f), matMetalGris, false);
        CrearCaja("Marco_Der", g.transform, new Vector3(28.12f, 1.28f, 13.95f), new Vector3(0.06f, 2.55f, 0.08f), matMetalGris, false);

        // Mitad izquierda (X: 25.15..26.45) con cortina de varillas horizontales bajada ;
        // Mitad derecha (X: 26.45..28.12) ABIERTA para bajar libremente a Planta Baja!
        for (int i = 0; i < 18; i++)
        {
            float y = 0.14f + i * 0.135f;
            CrearCaja($"Varilla_Reja_{i}", g.transform, new Vector3(25.80f, y, 13.95f), new Vector3(1.28f, 0.025f, 0.03f), matGalvanizado, false);
        }
        CrearCaja("Guia_Vert_1", g.transform, new Vector3(25.55f, 1.28f, 13.95f), new Vector3(0.03f, 2.50f, 0.04f), matMetalGris, false);
        CrearCaja("Guia_Vert_2", g.transform, new Vector3(26.05f, 1.28f, 13.95f), new Vector3(0.03f, 2.50f, 0.04f), matMetalGris, false);

        // Letrero azul "PISO #1" + placa informativa + cámara domo a la derecha 
        CrearCaja("Placa_Piso1_Sup", g.transform, new Vector3(31.8f, 2.42f, 11.30f), new Vector3(0.55f, 0.24f, 0.03f), matPlacaAzulAula, false);
        CrearEtiqueta("Txt_Piso1", g.transform, "PISO #1", new Vector3(31.8f, 2.42f, 11.27f), 0f, 1.0f, Color.white);
        CrearCaja("Placa_Piso1_Inf", g.transform, new Vector3(31.8f, 2.10f, 11.30f), new Vector3(0.55f, 0.22f, 0.03f), matPlacaAzulAula, false);
        GameObject cam = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cam.name = "Camara_Domo_P1";
        cam.transform.SetParent(g.transform, false);
        cam.transform.localPosition = new Vector3(31.4f, 2.85f, 11.35f);
        cam.transform.localScale = new Vector3(0.18f, 0.12f, 0.18f);
        if (cam.TryGetComponent<Collider>(out var cc)) Object.DestroyImmediate(cc);
        cam.GetComponent<Renderer>().sharedMaterial = matPcNegro;

        // Casilleros metálicos oscuros numerados en el fondo de la escalera
        CrearCaja("Casilleros_Escalera_P1", g.transform, new Vector3(25.25f, 1.95f, 19.6f), new Vector3(0.38f, 1.85f, 2.4f), matCasilleroOsc, false);
    }

    // =========================================================================
    // 2F. TERRAZA / AZOTEA REDISEÑADA ( PRIMER PISO)
    //     2 columnas blancas gruesas, muros cortos laterales con murales de circuitos
    //     verde y azul, bancas dobles de listones, barra de estudio y lámparas campana.
    // =========================================================================
    public static void ConstruirTerrazaCompleta(Transform padreTerraza)
    {
        CargarMateriales();
        GameObject g = CrearGrupo("Diseno_Azotea_Real", padreTerraza);

        // 2 Columnas estructurales cuadradas blancas grandes en el centro-frente (Fotos 4 y 5)
        CrearCaja("Columna_Blanca_Azotea_Sur", g.transform, new Vector3(11.6f, 1.75f, 7.1f), new Vector3(0.95f, 3.50f, 0.95f), matMesaBlanca, true);
        CrearCaja("Columna_Blanca_Azotea_Norte", g.transform, new Vector3(11.6f, 1.75f, 11.7f), new Vector3(0.95f, 3.50f, 0.95f), matMesaBlanca, true);

        // Basurero amarillo pegado a la columna Sur y basurero verde pegado a la columna Norte (Fotos 4 y 5)
        CrearCaja("Basurero_Col_Amarillo", g.transform, new Vector3(12.25f, 0.42f, 7.1f), new Vector3(0.45f, 0.84f, 0.45f), matBasuraAmarillo, true);
        CrearCaja("Basurero_Col_Verde", g.transform, new Vector3(12.25f, 0.42f, 11.7f), new Vector3(0.45f, 0.84f, 0.45f), matBasuraVerde, true);

        // Muros laterales blancos cortos con murales tecnológicos de circuitos (Foto 4 verde al Norte, Foto 5 azul al Sur)
        CrearCaja("Muro_Mural_Norte", g.transform, new Vector3(3.2f, 1.75f, 19.8f), new Vector3(5.6f, 3.50f, 0.32f), matMesaBlanca, true);
        CrearCaja("Mural_Circuito_Verde", g.transform, new Vector3(3.2f, 1.65f, 19.60f), new Vector3(3.6f, 2.15f, 0.04f), matMuralVerde, false);

        CrearCaja("Muro_Mural_Sur", g.transform, new Vector3(3.2f, 1.75f, 1.2f), new Vector3(5.6f, 3.50f, 0.32f), matMesaBlanca, true);
        CrearCaja("Mural_Circuito_Azul", g.transform, new Vector3(3.2f, 1.65f, 1.40f), new Vector3(3.6f, 2.15f, 0.04f), matMuralAzul, false);

        // Bancas dobles de listones de madera oscura con patas metálicas (Fotos 4 y 5)
        CrearBancaListonesMadera("Banca_Azotea_Norte_1", g.transform, new Vector3(8.0f, 0f, 15.8f), 0.95f, 5.4f);
        CrearBancaListonesMadera("Banca_Azotea_Norte_2", g.transform, new Vector3(3.4f, 0f, 16.5f), 0.55f, 4.6f);
        CrearBancaListonesMadera("Banca_Azotea_Sur_1", g.transform, new Vector3(8.0f, 0f, 5.2f), 0.95f, 5.4f);

        // Barra alta de estudio + banca frente al mural azul (Foto 5)
        CrearCaja("Barra_Estudio_Azotea", g.transform, new Vector3(3.4f, 0.92f, 3.2f), new Vector3(0.65f, 0.06f, 4.8f), matMaderaOscura, true);
        CrearCaja("Barra_Az_Pata1", g.transform, new Vector3(3.4f, 0.46f, 1.1f), new Vector3(0.55f, 0.92f, 0.06f), matAluminio, false);
        CrearCaja("Barra_Az_Pata2", g.transform, new Vector3(3.4f, 0.46f, 5.3f), new Vector3(0.55f, 0.92f, 0.06f), matAluminio, false);
        CrearBancaListonesMadera("Banca_Barra_Azotea", g.transform, new Vector3(4.25f, 0f, 3.2f), 0.45f, 4.8f);

        // Lámparas campana colgantes en el techo de la terraza (Fotos 4 y 5)
        Vector3[] posLamp = { new Vector3(6.5f, 3.30f, 9.4f), new Vector3(6.5f, 3.30f, 15.5f), new Vector3(6.5f, 3.30f, 3.5f) };
        for (int i = 0; i < posLamp.Length; i++)
        {
            CrearCaja($"Lamp_Campana_{i + 1}", g.transform, posLamp[i], new Vector3(0.32f, 0.18f, 0.32f), matMetalGris, false);
        }
    }

    // =========================================================================
    // 2G. DISEÑO DE PASILLOS (FOTO 3) Y ENTRADA VIDRIADA DE LABS 4TO PISO (FOTO 6)
    // =========================================================================
    public static void ConstruirDetallesPasilloPiso(Transform padreEstructura, Transform padreMobiliario, bool esCuartoPiso)
    {
        CargarMateriales();
        GameObject g = CrearGrupo("Detalles_Pasillo_Piso", padreMobiliario);

        // Zócalos grises bajos a lo largo de ambas paredes del pasillo (Foto 3)
        CrearCaja("Zocalo_Norte", g.transform, new Vector3(56.0f, 0.06f, 11.27f), new Vector3(49.0f, 0.12f, 0.03f), matMetalGris, false);
        CrearCaja("Zocalo_Sur", g.transform, new Vector3(56.0f, 0.06f, 7.53f), new Vector3(49.0f, 0.12f, 0.03f), matMetalGris, false);

        // Línea central de tubos LED fluorescentes en el techo del pasillo (Foto 3)
        for (float x = 28.0f; x <= 76.0f; x += 5.5f)
        {
            CrearCaja($"LED_Pasillo_{x:0}", g.transform, new Vector3(x, 3.44f, 9.4f), new Vector3(1.25f, 0.05f, 0.08f), matMesaBlanca, false);
        }

        // Ventanas altas horizontales corredizas de 4 hojas a ambos lados del pasillo (Foto 3)
        float[] xsVentNorte = { 35.5f, 49.5f, 58.5f };
        foreach (float x in xsVentNorte) CrearVentanaAltaPasillo(g.transform, $"VentAlta_N_{x:0}", new Vector3(x, 2.58f, 11.28f));

        float[] xsVentSur = { 37.8f, 51.5f, 60.5f, 73.0f };
        foreach (float x in xsVentSur) CrearVentanaAltaPasillo(g.transform, $"VentAlta_S_{x:0}", new Vector3(x, 2.58f, 7.52f));

        // Basureros azules pegados a la pared del pasillo (Fotos 3 y 6)
        CrearCaja("Basurero_Pasillo_1", g.transform, new Vector3(36.0f, 0.36f, 7.75f), new Vector3(0.42f, 0.72f, 0.38f), matSillaAzul, true);
        CrearCaja("Basurero_Pasillo_2", g.transform, new Vector3(56.0f, 0.36f, 7.75f), new Vector3(0.42f, 0.72f, 0.38f), matSillaAzul, true);

        // FOTO 6: En el 4to piso, mampara de vidrio con puertas de aluminio a la entrada del pasillo de laboratorios (X = 33.4)
        if (esCuartoPiso)
        {
            GameObject entLab = CrearGrupo("Entrada_Vidrio_Laboratorios_P4", padreEstructura);
            float x = 33.4f;
            CrearCaja("LabEnt_MarcoMedio", entLab.transform, new Vector3(x, 2.35f, 9.4f), new Vector3(0.10f, 0.08f, 4.0f), matAluminio, false);
            CrearCaja("LabEnt_MarcoSup", entLab.transform, new Vector3(x, 3.45f, 9.4f), new Vector3(0.10f, 0.08f, 4.0f), matAluminio, false);
            CrearCaja("LabEnt_Tragaluz", entLab.transform, new Vector3(x, 2.90f, 9.4f), new Vector3(0.04f, 1.02f, 3.9f), matVidrioClaro, false);
            CrearCaja("LabEnt_PosteCentro", entLab.transform, new Vector3(x, 2.90f, 9.4f), new Vector3(0.08f, 1.10f, 0.08f), matAluminio, false);

            // Hoja izquierda (Sur) abierta hacia +X con marco grueso de aluminio (Foto 6)
            GameObject pivI = CrearGrupo("LabEnt_Puerta_Sur", entLab.transform, new Vector3(x, 0f, 7.45f));
            CrearCaja("Hoja", pivI.transform, new Vector3(0f, 1.17f, 0.94f), new Vector3(0.05f, 2.30f, 1.84f), matVidrioClaro, true);
            CrearCaja("Marco_Sup", pivI.transform, new Vector3(0f, 2.28f, 0.94f), new Vector3(0.08f, 0.08f, 1.88f), matAluminio, false);
            CrearCaja("Marco_Inf", pivI.transform, new Vector3(0f, 0.06f, 0.94f), new Vector3(0.08f, 0.10f, 1.88f), matAluminio, false);
            CrearCaja("Marco_Ext", pivI.transform, new Vector3(0f, 1.17f, 1.86f), new Vector3(0.08f, 2.30f, 0.08f), matAluminio, false);
            ConfigurarPuertaGiratoria(pivI, 0f, -82f, true);

            // Hoja derecha (Norte) abierta hacia +X
            GameObject pivD = CrearGrupo("LabEnt_Puerta_Norte", entLab.transform, new Vector3(x, 0f, 11.35f));
            CrearCaja("Hoja", pivD.transform, new Vector3(0f, 1.17f, -0.94f), new Vector3(0.05f, 2.30f, 1.84f), matVidrioClaro, true);
            CrearCaja("Marco_Sup", pivD.transform, new Vector3(0f, 2.28f, -0.94f), new Vector3(0.08f, 0.08f, 1.88f), matAluminio, false);
            CrearCaja("Marco_Inf", pivD.transform, new Vector3(0f, 0.06f, -0.94f), new Vector3(0.08f, 0.10f, 1.88f), matAluminio, false);
            CrearCaja("Marco_Ext", pivD.transform, new Vector3(0f, 1.17f, -1.86f), new Vector3(0.08f, 2.30f, 0.08f), matAluminio, false);
            ConfigurarPuertaGiratoria(pivD, 0f, 82f, true);
        }
    }

    static void CrearVentanaAltaPasillo(Transform padre, string nombre, Vector3 centro)
    {
        GameObject v = CrearGrupo(nombre, padre, centro);
        CrearCaja("Marco_Sup", v.transform, new Vector3(0f, 0.42f, 0f), new Vector3(3.10f, 0.06f, 0.06f), matAluminio, false);
        CrearCaja("Marco_Inf", v.transform, new Vector3(0f, -0.42f, 0f), new Vector3(3.10f, 0.06f, 0.06f), matAluminio, false);
        for (int i = 0; i <= 4; i++)
        {
            float dx = Mathf.Lerp(-1.52f, 1.52f, i / 4f);
            CrearCaja($"Div_{i}", v.transform, new Vector3(dx, 0f, 0f), new Vector3(0.05f, 0.84f, 0.06f), matAluminio, false);
        }
        CrearCaja("Vidrio", v.transform, Vector3.zero, new Vector3(3.04f, 0.78f, 0.02f), matVidrioClaro, false);
    }

    // =========================================================================
    // 2H. DETRÁS Y A LOS LADOS DEL ASCENSOR (FOTO 7)
    //     Pasillitos vidriados a ambos lados del ascensor hacia oficina trasera
    //     con escritorio, silla, cortinas verticales grises y basurero azul.
    // =========================================================================
    public static void ConstruirOficinaDetrasAscensor(Transform padreEstructura, Transform padreMobiliario, float xMin, float xMax)
    {
        CargarMateriales();
        GameObject g = CrearGrupo("Oficina_Detras_Ascensor", padreMobiliario);
        float xCentro = (xMin + xMax) * 0.5f;

        // Mamparas/puertas de vidrio blindex a izquierda (X=25.4..26.3) y derecha (X=32.5..33.6) del ascensor (Foto 7)
        CrearCaja("Vidrio_Blindex_Izq", padreEstructura, new Vector3(25.85f, 1.75f, 5.0f), new Vector3(0.86f, 3.45f, 0.04f), matVidrioClaro, true);
        CrearCaja("Riel_Blindex_Izq", padreEstructura, new Vector3(25.85f, 2.38f, 5.0f), new Vector3(0.90f, 0.06f, 0.07f), matAluminio, false);

        CrearCaja("Vidrio_Blindex_Der", padreEstructura, new Vector3(33.05f, 1.75f, 5.0f), new Vector3(1.05f, 3.45f, 0.04f), matVidrioClaro, true);
        CrearCaja("Riel_Blindex_Der", padreEstructura, new Vector3(33.05f, 2.38f, 5.0f), new Vector3(1.10f, 0.06f, 0.07f), matAluminio, false);

        // Oficina detrás del ascensor (Z = 0.2..3.6): escritorio de madera, silla azul, cortinas verticales y basurero azul (Foto 7)
        CrearCaja("Escritorio_DetrasAsc", g.transform, new Vector3(xCentro, 0.40f, 1.9f), new Vector3(2.2f, 0.80f, 0.95f), matMaderaOscura, true);
        CrearSillaSimple(g.transform, "Silla_DetrasAsc", new Vector3(xCentro + 1.5f, 0f, 2.2f), -90f);

        // Cortinas verticales grises sobre la ventana Sur detrás del ascensor (Foto 7)
        for (float x = xMin + 0.5f; x <= xMax - 0.5f; x += 0.36f)
        {
            CrearCaja($"CortinaVert_{x:0.0}", g.transform, new Vector3(x, 1.85f, 0.28f), new Vector3(0.18f, 2.4f, 0.03f), matAluminio, false);
        }

        // Basurero azul en el pasillito a la derecha del ascensor (Foto 7)
        CrearCaja("Basurero_Lado_Ascensor", g.transform, new Vector3(33.15f, 0.36f, 6.85f), new Vector3(0.42f, 0.72f, 0.38f), matSillaAzul, true);
    }

    // =========================================================================
    // 2I. UTILIDAD PUERTA DE FACULTAD (FOTO 2) — Para pisos 1, 2, 3 y 4
    // =========================================================================
    public static void AgregarDetallesPuertaFacultad(Transform grupoMuro, Transform hojaMadera, float anchoPuerta, float cx, float z, bool abrirNorte, string codigoPlaca)
    {
        CargarMateriales();
        // Material madera oscura barnizada en la hoja + ventanita vertical de vidrio + manija cromada (Foto 2)
        if (hojaMadera.TryGetComponent<Renderer>(out var r)) r.sharedMaterial = matMaderaOscura;

        float dirCara = abrirNorte ? -1f : 1f;
        // Ventanita vertical de vidrio en el centro superior de la hoja (Foto 2)
        CrearCaja("Ventanita_Puerta", hojaMadera, new Vector3(0f, 0.14f, 0f), new Vector3(0.24f, 0.28f, 1.15f), matVidrioClaro, false);
        // Manija metálica plateada
        CrearCaja("Manija_Cromada", hojaMadera, new Vector3(0.36f, -0.08f, dirCara * 0.75f), new Vector3(0.11f, 0.04f, 0.9f), matMetalCromado, false);

        // Tragaluz de 2 vidrios con marco de madera oscura arriba de la puerta (Y: 2.35..3.05, Foto 2)
        CrearCaja("Tragaluz_Vidrio", grupoMuro, new Vector3(cx, 2.70f, z), new Vector3(anchoPuerta - 0.10f, 0.64f, 0.04f), matVidrioClaro, false);
        CrearCaja("Tragaluz_Div_Centro", grupoMuro, new Vector3(cx, 2.70f, z), new Vector3(0.06f, 0.68f, 0.12f), matMaderaOscura, false);
        CrearCaja("Tragaluz_Marco_Sup", grupoMuro, new Vector3(cx, 3.04f, z), new Vector3(anchoPuerta, 0.06f, 0.14f), matMaderaOscura, false);

        // Placa azul con código (ej. "236-12") y portacarteles azul al costado de la puerta (Foto 2)
        float xCostado = cx - anchoPuerta * 0.5f - 0.42f;
        float zCara = z + dirCara * 0.13f;
        float rotTxt = abrirNorte ? 0f : 180f;

        CrearCaja("Placa_Numero_Azul", grupoMuro, new Vector3(xCostado, 2.86f, zCara), new Vector3(0.46f, 0.28f, 0.03f), matPlacaAzulAula, false);
        if (!string.IsNullOrEmpty(codigoPlaca))
            CrearEtiqueta("Txt_Numero_Aula", grupoMuro, codigoPlaca, new Vector3(xCostado, 2.86f, zCara + dirCara * 0.03f), rotTxt, 0.95f, Color.white);

        CrearCaja("PortaCartel_MarcoAzul", grupoMuro, new Vector3(xCostado, 1.55f, zCara), new Vector3(0.48f, 1.05f, 0.03f), matPlacaAzulAula, false);
        CrearCaja("PortaCartel_Hoja", grupoMuro, new Vector3(xCostado, 1.55f, zCara + dirCara * 0.02f), new Vector3(0.40f, 0.95f, 0.01f), matMesaBlanca, false);
    }

    // =========================================================================
    // 2J. PUERTA BLANCA DE BAÑO CON LETRERO "BAÑO" Y FIGURA HOMBRE / MUJER
    // =========================================================================
    public static void AplicarEstiloPuertaBano(Transform grupoMuro, Transform hojaPuerta, float cx, float z, bool abrirNorte, bool esHombres)
    {
        CargarMateriales();
        // Hoja blanca brillante para diferenciar claramente los baños del resto de puertas
        if (hojaPuerta.TryGetComponent<Renderer>(out var r)) r.sharedMaterial = matCeramicaBlanca;

        // Oculta la ventanita de vidrio si la tenía (un baño no lleva ventanita transparente en la hoja)
        Transform vent = hojaPuerta.Find("Ventanita_Puerta");
        if (vent != null) Object.DestroyImmediate(vent.gameObject);

        float dirCara = abrirNorte ? -1f : 1f;
        float rotTxt = abrirNorte ? 0f : 180f;
        Material matPlaca = esHombres ? matPlacaAzulAula : ObtenerOCrear("Mat_Placa_BanoMujer", new Color(0.82f, 0.18f, 0.48f), 0f, 0.35f);

        // Cartel grande sobre la propia puerta blanca (cara hacia el pasillo)
        Transform placa = CrearGrupo("Senal_Bano_Puerta", hojaPuerta, new Vector3(0f, 0.14f, dirCara * 0.65f)).transform;
        // Compensar escala no uniforme de la hoja para que el pictograma quede proporcionado
        Vector3 invEsc = new Vector3(
            1f / Mathf.Max(0.01f, hojaPuerta.localScale.x),
            1f / Mathf.Max(0.01f, hojaPuerta.localScale.y),
            1f / Mathf.Max(0.01f, hojaPuerta.localScale.z));
        placa.localScale = invEsc;

        CrearCaja("Placa_Fondo", placa, Vector3.zero, new Vector3(0.46f, 0.56f, 0.025f), matPlaca, false);
        CrearEtiqueta("Txt_Bano_Puerta", placa, esHombres ? "BAÑO\nHOMBRES" : "BAÑO\nMUJERES",
            new Vector3(0f, 0.17f, dirCara * 0.02f), rotTxt, 0.95f, Color.white);

        // Figura/silueta blanca de Hombre o Mujer debajo del texto "BAÑO"
        float zFig = dirCara * 0.018f;
        GameObject cabeza = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cabeza.name = "Figura_Cabeza";
        cabeza.transform.SetParent(placa, false);
        cabeza.transform.localPosition = new Vector3(0f, 0.01f, zFig);
        cabeza.transform.localScale = new Vector3(0.08f, 0.08f, 0.02f);
        if (cabeza.TryGetComponent<Collider>(out var c1)) Object.DestroyImmediate(c1);
        cabeza.GetComponent<Renderer>().sharedMaterial = matCeramicaBlanca;

        if (esHombres)
        {
            // Silueta Hombre: torso rectangular + 2 piernas rectas
            CrearCaja("Figura_Torso_H", placa, new Vector3(0f, -0.09f, zFig), new Vector3(0.12f, 0.11f, 0.02f), matCeramicaBlanca, false);
            CrearCaja("Figura_PiernaI_H", placa, new Vector3(-0.032f, -0.19f, zFig), new Vector3(0.042f, 0.11f, 0.02f), matCeramicaBlanca, false);
            CrearCaja("Figura_PiernaD_H", placa, new Vector3(0.032f, -0.19f, zFig), new Vector3(0.042f, 0.11f, 0.02f), matCeramicaBlanca, false);
        }
        else
        {
            // Silueta Mujer: torso + falda ancha escalonada + 2 piernas
            CrearCaja("Figura_Torso_M", placa, new Vector3(0f, -0.065f, zFig), new Vector3(0.085f, 0.065f, 0.02f), matCeramicaBlanca, false);
            CrearCaja("Figura_Falda1_M", placa, new Vector3(0f, -0.11f, zFig), new Vector3(0.135f, 0.045f, 0.02f), matCeramicaBlanca, false);
            CrearCaja("Figura_Falda2_M", placa, new Vector3(0f, -0.15f, zFig), new Vector3(0.185f, 0.045f, 0.02f), matCeramicaBlanca, false);
            CrearCaja("Figura_PiernaI_M", placa, new Vector3(-0.032f, -0.205f, zFig), new Vector3(0.035f, 0.075f, 0.02f), matCeramicaBlanca, false);
            CrearCaja("Figura_PiernaD_M", placa, new Vector3(0.032f, -0.205f, zFig), new Vector3(0.035f, 0.075f, 0.02f), matCeramicaBlanca, false);
        }

        // Letrero adicional arriba del marco de la puerta "BAÑO"
        float zCaraMuro = z + dirCara * 0.13f;
        CrearCaja("Letrero_Bano_Sup", grupoMuro, new Vector3(cx, 2.52f, zCaraMuro), new Vector3(0.90f, 0.24f, 0.03f), matPlaca, false);
        CrearEtiqueta("Txt_Bano_Sup", grupoMuro, esHombres ? "BAÑO HOMBRES" : "BAÑO MUJERES",
            new Vector3(cx, 2.52f, zCaraMuro + dirCara * 0.025f), rotTxt, 0.95f, Color.white);
    }

    // =========================================================================
    // 2K. OFICINAS ADMINISTRATIVAS (PISOS 2 Y 3 SOBRE LA AZOTEA, X: 0..19)
    //     Reemplaza las aulas del ala Oeste por oficinas administrativas reales:
    //     divisiones de oficina, escritorios ejecutivos con PC, archivadores y sillas.
    // =========================================================================
    public static void EquiparOficinaAdministrativa(Transform padre, string nombre, float xMin, float xMax, float zMin, float zMax, bool ventanaAlNorte)
    {
        CargarMateriales();
        GameObject g = CrearGrupo($"Equip_{nombre}", padre);

        float anchoX = xMax - xMin;
        float zCentro = (zMin + zMax) * 0.5f;
        float zVentana = ventanaAlNorte ? zMax - 0.18f : zMin + 0.18f;
        float zParedPasillo = ventanaAlNorte ? zMin + 0.35f : zMax - 0.35f;

        // Cortinas azules sobre las ventanas exteriores
        CrearCortina(g.transform, "Cortinas_Oficina", new Vector3((xMin + xMax) * 0.5f, 1.80f, zVentana), anchoX - 1.4f, 2.30f, true, matCortinaAzul);

        // 2 divisiones internas parciales (madera + vidrio) creando 3 cubículos/despachos administrativos
        // Dejando X = 14.2..18.8 libre frente a la puerta (X = 15.0..16.5) para acceso cómodo
        float[] xsDiv = { xMin + 4.8f, xMin + 9.6f };
        foreach (float xd in xsDiv)
        {
            float zInicioDiv = ventanaAlNorte ? zMin + 2.2f : zMin + 0.15f;
            float zFinDiv = ventanaAlNorte ? zMax - 0.15f : zMax - 2.2f;
            float zMid = (zInicioDiv + zFinDiv) * 0.5f;
            float len = Mathf.Abs(zFinDiv - zInicioDiv);
            CrearCaja($"Mampara_Base_{xd:0}", g.transform, new Vector3(xd, 0.60f, zMid), new Vector3(0.08f, 1.20f, len), matMaderaOscura, true);
            CrearCaja($"Mampara_Vidrio_{xd:0}", g.transform, new Vector3(xd, 1.75f, zMid), new Vector3(0.04f, 1.10f, len), matVidrioClaro, false);
            CrearCaja($"Mampara_Marco_{xd:0}", g.transform, new Vector3(xd, 2.32f, zMid), new Vector3(0.09f, 0.06f, len), matAluminio, false);
        }

        // 3 puestos ejecutivos administrativos (escritorio grande + PC + silla + 2 sillas de atención)
        float[] xsDesp = { xMin + 2.4f, xMin + 7.2f, xMin + 12.0f };
        for (int i = 0; i < xsDesp.Length; i++)
        {
            float xd = xsDesp[i];
            float zEsc = ventanaAlNorte ? zMax - 2.6f : zMin + 2.6f;
            float dirFrente = ventanaAlNorte ? -1f : 1f;

            // Escritorio administrativo de madera oscura
            GameObject esc = CrearGrupo($"Escritorio_Admin_{i + 1}", g.transform, new Vector3(xd, 0f, zEsc));
            CrearCaja("Tablero", esc.transform, new Vector3(0f, 0.75f, 0f), new Vector3(1.85f, 0.06f, 0.85f), matMaderaOscura, true);
            CrearCaja("Cajonera", esc.transform, new Vector3(0.62f, 0.37f, 0f), new Vector3(0.52f, 0.72f, 0.78f), matMaderaOscura, false);
            CrearCaja("Pata_Izq", esc.transform, new Vector3(-0.85f, 0.37f, 0f), new Vector3(0.08f, 0.72f, 0.78f), matMetalGris, false);

            // PC de oficina sobre el escritorio
            CrearEstacionPC(esc.transform, "PC_Oficina", new Vector3(-0.15f, 0.78f, 0f));

            // Silla del administrativo detrás + 2 sillas de visitantes delante
            CrearSillaSimple(esc.transform, "Silla_Admin", new Vector3(0f, 0f, -dirFrente * 0.78f), ventanaAlNorte ? 180f : 0f);
            CrearSillaSimple(esc.transform, "Silla_Visita_1", new Vector3(-0.48f, 0f, dirFrente * 0.88f), ventanaAlNorte ? 0f : 180f);
            CrearSillaSimple(esc.transform, "Silla_Visita_2", new Vector3(0.48f, 0f, dirFrente * 0.88f), ventanaAlNorte ? 0f : 180f);

            // Archivador metálico gris alto contra la pared del pasillo
            CrearCaja($"Archivador_{i + 1}", g.transform, new Vector3(xd, 0.82f, zParedPasillo), new Vector3(0.55f, 1.64f, 0.55f), matMetalGris, true);
        }

        // Mostrador de recepción / atención al público cerca de la entrada (X = 17.6)
        CrearCaja("Mostrador_Recepcion", g.transform, new Vector3(xMax - 1.15f, 0.52f, zCentro), new Vector3(0.65f, 1.04f, 2.2f), matMaderaOscura, true);
    }

    // =========================================================================
    // 2L. OFICINA DEL DECANO (ING. PEINADO) — 2DO PISO SIN PASILLO (X: 0..19, Z: 0.-.21)
    //     Todo el ala Oeste sobre la terraza es el gran Decanato cerrado en X = 19
    //     con una puerta principal de acceso y mobiliario ejecutivo completo.
    // =========================================================================
    public static void EquiparOficinaDecano(Transform padreEstructura, Transform padreMobiliario, Transform padreEtiquetas, Material matPared, Material matMarco)
    {
        CargarMateriales();
        GameObject est = CrearGrupo("Decanato_Estructura_P2", padreEstructura);
        GameObject mob = CrearGrupo("Equip_Decanato_IngPeinado", padreMobiliario);

        // Cierre del acceso en X = 19.0 (Z: 7.4..11.4) con puerta funcional en Z = 8.6..10.2 (SIN pasillo interior)
        float x = 19.0f;
        CrearCaja("Dec_Muro_Sur", est.transform, new Vector3(x, 1.75f, 8.0f), new Vector3(0.22f, 3.50f, 1.2f), matPared, true);
        CrearCaja("Dec_Muro_Norte", est.transform, new Vector3(x, 1.75f, 10.8f), new Vector3(0.22f, 3.50f, 1.2f), matPared, true);
        CrearCaja("Dec_Dintel", est.transform, new Vector3(x, 2.92f, 9.4f), new Vector3(0.22f, 1.16f, 1.6f), matPared, true);
        CrearCaja("Dec_Marco", est.transform, new Vector3(x, 2.33f, 9.4f), new Vector3(0.26f, 0.06f, 1.6f), matMarco, false);

        // Puerta interactiva de madera oscura del Decanato
        GameObject piv = CrearGrupo("Decanato_Puerta_Pivote", est.transform, new Vector3(x, 0f, 8.64f));
        CrearCaja("Hoja_Decanato", piv.transform, new Vector3(0f, 1.15f, 0.76f), new Vector3(0.06f, 2.30f, 1.52f), matMaderaOscura, true);
        CrearCaja("Manija_Decanato", piv.transform, new Vector3(0.06f, 1.05f, 1.32f), new Vector3(0.06f, 0.05f, 0.14f), matMetalCromado, false);
        ConfigurarPuertaGiratoria(piv, 0f, -85f, false);

        // Placa azul y letrero exterior "DECANATO - ING. PEINADO"
        CrearCaja("Placa_Decanato", est.transform, new Vector3(19.16f, 2.68f, 9.4f), new Vector3(0.04f, 0.44f, 2.2f), matPlacaAzulAula, false);
        CrearEtiqueta("Txt_Placa_Decanato", padreEtiquetas, "DECANATO\nING. PEINADO", new Vector3(19.20f, 2.68f, 9.4f), -90f, 1.6f, Color.white);

        // Cortinas azules sobre las ventanas exteriores (Oeste, Norte y Sur)
        CrearCortina(mob.transform, "Dec_Cortina_Oeste", new Vector3(0.25f, 1.80f, 10.5f), 17.5f, 2.4f, false, matCortinaAzul);
        CrearCortina(mob.transform, "Dec_Cortina_Norte", new Vector3(9.5f, 1.80f, 20.78f), 13.0f, 2.4f, true, matCortinaAzul);
        CrearCortina(mob.transform, "Dec_Cortina_Sur", new Vector3(9.5f, 1.80f, 0.22f), 13.0f, 2.4f, true, matCortinaAzul);

        // Gran escritorio ejecutivo del Decano (X = 5.2, Z = 10.5) mirando hacia la puerta (+X)
        GameObject esc = CrearGrupo("Escritorio_Decano", mob.transform, new Vector3(5.2f, 0f, 10.5f));
        CrearCaja("Tablero_Principal", esc.transform, new Vector3(0f, 0.78f, 0f), new Vector3(1.10f, 0.07f, 2.80f), matMaderaOscura, true);
        CrearCaja("Frente_Ejecutivo", esc.transform, new Vector3(0.48f, 0.39f, 0f), new Vector3(0.08f, 0.76f, 2.74f), matMaderaOscura, false);
        CrearCaja("Ala_Lateral", esc.transform, new Vector3(-0.95f, 0.78f, -1.0f), new Vector3(1.40f, 0.06f, 0.75f), matMaderaOscura, true);
        CrearEstacionPC(esc.transform, "PC_Decano", new Vector3(0.05f, 0.82f, 0.45f));
        CrearSillaSimple(esc.transform, "Sillon_Decano", new Vector3(-0.95f, 0f, 0.1f), 90f);
        CrearSillaSimple(esc.transform, "Silla_Visita_D1", new Vector3(1.15f, 0f, -0.65f), -90f);
        CrearSillaSimple(esc.transform, "Silla_Visita_D2", new Vector3(1.15f, 0f, 0.65f), -90f);

        // Banderas institucionales detrás del escritorio del Decano
        CrearCaja("Dec_Asta_1", mob.transform, new Vector3(2.2f, 1.35f, 8.2f), new Vector3(0.05f, 2.7f, 0.05f), matAluminio, false);
        CrearCaja("Dec_Bandera_1", mob.transform, new Vector3(2.2f, 1.65f, 8.3f), new Vector3(0.30f, 1.35f, 0.16f), matSillaAzul, false);
        CrearCaja("Dec_Asta_2", mob.transform, new Vector3(2.2f, 1.35f, 12.8f), new Vector3(0.05f, 2.7f, 0.05f), matAluminio, false);
        CrearCaja("Dec_Bandera_2", mob.transform, new Vector3(2.2f, 1.65f, 12.7f), new Vector3(0.30f, 1.35f, 0.16f), matCortinaRoja, false);

        // Mesa de reuniones / Consejo Facultativo en el lado Norte (X = 11.2, Z = 16.2)
        CrearCaja("Mesa_Reuniones_Dec", mob.transform, new Vector3(11.2f, 0.76f, 16.2f), new Vector3(4.2f, 0.07f, 1.45f), matMaderaOscura, true);
        CrearCaja("Mesa_Reu_Base1", mob.transform, new Vector3(9.8f, 0.38f, 16.2f), new Vector3(0.25f, 0.74f, 0.95f), matMaderaOscura, false);
        CrearCaja("Mesa_Reu_Base2", mob.transform, new Vector3(12.6f, 0.38f, 16.2f), new Vector3(0.25f, 0.74f, 0.95f), matMaderaOscura, false);
        for (int i = 0; i < 3; i++)
        {
            float xs = 9.7f + i * 1.5f;
            CrearSillaSimple(mob.transform, $"Silla_Reu_N_{i}", new Vector3(xs, 0f, 17.35f), 180f);
            CrearSillaSimple(mob.transform, $"Silla_Reu_S_{i}", new Vector3(xs, 0f, 15.05f), 0f);
        }

        // Sala de espera con sillones y libreros en el lado Sur (X = 11.2, Z = 4.2)
        CrearCaja("Sofa_Dec_1", mob.transform, new Vector3(11.2f, 0.42f, 2.4f), new Vector3(2.8f, 0.84f, 0.85f), matSillaAzul, true);
        CrearCaja("Mesa_Centro_Dec", mob.transform, new Vector3(11.2f, 0.28f, 4.1f), new Vector3(1.5f, 0.52f, 0.75f), matMaderaOscura, true);
        CrearCaja("Estante_Libros_Dec_1", mob.transform, new Vector3(18.5f, 1.15f, 4.2f), new Vector3(0.48f, 2.30f, 3.2f), matMaderaOscura, true);
        CrearCaja("Estante_Libros_Dec_2", mob.transform, new Vector3(18.5f, 1.15f, 16.2f), new Vector3(0.48f, 2.30f, 3.2f), matMaderaOscura, true);

        CrearEtiqueta("Label_Decanato_Interior", padreEtiquetas, "OFICINA DEL DECANO\nING. PEINADO", new Vector3(9.5f, 3.0f, 10.5f), -90f, 3.6f, new Color(0.15f, 0.15f, 0.18f));
    }
    //    Ocupa toda el ala Oeste (X: 0..19.0, Z: 0..21.0) al salir de las escaleras a la derecha.
    //    Entrada con mampara y puertas de vidrio en X = 19.0, letrero azul y gabinete rojo.
    // =========================================================================
    public static void ConstruirAuditorio(Transform padreEstructura, Transform padreMobiliario, Transform padreEtiquetas, Material matPared, Material matMarco, Material matVidrioVentana)
    {
        CargarMateriales();
        GameObject estAud = CrearGrupo("Auditorio_Estructura", padreEstructura);
        GameObject mobAud = CrearGrupo("Auditorio_Mobiliario", padreMobiliario);

        // --- A. ENTRADA DE VIDRIO EN X = 19.0 (FOTO 5) ---
        // Muro lateral sólido en Z = 0..6.5 y Z = 12.5..21.0; gran mampara de vidrio en Z = 6.5..12.5
        CrearCaja("Aud_Muro_Este_Sur", estAud.transform, new Vector3(19.0f, 1.75f, 3.25f), new Vector3(0.22f, 3.5f, 6.6f), matPared, true);
        CrearCaja("Aud_Muro_Este_Norte", estAud.transform, new Vector3(19.0f, 1.75f, 16.75f), new Vector3(0.22f, 3.5f, 8.6f), matPared, true);

        // Mampara de vidrio de piso a techo con 4 módulos (Z = 6.5..12.5, ancho 6.0m)
        float zBase = 6.5f;
        float anchoMod = 1.5f;
        // Travesaños horizontales de aluminio (a 2.35m y 3.45m)
        CrearCaja("Aud_Marco_Medio", estAud.transform, new Vector3(19.0f, 2.35f, 9.5f), new Vector3(0.12f, 0.08f, 6.0f), matAluminio, false);
        CrearCaja("Aud_Marco_Sup", estAud.transform, new Vector3(19.0f, 3.45f, 9.5f), new Vector3(0.12f, 0.08f, 6.0f), matAluminio, false);

        // Paños superiores fijos (tragaluz de vidrio 2.40m..3.42m)
        CrearCaja("Aud_Tragaluz_Vidrio", estAud.transform, new Vector3(19.0f, 2.90f, 9.5f), new Vector3(0.04f, 1.02f, 5.9f), matVidrioClaro, false);

        for (int i = 0; i < 4; i++)
        {
            float zM = zBase + i * anchoMod;
            // Perfil vertical de aluminio
            CrearCaja($"Aud_Perfil_{i}", estAud.transform, new Vector3(19.0f, 1.75f, zM), new Vector3(0.12f, 3.5f, 0.08f), matAluminio, false);

            if (i == 1)
            {
                // Puerta de vidrio funcional del Auditorio
                GameObject pivote = CrearGrupo("Aud_Puerta_Abierta_Pivote", estAud.transform, new Vector3(19.0f, 0f, zM + 0.04f));
                CrearCaja("Aud_Puerta_Hoja", pivote.transform, new Vector3(0f, 1.17f, anchoMod * 0.48f), new Vector3(0.05f, 2.32f, anchoMod - 0.08f), matVidrioClaro, true);
                CrearCaja("Aud_Puerta_Marco", pivote.transform, new Vector3(0f, 1.17f, anchoMod * 0.94f), new Vector3(0.08f, 2.32f, 0.06f), matAluminio, false);
                ConfigurarPuertaGiratoria(pivote, 0f, -68f, true);
            }
            else if (i == 2)
            {
                // Segunda hoja central funcional
                GameObject pivote = CrearGrupo("Aud_Puerta2_Pivote", estAud.transform, new Vector3(19.0f, 0f, zM + anchoMod - 0.04f));
                CrearCaja("Aud_Puerta2_Hoja", pivote.transform, new Vector3(0f, 1.17f, -anchoMod * 0.48f), new Vector3(0.05f, 2.32f, anchoMod - 0.08f), matVidrioClaro, true);
                ConfigurarPuertaGiratoria(pivote, 0f, 55f, true);
            }
            else
            {
                // Paños laterales fijos de vidrio (con collider)
                CrearCaja($"Aud_Vidrio_Fijo_{i}", estAud.transform, new Vector3(19.0f, 1.17f, zM + anchoMod * 0.5f), new Vector3(0.05f, 2.32f, anchoMod - 0.10f), matVidrioClaro, true);
            }
        }
        CrearCaja("Aud_Perfil_Final", estAud.transform, new Vector3(19.0f, 1.75f, 12.5f), new Vector3(0.12f, 3.5f, 0.08f), matAluminio, false);

        // Letrero azul "SALÓN AUDITORIO" sobre la puerta (Foto 5)
        CrearCaja("Placa_SalonAuditorio", mobAud.transform, new Vector3(19.12f, 2.58f, 9.0f), new Vector3(0.04f, 0.38f, 1.25f), matSillaAzul, false);
        CrearEtiqueta("Label_Entrada_Auditorio", padreEtiquetas, "SALÓN\nAUDITORIO", new Vector3(19.18f, 2.58f, 9.0f), -90f, 1.8f, Color.white);

        // Gabinete rojo contra incendio y tubería roja junto a la entrada (Foto 5, lado derecho)
        CrearCaja("Gabinete_Incendio_Auditorio", mobAud.transform, new Vector3(19.22f, 1.45f, 13.6f), new Vector3(0.24f, 0.85f, 0.65f), matRojoGabinete, true);
        CrearCaja("Tuberia_Incendio_Auditorio", mobAud.transform, new Vector3(19.18f, 1.75f, 13.15f), new Vector3(0.09f, 3.5f, 0.09f), matRojoGabinete, false);
        // Cartelera de avisos junto a la puerta
        CrearCaja("Cartelera_Auditorio", mobAud.transform, new Vector3(19.14f, 1.65f, 12.75f), new Vector3(0.04f, 0.95f, 0.65f), matMesaBlanca, false);

        // --- B. FRENTE DEL AUDITORIO EN PARED SUR (Z = 0.25, MIRANDO HACIA EL ASCENSOR — FOTOS 1 Y 5) ---
        // Pizarra blanca + pantalla enrollable arriba + podio marrón + banderas en la esquina + proyector en techo
        CrearCaja("Aud_Pizarra_Marco", mobAud.transform, new Vector3(9.5f, 1.65f, 0.24f), new Vector3(4.20f, 1.30f, 0.05f), matAluminio, false);
        CrearCaja("Aud_Pizarra_Blanca", mobAud.transform, new Vector3(9.5f, 1.65f, 0.27f), new Vector3(4.06f, 1.20f, 0.03f), matPizarra, false);
        CrearCaja("Aud_Pantalla_Enrollable", mobAud.transform, new Vector3(9.5f, 2.55f, 0.26f), new Vector3(4.30f, 0.45f, 0.08f), matProyeccion, false);
        // Proyector colgado del techo apuntando a la pared Sur (Foto 1)
        CrearCaja("Aud_Proyector_Tubo", mobAud.transform, new Vector3(9.5f, 3.22f, 4.4f), new Vector3(0.06f, 0.50f, 0.06f), matAluminio, false);
        CrearCaja("Aud_Proyector_Cuerpo", mobAud.transform, new Vector3(9.5f, 2.94f, 4.4f), new Vector3(0.36f, 0.14f, 0.34f), matMesaBlanca, false);

        // Podio de madera oscura a la izquierda de la pizarra + mesa con mantel rojo (Foto 1)
        CrearCaja("Aud_Podio", mobAud.transform, new Vector3(13.2f, 0.62f, 1.35f), new Vector3(0.70f, 1.24f, 0.58f), matMaderaOscura, true);
        CrearCaja("Aud_Mesa_Roja", mobAud.transform, new Vector3(14.8f, 0.42f, 1.15f), new Vector3(1.10f, 0.84f, 0.72f), matCortinaRoja, true);
        CrearCaja("Aud_Mesa_Docente", mobAud.transform, new Vector3(9.5f, 0.38f, 1.45f), new Vector3(1.30f, 0.76f, 0.62f), matMesaBlanca, true);

        // Banderas institucionales en la esquina derecha de la pizarra (Foto 1: X = 4.8, Z = 0.75)
        CrearCaja("Aud_Asta_1", mobAud.transform, new Vector3(4.8f, 1.35f, 0.75f), new Vector3(0.05f, 2.70f, 0.05f), matAluminio, false);
        CrearCaja("Aud_Bandera_1", mobAud.transform, new Vector3(4.8f, 1.65f, 0.82f), new Vector3(0.32f, 1.35f, 0.16f), matSillaAzul, false);
        CrearCaja("Aud_Asta_2", mobAud.transform, new Vector3(4.2f, 1.35f, 0.75f), new Vector3(0.05f, 2.70f, 0.05f), matAluminio, false);
        CrearCaja("Aud_Bandera_2", mobAud.transform, new Vector3(4.2f, 1.65f, 0.82f), new Vector3(0.32f, 1.35f, 0.16f), matCortinaRoja, false);

        // Cortinas azules largas cubriendo toda la pared Oeste de ventanas (X = 0.25, Foto 1)
        CrearCortina(mobAud.transform, "Aud_CortinaAzul_Oeste", new Vector3(0.25f, 1.80f, 10.5f), 17.5f, 2.55f, false, matCortinaAzul);

        // --- C. FILAS DE SILLAS AZULES CON PALETA MIRANDO HACIA EL SUR (-Z, DIRECCIÓN DEL ASCENSOR — FOTOS 1 Y 5) ---
        // Pasillo de entrada despejado en Z = 9.2..11.8 para NPCs y jugador; sillas delante y detrás mirando hacia Z = 0.25
        float[] zFilas = { 4.2f, 5.9f, 7.6f, 12.6f, 14.3f, 16.0f, 17.7f };
        float[] xCols = { 2.6f, 4.4f, 6.2f, 8.0f, 9.8f, 11.6f, 13.4f, 15.2f };

        for (int f = 0; f < zFilas.Length; f++)
        {
            for (int c = 0; c < xCols.Length; c++)
            {
                CrearSillaAuditorioConPaleta(mobAud.transform, $"SillaAud_{f}_{c}", new Vector3(xCols[c], 0f, zFilas[f]), 180f);
            }
        }

        CrearEtiqueta("Label_Auditorio_Interior", padreEtiquetas, "SALÓN AUDITORIO", new Vector3(9.5f, 3.05f, 10.5f), 0f, 4.2f, new Color(0.15f, 0.15f, 0.18f));
    }

    // =========================================================================
    // 3B. ESCALERA AL TECHO EN EL 4TO PISO CON PUERTA CERRADA (FOTO 2)
    //     Permite ver el tramo de subida al techo (mantenimiento de fugas) con
    //     barandales, descansillo superior, puerta metálica CERRADA y placa "PISO #4".
    // =========================================================================
    public static void ConstruirEscaleraTechoPiso4(Transform padreEscaleras)
    {
        CargarMateriales();
        GameObject g = CrearGrupo("Escalera_Techo_Piso4", padreEscaleras);
        NavMeshModifier mod = g.AddComponent<NavMeshModifier>();
        mod.ignoreFromBuild = true;
        mod.applyToChildren = true;

        Material matGranitoEsc = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Edificio/Mat_Escalera_Granito.mat") ?? matMetalGris;

        // Tramo de granito subiendo hacia el techo en el lado Este de la columna (X: 28.6..31.1, Z: 14.3..18.4)
        int escalones = 11;
        float alturaSubida = 2.45f;
        float contrahuella = alturaSubida / escalones;
        float zIni = 14.3f;
        float zFin = 18.4f;
        float huella = (zFin - zIni) / escalones;
        float xCentro = 29.85f;
        float ancho = 2.45f;

        for (int i = 0; i < escalones; i++)
        {
            float ySup = (i + 1) * contrahuella;
            float zc = zIni + (i + 0.5f) * huella;
            CrearCaja($"EscTecho_Pel_{i + 1:00}", g.transform, new Vector3(xCentro, ySup - contrahuella * 0.5f, zc), new Vector3(ancho, contrahuella, huella + 0.03f), matGranitoEsc, true);
        }

        // Descansillo superior frente a la puerta del techo (Z: 18.4..20.8)
        CrearCaja("EscTecho_Descansillo", g.transform, new Vector3(xCentro, alturaSubida - 0.12f, 19.6f), new Vector3(ancho + 0.15f, 0.24f, 2.4f), matGranitoEsc, true);

        // Barandales laterales inclinados con pasamanos de madera oscura (Foto 2)
        float[] xsBar = { xCentro - ancho * 0.48f, xCentro + ancho * 0.48f };
        foreach (float xb in xsBar)
        {
            for (int p = 0; p <= 3; p++)
            {
                float t = p / 3f;
                Vector3 posP = Vector3.Lerp(new Vector3(xb, 0f, zIni), new Vector3(xb, alturaSubida, zFin), t);
                CrearCaja($"EscTecho_Poste_{xb:0.0}_{p}", g.transform, posP + Vector3.up * 0.52f, new Vector3(0.05f, 0.96f, 0.05f), matAluminio, false);
            }
            Vector3 pA = new Vector3(xb, 0.98f, zIni);
            Vector3 pB = new Vector3(xb, alturaSubida + 0.98f, zFin);
            GameObject pas = CrearCaja($"EscTecho_Pasamanos_{xb:0.0}", g.transform, (pA + pB) * 0.5f, new Vector3(0.11f, 0.09f, Vector3.Distance(pA, pB)), matMaderaOscura, false);
            pas.transform.localRotation = Quaternion.LookRotation((pB - pA).normalized);
        }

        // Baranda oscura horizontal al borde izquierdo del arranque (Foto 2)
        CrearCaja("Baranda_Borde_Izq_Sup", g.transform, new Vector3(28.25f, 1.02f, 14.0f), new Vector3(0.10f, 0.12f, 0.65f), matMaderaOscura, true);

        // PUERTA METÁLICA CERRADA arriba al techo (con Collider sólido para que nadie pase al techo!)
        CrearCaja("Puerta_Techo_Marco", g.transform, new Vector3(xCentro, alturaSubida + 1.05f, 20.68f), new Vector3(1.55f, 2.15f, 0.16f), matAluminio, true);
        CrearCaja("Puerta_Techo_Hoja_Cerrada", g.transform, new Vector3(xCentro, alturaSubida + 1.02f, 20.62f), new Vector3(1.38f, 2.02f, 0.08f), matMetalGris, true);
        CrearCaja("Puerta_Techo_Manija", g.transform, new Vector3(xCentro + 0.48f, alturaSubida + 0.96f, 20.55f), new Vector3(0.12f, 0.05f, 0.08f), matPcNegro, false);
        CrearEtiqueta("Txt_Puerta_Techo", g.transform, "ACCESO TECHO\nCERRADO", new Vector3(xCentro, alturaSubida + 1.48f, 20.54f), 0f, 1.1f, new Color(0.85f, 0.15f, 0.12f));

        // Placa azul "PISO #4" y cámara domo a la derecha de la escalera (Foto 2)
        CrearCaja("Placa_Piso4_Sup", g.transform, new Vector3(31.8f, 2.42f, 11.30f), new Vector3(0.55f, 0.24f, 0.03f), matPlacaAzulAula, false);
        CrearEtiqueta("Txt_Piso4", g.transform, "PISO #4", new Vector3(31.8f, 2.42f, 11.27f), 0f, 1.0f, Color.white);
        GameObject cam = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cam.name = "Camara_Domo_P4";
        cam.transform.SetParent(g.transform, false);
        cam.transform.localPosition = new Vector3(31.4f, 2.85f, 11.35f);
        cam.transform.localScale = new Vector3(0.18f, 0.12f, 0.18f);
        if (cam.TryGetComponent<Collider>(out var cc)) Object.DestroyImmediate(cc);
        cam.GetComponent<Renderer>().sharedMaterial = matPcNegro;
    }

    // =========================================================================
    // COMPONENTES REUTILIZABLES DE MOBILIARIO
    // =========================================================================

    static void ConstruirFrenteClase(Transform padre, float xPared, float zCentro, float fondoZ, bool mirarMasX)
    {
        float dir = mirarMasX ? 1f : -1f;
        float offsetPizarra = Mathf.Min(1.55f, fondoZ * 0.22f);

        // Pizarra acrílica blanca con marco de aluminio (lado sur/izq del frente)
        CrearCaja("Pizarra_Marco", padre, new Vector3(xPared, 1.65f, zCentro - offsetPizarra), new Vector3(0.05f, 1.25f, 2.50f), matAluminio, false);
        CrearCaja("Pizarra_Blanca", padre, new Vector3(xPared + dir * 0.02f, 1.65f, zCentro - offsetPizarra), new Vector3(0.03f, 1.15f, 2.40f), matPizarra, false);

        // Área de proyección + proyector montado arriba (lado norte/der del frente, Fotos 2 y 4)
        CrearCaja("Pantalla_Proyector", padre, new Vector3(xPared + dir * 0.02f, 1.70f, zCentro + offsetPizarra), new Vector3(0.03f, 1.35f, 2.05f), matProyeccion, false);
        CrearCaja("Proyector_Brazo", padre, new Vector3(xPared + dir * 0.35f, 2.75f, zCentro + offsetPizarra), new Vector3(0.65f, 0.06f, 0.08f), matMetalGris, false);
        CrearCaja("Proyector_Cuerpo", padre, new Vector3(xPared + dir * 0.65f, 2.70f, zCentro + offsetPizarra), new Vector3(0.28f, 0.12f, 0.32f), matMesaBlanca, false);
        // Parlante pequeño junto al proyector
        CrearCaja("Parlante_Aula", padre, new Vector3(xPared + dir * 0.08f, 2.72f, zCentro + offsetPizarra - 1.25f), new Vector3(0.14f, 0.24f, 0.16f), matPcNegro, false);
    }

    static void CrearPupitreConSilla(Transform padre, string nombre, Vector3 pos, float rotY, float anchoMesa, float fondoMesa)
    {
        GameObject go = CrearGrupo(nombre, padre, pos);
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

        // Mesa blanca con patas metálicas grises (Foto 1)
        CrearCaja("Tablero", go.transform, new Vector3(0f, 0.74f, 0f), new Vector3(anchoMesa, 0.04f, fondoMesa), matMesaBlanca, true);
        CrearCaja("Pata_I", go.transform, new Vector3(-anchoMesa * 0.42f, 0.36f, 0f), new Vector3(0.04f, 0.72f, fondoMesa * 0.8f), matMetalGris, false);
        CrearCaja("Pata_D", go.transform, new Vector3(anchoMesa * 0.42f, 0.36f, 0f), new Vector3(0.04f, 0.72f, fondoMesa * 0.8f), matMetalGris, false);

        // Silla azul detrás de la mesa (-Z en local)
        CrearSillaSimple(go.transform, "Silla", new Vector3(0f, 0f, -fondoMesa * 0.82f), 0f);
    }

    static void CrearSillaSimple(Transform padre, string nombre, Vector3 pos, float rotY)
    {
        GameObject s = CrearGrupo(nombre, padre, pos);
        s.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        CrearCaja("Asiento", s.transform, new Vector3(0f, 0.44f, 0f), new Vector3(0.42f, 0.04f, 0.40f), matSillaAzul, false);
        CrearCaja("Respaldo", s.transform, new Vector3(0f, 0.72f, -0.18f), new Vector3(0.42f, 0.34f, 0.04f), matSillaAzul, false);
        CrearCaja("Base", s.transform, new Vector3(0f, 0.22f, 0f), new Vector3(0.38f, 0.44f, 0.36f), matMetalGris, false);
    }

    static void CrearSillaAuditorioConPaleta(Transform padre, string nombre, Vector3 pos, float rotY = -90f)
    {
        GameObject s = CrearGrupo(nombre, padre, pos);
        s.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        CrearCaja("Asiento", s.transform, new Vector3(0f, 0.45f, 0f), new Vector3(0.48f, 0.05f, 0.46f), matSillaAzul, true);
        CrearCaja("Respaldo", s.transform, new Vector3(0f, 0.74f, -0.21f), new Vector3(0.48f, 0.36f, 0.05f), matSillaAzul, false);
        // Paleta abatible blanca a la derecha (Foto 6)
        CrearCaja("Paleta", s.transform, new Vector3(0.24f, 0.68f, 0.20f), new Vector3(0.30f, 0.03f, 0.42f), matMesaBlanca, false);
        CrearCaja("Patas", s.transform, new Vector3(0f, 0.22f, 0f), new Vector3(0.44f, 0.44f, 0.42f), matMetalGris, false);
    }

    static void CrearEstacionPC(Transform padre, string nombre, Vector3 posBaseMesa)
    {
        GameObject pc = CrearGrupo(nombre, padre, posBaseMesa);
        // Monitor mirando hacia +X (donde está el estudiante sentado)
        CrearCaja("Monitor_Pie", pc.transform, new Vector3(-0.14f, 0.06f, -0.05f), new Vector3(0.12f, 0.12f, 0.14f), matPcNegro, false);
        CrearCaja("Monitor_Marco", pc.transform, new Vector3(-0.16f, 0.28f, -0.05f), new Vector3(0.04f, 0.32f, 0.50f), matPcNegro, false);
        CrearCaja("Monitor_Pantalla", pc.transform, new Vector3(-0.135f, 0.28f, -0.05f), new Vector3(0.01f, 0.28f, 0.46f), matPantallaEncendida, false);
        // Torre/Case negro al costado (Foto 3 y 4)
        CrearCaja("CPU_Torre", pc.transform, new Vector3(-0.04f, 0.21f, 0.34f), new Vector3(0.42f, 0.42f, 0.18f), matPcNegro, false);
        // Teclado
        CrearCaja("Teclado", pc.transform, new Vector3(0.14f, 0.015f, -0.05f), new Vector3(0.16f, 0.02f, 0.42f), matPcNegro, false);
    }

    static void CrearEstacionMac(Transform padre, string nombre, Vector3 posBaseMesa)
    {
        GameObject mac = CrearGrupo(nombre, padre, posBaseMesa);
        // Pie de aluminio en L característico del iMac (foto)
        CrearCaja("iMac_Base", mac.transform, new Vector3(-0.12f, 0.008f, 0f), new Vector3(0.18f, 0.015f, 0.14f), matAluminio, false);
        CrearCaja("iMac_Cuello", mac.transform, new Vector3(-0.17f, 0.09f, 0f), new Vector3(0.02f, 0.16f, 0.10f), matAluminio, false);

        // Cuerpo ultradelgado blanco/plateado del iMac mirando hacia +X
        CrearCaja("iMac_Chasis", mac.transform, new Vector3(-0.14f, 0.29f, 0f), new Vector3(0.024f, 0.38f, 0.56f), matMacBlanco, false);
        // Pantalla frontal con borde blanco inferior (mentón del iMac)
        CrearCaja("iMac_Pantalla", mac.transform, new Vector3(-0.126f, 0.31f, 0f), new Vector3(0.008f, 0.31f, 0.52f), matPantallaMac, false);
        // Parte trasera blanca con texto "hello" (como los iMac nuevos de la foto)
        CrearEtiqueta("iMac_Back_Hello", mac.transform, "hello", new Vector3(-0.155f, 0.30f, 0f), 90f, 0.75f, new Color(0.42f, 0.45f, 0.48f));

        // Magic Keyboard blanco + Magic Mouse blanco + fuente blanca sobre la mesa
        CrearCaja("Magic_Keyboard", mac.transform, new Vector3(0.11f, 0.008f, -0.04f), new Vector3(0.12f, 0.014f, 0.30f), matMacBlanco, false);
        CrearCaja("Magic_Mouse", mac.transform, new Vector3(0.11f, 0.008f, 0.18f), new Vector3(0.10f, 0.014f, 0.06f), matMacBlanco, false);
        CrearCaja("Adaptador_Blanco", mac.transform, new Vector3(-0.02f, 0.018f, 0.21f), new Vector3(0.09f, 0.032f, 0.09f), matMacBlanco, false);
    }

    static void CrearCortina(Transform padre, string nombre, Vector3 centro, float ancho, float alto, bool aLoLargoDeX, Material mat)
    {
        Vector3 escala = aLoLargoDeX
            ? new Vector3(ancho, alto, 0.06f)
            : new Vector3(0.06f, alto, ancho);
        CrearCaja(nombre, padre, centro, escala, mat, false);
    }

    static void CrearVentiladorTecho(Transform padre, Vector3 pos)
    {
        GameObject v = CrearGrupo("Ventilador_Techo", padre, pos);
        CrearCaja("Tubo", v.transform, new Vector3(0f, 0.12f, 0f), new Vector3(0.06f, 0.25f, 0.06f), matMesaBlanca, false);
        CrearCaja("Aspa_1", v.transform, Vector3.zero, new Vector3(1.15f, 0.03f, 0.14f), matMesaBlanca, false);
        CrearCaja("Aspa_2", v.transform, Vector3.zero, new Vector3(0.14f, 0.03f, 1.15f), matMesaBlanca, false);
    }

    static void ConfigurarPuertaGiratoria(GameObject pivote, float angCerrar, float angAbrir, bool abiertaInicio)
    {
        NavMeshModifier mod = pivote.AddComponent<NavMeshModifier>();
        mod.ignoreFromBuild = true;
        mod.applyToChildren = true;

        pivote.transform.localRotation = Quaternion.Euler(0f, abiertaInicio ? angAbrir : angCerrar, 0f);
        PuertaInteractiva p = pivote.AddComponent<PuertaInteractiva>();
        SerializedObject so = new SerializedObject(p);
        so.FindProperty("tipo").enumValueIndex = (int)PuertaInteractiva.TipoMovimiento.Giratoria;
        so.FindProperty("abiertaAlInicio").boolValue = abiertaInicio;
        so.FindProperty("anguloCerrada").floatValue = angCerrar;
        so.FindProperty("anguloAbierta").floatValue = angAbrir;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject CrearGrupo(string nombre, Transform padre, Vector3? posLocal = null)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        if (posLocal.HasValue) go.transform.localPosition = posLocal.Value;
        return go;
    }

    static GameObject CrearCaja(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat, bool conCollider)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localScale = escala;
        if (mat != null && go.TryGetComponent<Renderer>(out var r)) r.sharedMaterial = mat;
        if (!conCollider && go.TryGetComponent<Collider>(out var c)) Object.DestroyImmediate(c);
        return go;
    }

    static void CrearEtiqueta(string nombre, Transform padre, string texto, Vector3 pos, float rotY, float tam, Color color)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.fontSize = tam;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.rectTransform.sizeDelta = new Vector2(4f, 1.2f);
    }

    static Material ObtenerOCrear(string nombre, Color color, float metallic = 0f, float smoothness = 0.25f, Color? emision = null)
    {
        if (!AssetDatabase.IsValidFolder(CarpetaMat))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materiales"))
                AssetDatabase.CreateFolder("Assets", "Materiales");
            AssetDatabase.CreateFolder("Assets/Materiales", "Edificio");
        }

        string ruta = $"{CarpetaMat}/{nombre}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        mat = new Material(shader);
        mat.color = color;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        if (emision.HasValue && mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emision.Value);
        }
        AssetDatabase.CreateAsset(mat, ruta);
        return mat;
    }

    static Material ObtenerOCrearVidrio(string nombre, Color color)
    {
        if (!AssetDatabase.IsValidFolder(CarpetaMat))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materiales"))
                AssetDatabase.CreateFolder("Assets", "Materiales");
            AssetDatabase.CreateFolder("Assets/Materiales", "Edificio");
        }

        string ruta = $"{CarpetaMat}/{nombre}.mat";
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
