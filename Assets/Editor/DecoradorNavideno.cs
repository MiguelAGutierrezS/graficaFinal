using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Decora todos los pasillos, aulas, laboratorios, oficinas y vestíbulos con adornos navideños:
/// - Árboles de Navidad iluminados con esferas, estrella y regalos en los 5 niveles.
/// - Guirnaldas con luces de colores y lazos rojos en todos los pasillos.
/// - Coronas navideñas en aulas, laboratorios, oficinas y ascensores.
/// </summary>
public static class DecoradorNavideno
{
    const float PasoPiso = 3.70f;
    const string CarpetaMat = "Assets/Materiales/Navidad";

    static Material matPino, matRojo, matDorado, matLuzRoja, matLuzVerde, matLuzAzul, matLuzDorada, matBlanco;

    public static void DecorarEdificioCompleto(Transform raizEdificio)
    {
        CargarMateriales();
        GameObject root = CrearGrupo("Decoracion_Navidena", raizEdificio);
        NavMeshModifier mod = root.AddComponent<NavMeshModifier>();
        mod.ignoreFromBuild = true;
        mod.applyToChildren = true;

        // 1. Planta Baja (Y = 0.00): Árbol principal + luces navideñas en TODA la Planta Baja + pasillo Biblioteca + coronas
        CrearArbolNavidad("Arbol_Navidad_PB_Lobby", root.transform, new Vector3(23.0f, 0f, 12.2f), 1.25f);
        CrearGuirnaldaPasillo("Guirnalda_PB_PasilloBib", root.transform, 38.0f, 75.0f, 0f, 4.0f, 3.22f);
        CrearGuirnaldaPasillo("Guirnalda_PB_ZonaOeste_Sur", root.transform, 3.0f, 34.0f, 0f, 3.2f, 3.22f);
        CrearGuirnaldaPasillo("Guirnalda_PB_ZonaOeste_Centro", root.transform, 3.0f, 34.0f, 0f, 9.6f, 3.22f);
        CrearGuirnaldaPasillo("Guirnalda_PB_Portal", root.transform, 1.5f, 18.0f, 0f, 15.2f, 3.22f);
        CrearCorona("Corona_PB_Asc1", root.transform, new Vector3(27.4f, 2.95f, 7.56f), 0f);
        CrearCorona("Corona_PB_Asc2", root.transform, new Vector3(31.5f, 2.95f, 7.56f), 0f);

        // Luces de Navidad en las escaleras de todos los niveles (PB->P1, P1->P2, P2->P3, P3->P4)
        for (int esc = 0; esc < 4; esc++)
        {
            CrearLucesEscalera($"Luces_Navidad_Escalera_P{esc}", root.transform, esc * PasoPiso);
        }

        // 2. Pisos 1, 2, 3 y 4
        for (int p = 1; p <= 4; p++)
        {
            float y = p * PasoPiso;
            GameObject gp = CrearGrupo($"Navidad_Piso_{p}", root.transform, new Vector3(0f, y, 0f));

            // Árbol de Navidad junto a las escaleras/ascensores en cada piso
            CrearArbolNavidad($"Arbol_Navidad_P{p}", gp.transform, new Vector3(24.0f, 0f, 10.6f), 0.95f);

            // En Primer Piso también un árbol en la terraza/azotea
            if (p == 1)
                CrearArbolNavidad("Arbol_Navidad_Terraza", gp.transform, new Vector3(14.8f, 0f, 9.4f), 1.1f);

            // En Cuarto Piso también un árbol en el Salón Auditorio
            if (p == 4)
                CrearArbolNavidad("Arbol_Navidad_Auditorio", gp.transform, new Vector3(16.8f, 0f, 2.4f), 1.05f);

            // Guirnaldas colgantes con luces de colores a lo largo de todo el pasillo central (Z = 9.4)
            // En Piso 2 y 3 salta la zona del derrumbe (X = 51..58)
            if (p == 2 || p == 3)
            {
                CrearGuirnaldaPasillo($"Guirnalda_P{p}_Oeste", gp.transform, 21.0f, 50.0f, 0f, 9.4f, 3.22f);
                CrearGuirnaldaPasillo($"Guirnalda_P{p}_Este", gp.transform, 59.0f, 76.0f, 0f, 9.4f, 3.22f);
            }
            else
            {
                CrearGuirnaldaPasillo($"Guirnalda_P{p}", gp.transform, 21.0f, 76.0f, 0f, 9.4f, 3.22f);
            }

            // Coronas navideñas sobre los ascensores
            CrearCorona($"Corona_Asc1_P{p}", gp.transform, new Vector3(27.8f, 2.95f, 7.56f), 0f);
            CrearCorona($"Corona_Asc2_P{p}", gp.transform, new Vector3(31.0f, 2.95f, 7.56f), 0f);

            // Coronas navideñas en las entradas de aulas/laboratorios/oficinas a ambos lados del pasillo
            float[] xsNorte = { 40.9f, 44.7f, 63.7f };
            foreach (float x in xsNorte)
                CrearCorona($"Corona_N_{p}_{x:0}", gp.transform, new Vector3(x, 2.48f, 11.24f), 0f);

            float[] xsSur = { 43.1f, 46.9f, 65.9f, 69.9f };
            foreach (float x in xsSur)
                CrearCorona($"Corona_S_{p}_{x:0}", gp.transform, new Vector3(x, 2.48f, 7.56f), 180f);

            // Guirnaldas y adornos navideños DENTRO de las aulas y laboratorios (sobre la pizarra de cada salón)
            float[] xsFrenteAulasN = { 31.8f, 53.8f, 54.6f };
            foreach (float x in xsFrenteAulasN)
                CrearAdornoInteriorSalon($"AdornoSalon_N_{p}_{x:0}", gp.transform, new Vector3(x, 2.42f, 16.2f));

            float[] xsFrenteAulasS = { 34.0f, 56.0f, 56.8f, 75.7f };
            foreach (float x in xsFrenteAulasS)
                CrearAdornoInteriorSalon($"AdornoSalon_S_{p}_{x:0}", gp.transform, new Vector3(x, 2.42f, 3.7f));

            // En pisos 2 y 3 también en las oficinas administrativas
            if (p == 2 || p == 3)
            {
                CrearArbolNavidad($"Arbol_AdminN_P{p}", gp.transform, new Vector3(17.5f, 0f, 19.6f), 0.72f);
                CrearArbolNavidad($"Arbol_AdminS_P{p}", gp.transform, new Vector3(17.5f, 0f, 1.4f), 0.72f);
            }
        }
    }

    static void CrearArbolNavidad(string nombre, Transform padre, Vector3 pos, float escala)
    {
        GameObject a = CrearGrupo(nombre, padre, pos);
        a.transform.localScale = Vector3.one * escala;

        // Tronco / maceta roja
        CrearCaja("Maceta_Roja", a.transform, new Vector3(0f, 0.22f, 0f), new Vector3(0.46f, 0.44f, 0.46f), matRojo);

        // 4 niveles de follaje piramidal de pino
        float[] anchos = { 1.35f, 1.05f, 0.76f, 0.45f };
        float[] ys = { 0.72f, 1.18f, 1.60f, 1.98f };
        for (int i = 0; i < anchos.Length; i++)
        {
            CrearCaja($"Copa_{i}", a.transform, new Vector3(0f, ys[i], 0f), new Vector3(anchos[i], 0.44f, anchos[i]), matPino);
            // Esferas luminosas en las 4 esquinas de cada nivel
            float d = anchos[i] * 0.48f;
            Material[] luces = { matLuzRoja, matLuzDorada, matLuzAzul, matLuzVerde };
            Vector3[] esq = { new Vector3(d, ys[i] - 0.08f, d), new Vector3(-d, ys[i] - 0.08f, d), new Vector3(d, ys[i] - 0.08f, -d), new Vector3(-d, ys[i] - 0.08f, -d) };
            for (int e = 0; e < 4; e++)
                CrearEsfera($"Esfera_{i}_{e}", a.transform, esq[e], 0.11f, luces[(i + e) % luces.Length]);
        }

        // Estrella dorada luminosa en la punta
        CrearCaja("Estrella_Punta", a.transform, new Vector3(0f, 2.34f, 0f), new Vector3(0.24f, 0.24f, 0.08f), matLuzDorada).transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

        // 3 cajas de regalos al pie del árbol
        CrearCaja("Regalo_1", a.transform, new Vector3(0.48f, 0.16f, 0.35f), new Vector3(0.32f, 0.32f, 0.32f), matRojo);
        CrearCaja("Regalo_2", a.transform, new Vector3(-0.46f, 0.14f, 0.40f), new Vector3(0.28f, 0.28f, 0.34f), matDorado);
        CrearCaja("Regalo_3", a.transform, new Vector3(0.10f, 0.13f, -0.52f), new Vector3(0.36f, 0.26f, 0.26f), matLuzAzul);
    }

    static void CrearGuirnaldaPasillo(string nombre, Transform padre, float xMin, float xMax, float yBase, float zCentro, float yAlto)
    {
        GameObject g = CrearGrupo(nombre, padre);
        Material[] luces = { matLuzRoja, matLuzDorada, matLuzVerde, matLuzAzul };
        int idx = 0;

        // Tramos transversales festivos cada 5.5m cruzando el pasillo con focos de colores y lazo rojo al centro
        for (float x = xMin; x <= xMax; x += 5.5f)
        {
            CrearCaja($"Guirnalda_H_{x:0}", g.transform, new Vector3(x, yBase + yAlto, zCentro), new Vector3(0.14f, 0.14f, 3.65f), matPino);
            CrearCaja($"Lazo_Centro_{x:0}", g.transform, new Vector3(x, yBase + yAlto - 0.10f, zCentro), new Vector3(0.22f, 0.18f, 0.28f), matRojo);
            for (int f = -2; f <= 2; f++)
            {
                if (f == 0) continue;
                CrearEsfera($"Foco_{x:0}_{f}", g.transform, new Vector3(x, yBase + yAlto - 0.11f, zCentro + f * 0.72f), 0.09f, luces[(idx++) % luces.Length]);
            }
        }
    }

    static void CrearLucesEscalera(string nombre, Transform padre, float yBase)
    {
        GameObject g = CrearGrupo(nombre, padre, new Vector3(0f, yBase, 0f));
        Material[] luces = { matLuzRoja, matLuzDorada, matLuzVerde, matLuzAzul };
        float mediaAltura = PasoPiso * 0.5f;

        // Tramo 1 (Este: X = 28.32, sube de Z = 14.2 a 18.2, Y = 1.05 -> mediaAltura + 1.05)
        for (int i = 0; i <= 7; i++)
        {
            float t = i / 7f;
            Vector3 p1 = Vector3.Lerp(new Vector3(28.32f, 1.08f, 14.2f), new Vector3(28.32f, mediaAltura + 1.08f, 18.2f), t);
            CrearEsfera($"Luz_T1_{i}", g.transform, p1, 0.10f, luces[i % luces.Length]);

            // Tramo 2 (Oeste: X = 28.08, sube de Z = 18.2 a 14.2, Y = mediaAltura + 1.05 -> PasoPiso + 1.05)
            Vector3 p2 = Vector3.Lerp(new Vector3(28.08f, mediaAltura + 1.08f, 18.2f), new Vector3(28.08f, PasoPiso + 1.08f, 14.2f), t);
            CrearEsfera($"Luz_T2_{i}", g.transform, p2, 0.10f, luces[(i + 2) % luces.Length]);
        }

        // Guirnalda con focos en el techo sobre el descanso intermedio
        CrearCaja("Guirnalda_Descanso", g.transform, new Vector3(28.2f, mediaAltura + 2.85f, 19.6f), new Vector3(5.6f, 0.14f, 0.14f), matPino);
        for (int i = 0; i < 6; i++)
        {
            float x = Mathf.Lerp(25.8f, 30.6f, i / 5f);
            CrearEsfera($"Luz_Desc_{i}", g.transform, new Vector3(x, mediaAltura + 2.74f, 19.6f), 0.11f, luces[i % luces.Length]);
        }
    }

    static void CrearCorona(string nombre, Transform padre, Vector3 pos, float rotY)
    {
        GameObject c = CrearGrupo(nombre, padre, pos);
        c.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        CrearCaja("Aro_Sup", c.transform, new Vector3(0f, 0.18f, 0f), new Vector3(0.36f, 0.10f, 0.08f), matPino);
        CrearCaja("Aro_Inf", c.transform, new Vector3(0f, -0.18f, 0f), new Vector3(0.36f, 0.10f, 0.08f), matPino);
        CrearCaja("Aro_Izq", c.transform, new Vector3(-0.18f, 0f, 0f), new Vector3(0.10f, 0.36f, 0.08f), matPino);
        CrearCaja("Aro_Der", c.transform, new Vector3(0.18f, 0f, 0f), new Vector3(0.10f, 0.36f, 0.08f), matPino);
        CrearCaja("Lazo_Rojo", c.transform, new Vector3(0f, 0.21f, -0.04f), new Vector3(0.18f, 0.12f, 0.06f), matRojo);
        CrearEsfera("Bola_I", c.transform, new Vector3(-0.16f, -0.12f, -0.04f), 0.07f, matLuzDorada);
        CrearEsfera("Bola_D", c.transform, new Vector3(0.16f, -0.12f, -0.04f), 0.07f, matLuzRoja);
    }

    static void CrearAdornoInteriorSalon(string nombre, Transform padre, Vector3 pos)
    {
        GameObject a = CrearGrupo(nombre, padre, pos);
        // Guirnalda verde con 3 esferas brillantes encima de la pizarra
        CrearCaja("Rama_Pizarra", a.transform, Vector3.zero, new Vector3(0.10f, 0.12f, 2.6f), matPino);
        CrearEsfera("Bola_1", a.transform, new Vector3(0f, -0.08f, -0.85f), 0.09f, matLuzRoja);
        CrearEsfera("Bola_2", a.transform, new Vector3(0f, -0.08f, 0f), 0.09f, matLuzDorada);
        CrearEsfera("Bola_3", a.transform, new Vector3(0f, -0.08f, 0.85f), 0.09f, matLuzVerde);
    }

    static void CargarMateriales()
    {
        if (!AssetDatabase.IsValidFolder(CarpetaMat))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materiales")) AssetDatabase.CreateFolder("Assets", "Materiales");
            AssetDatabase.CreateFolder("Assets/Materiales", "Navidad");
        }
        matPino = ObtenerMat("Mat_Nav_Pino", new Color(0.08f, 0.36f, 0.12f), 0f, 0.15f);
        matRojo = ObtenerMat("Mat_Nav_Rojo", new Color(0.84f, 0.10f, 0.12f), 0.1f, 0.4f);
        matDorado = ObtenerMat("Mat_Nav_Dorado", new Color(0.92f, 0.72f, 0.16f), 0.65f, 0.75f);
        matBlanco = ObtenerMat("Mat_Nav_Blanco", new Color(0.96f, 0.96f, 0.98f), 0f, 0.3f);

        matLuzRoja = ObtenerMat("Mat_Nav_LuzRoja", new Color(1.0f, 0.18f, 0.15f), 0f, 0.8f, new Color(1.4f, 0.18f, 0.15f));
        matLuzVerde = ObtenerMat("Mat_Nav_LuzVerde", new Color(0.18f, 0.95f, 0.25f), 0f, 0.8f, new Color(0.18f, 1.3f, 0.25f));
        matLuzAzul = ObtenerMat("Mat_Nav_LuzAzul", new Color(0.20f, 0.65f, 1.0f), 0f, 0.8f, new Color(0.20f, 0.75f, 1.4f));
        matLuzDorada = ObtenerMat("Mat_Nav_LuzDorada", new Color(1.0f, 0.86f, 0.22f), 0f, 0.8f, new Color(1.5f, 1.15f, 0.22f));
    }

    static Material ObtenerMat(string nombre, Color c, float met, float sm, Color? emision = null)
    {
        string ruta = $"{CarpetaMat}/{nombre}.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m != null) return m;
        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        m = new Material(sh);
        m.color = c;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", met);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", sm);
        if (emision.HasValue && m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emision.Value);
        }
        AssetDatabase.CreateAsset(m, ruta);
        return m;
    }

    static GameObject CrearGrupo(string nombre, Transform padre, Vector3? pos = null)
    {
        GameObject g = new GameObject(nombre);
        g.transform.SetParent(padre, false);
        if (pos.HasValue) g.transform.localPosition = pos.Value;
        return g;
    }

    static GameObject CrearCaja(string nombre, Transform padre, Vector3 pos, Vector3 esc, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = nombre;
        g.transform.SetParent(padre, false);
        g.transform.localPosition = pos;
        g.transform.localScale = esc;
        if (g.TryGetComponent<Collider>(out var c)) Object.DestroyImmediate(c);
        if (mat != null && g.TryGetComponent<Renderer>(out var r)) r.sharedMaterial = mat;
        return g;
    }

    static void CrearEsfera(string nombre, Transform padre, Vector3 pos, float diam, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        g.name = nombre;
        g.transform.SetParent(padre, false);
        g.transform.localPosition = pos;
        g.transform.localScale = Vector3.one * diam;
        if (g.TryGetComponent<Collider>(out var c)) Object.DestroyImmediate(c);
        if (mat != null && g.TryGetComponent<Renderer>(out var r)) r.sharedMaterial = mat;
    }
}
