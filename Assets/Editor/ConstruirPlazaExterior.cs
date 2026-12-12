using System.IO;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Recrea la plaza exterior al lado Norte del edificio (Z > 21, a la izquierda mirando la entrada principal),
/// la zona de mesas con tablero de ajedrez y palmeras frente a la salida de la plaza (X: 71..88),
/// la cancha de fútbol con alambrado alto y reflectores detrás de la plaza,
/// y el pasillo de la parte trasera del edificio (X: 82..91, Z: 0..22).
/// </summary>
public static class ConstruirPlazaExterior
{
    const float AnchoEdificio = 82.0f;
    const float FondoEdificio = 21.0f;
    const string CarpetaMat = "Assets/Materiales/Plaza";

    static Material matAdoquin, matBaldosaGris, matPasto, matConcreto, matConcretoOsc;
    static Material matTerracota, matLadrilloMesa, matAjedrez, matMallaCancha, matCanchaCesped;
    static Material matPosteNegro, matLuminaria, matTronco, matFollaje, matFollajeOsc, matPalmeraHoja;
    static Material matEdificioViejo, matVidrioViejo, matMetalBlanco, matAntenaAzul;
    static Material matBasuraAmarillo, matBasuraRojo, matBasuraBlanco, matRiesgoAmarillo;

    public static void ConstruirPlazaYParteTrasera(Transform raizEdificio)
    {
        CargarMateriales();

        GameObject plazaRoot = CrearGrupo("Plaza_Y_ParteTrasera", raizEdificio);

        // 1. Pisos principales: adoquines, acceso embaldosado, franjas de pasto y parte trasera
        ConstruirPisosYVeredas(plazaRoot.transform);

        // 2. Bancas largas de concreto y cerámica terracota a ambos lados de la plaza
        ConstruirBancasPlaza(plazaRoot.transform);

        // 3. Zona de mesas con tablero de ajedrez (1 bajo árbol + 5 en zona de ajedrez) y palmeras
        ConstruirZonaMesasAjedrez(plazaRoot.transform);

        // 4. Árboles frondosos, palmeras y jardineras cuadradas de concreto
        ConstruirVegetacionYJardineras(plazaRoot.transform);

        // 5. Postes de iluminación negros a lo largo de la plaza y parte trasera
        ConstruirFarolas(plazaRoot.transform);

        // 6. Cancha de fútbol detrás de la plaza con murete, alambrado alto y reflectores
        ConstruirCanchaYAlambrado(plazaRoot.transform);

        // 7. Parte trasera del edificio (X > 82): plataforma, caseta, basureros, pabellón vecino
        ConstruirParteTraseraYEdificioVecino(plazaRoot.transform);

        // 8. Detalles de fachada Norte (aires acondicionados, antena azul, tablero eléctrico)
        ConstruirDetallesFachadaNorte(plazaRoot.transform);

        // 9. Entrada principal Oeste con rampa verde, explanada de adoquines, canal y puente con barandas (Fotos 3 y 4)
        ConstruirEntradaPrincipalConPuente(plazaRoot.transform);
    }

    static void ConstruirPisosYVeredas(Transform padre)
    {
        GameObject pisos = CrearGrupo("Pisos_Plaza", padre);

        // Gran base de pasto bajo toda la plaza y alrededor (Z: 21..40, X: -6..92)
        CrearCaja("Base_Pasto_Plaza", pisos.transform,
            new Vector3(43.0f, -0.11f, 30.5f), new Vector3(98.0f, 0.20f, 19.0f), matPasto, true);

        // Explanada principal de adoquines rojos/terracota (Z: 25.0..36.6, X: -4.5..88.5)
        CrearCaja("Adoquin_Plaza_Principal", pisos.transform,
            new Vector3(42.0f, -0.09f, 30.8f), new Vector3(93.0f, 0.20f, 11.6f), matAdoquin, true);

        // Conexión de adoquines junto a la entrada principal Oeste (Foto 2: X: -4.5..12.0, Z: 14.0..25.5)
        CrearCaja("Adoquin_Entrada_Oeste", pisos.transform,
            new Vector3(3.75f, -0.09f, 20.0f), new Vector3(16.5f, 0.20f, 11.0f), matAdoquin, true);

        // Acceso de baldosa gris saliendo por la entrada a la plaza (Fotos 3 y 5: X: 71.0..76.2, Z: 21.0..24.8)
        CrearCaja("Baldosa_Entrada_Plaza", pisos.transform,
            new Vector3(73.6f, -0.085f, 22.9f), new Vector3(5.2f, 0.20f, 3.8f), matBaldosaGris, true);

        // Zona adoquinada junto a los basureros / baño y salida a ajedrez (X: 76.2..88.5, Z: 21.0..25.2)
        CrearCaja("Adoquin_Zona_Ajedrez_Sur", pisos.transform,
            new Vector3(82.35f, -0.09f, 23.1f), new Vector3(12.3f, 0.20f, 4.2f), matAdoquin, true);

        // Pasillo adoquinado de la parte trasera (Foto 7: X: 82.0..88.8, Z: -1.0..21.2)
        CrearCaja("Adoquin_Parte_Trasera", pisos.transform,
            new Vector3(85.4f, -0.09f, 10.1f), new Vector3(6.8f, 0.20f, 22.2f), matAdoquin, true);

        // Franja lateral de tierra/pasto junto al edificio vecino en parte trasera (X: 88.8..92.0, Z: -1..38)
        CrearCaja("Pasto_Lateral_Este", pisos.transform,
            new Vector3(90.4f, -0.11f, 18.5f), new Vector3(3.2f, 0.20f, 39.0f), matPasto, true);

        // Cordones de hormigón gris separando el pasto de los adoquines (Fotos 1, 2, 6, 7)
        CrearCaja("Cordon_Sur_Pasto", pisos.transform, new Vector3(41.5f, 0.04f, 25.0f), new Vector3(59.0f, 0.14f, 0.22f), matConcreto, false);
        CrearCaja("Cordon_Norte_Pasto", pisos.transform, new Vector3(37.0f, 0.04f, 36.65f), new Vector3(76.0f, 0.14f, 0.22f), matConcreto, false);
        CrearCaja("Cordon_Oeste_Exterior", pisos.transform, new Vector3(-4.5f, 0.05f, 25.0f), new Vector3(0.28f, 0.18f, 23.0f), matConcreto, false);
        CrearCaja("Cordon_Trasera_Este", pisos.transform, new Vector3(88.85f, 0.05f, 10.5f), new Vector3(0.24f, 0.16f, 21.5f), matConcreto, false);
        CrearCaja("Cordon_Ajedrez_Este", pisos.transform, new Vector3(88.6f, 0.05f, 30.0f), new Vector3(0.24f, 0.16f, 14.5f), matConcreto, false);

        // Tapas de registro de concreto en el pasto y piso (Fotos 1, 5, 7)
        CrearCaja("Tapa_Registro_1", pisos.transform, new Vector3(68.2f, 0.02f, 23.4f), new Vector3(0.9f, 0.06f, 0.9f), matConcreto, false);
        CrearCaja("Tapa_Registro_2", pisos.transform, new Vector3(82.5f, 0.02f, 22.5f), new Vector3(1.0f, 0.06f, 1.0f), matConcreto, false);
    }

    static void ConstruirBancasPlaza(Transform padre)
    {
        GameObject bancas = CrearGrupo("Bancas_Plaza", padre);

        // Fila Sur junto al pasto del edificio (mirando hacia la plaza +Z, Fotos 1, 3 y 6)
        float[] xsSur = { 21.0f, 35.5f, 50.0f, 64.5f };
        for (int i = 0; i < xsSur.Length; i++)
        {
            CrearBancaConcretoTerracota($"Banca_Plaza_Sur_{i + 1}", bancas.transform, new Vector3(xsSur[i], 0f, 25.05f), 0f);
        }

        // Fila Norte frente a la cancha (mirando hacia el edificio -Z, Fotos 1 y 6)
        float[] xsNorte = { 18.0f, 32.0f, 45.5f, 56.5f };
        for (int i = 0; i < xsNorte.Length; i++)
        {
            CrearBancaConcretoTerracota($"Banca_Plaza_Norte_{i + 1}", bancas.transform, new Vector3(xsNorte[i], 0f, 36.45f), 180f);
        }
    }

    static void CrearBancaConcretoTerracota(string nombre, Transform padre, Vector3 pos, float rotY)
    {
        GameObject b = CrearGrupo(nombre, padre, pos);
        b.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

        // Base sólida de hormigón gris
        CrearCaja("Base_Hormigon", b.transform, new Vector3(0f, 0.22f, 0f), new Vector3(2.45f, 0.44f, 0.62f), matConcreto, true);
        // Asiento superior de cerámica terracota
        CrearCaja("Asiento_Terracota", b.transform, new Vector3(0f, 0.46f, 0f), new Vector3(2.50f, 0.06f, 0.66f), matTerracota, false);
        // Respaldo bajo característico de ladrillo/terracota (como en Fotos 1 y 6)
        CrearCaja("Respaldo_Terracota", b.transform, new Vector3(0f, 0.66f, -0.22f), new Vector3(1.55f, 0.36f, 0.14f), matTerracota, false);
    }

    static void ConstruirZonaMesasAjedrez(Transform padre)
    {
        GameObject grupo = CrearGrupo("Mesas_Ajedrez_Plaza", padre);

        // 1 mesa bajo el árbol grande de la plaza (Fotos 1 y 6)
        CrearMesaAjedrez("Mesa_Ajedrez_Arbol", grupo.transform, new Vector3(61.5f, 0f, 33.4f), 0f);

        // 5 mesas con tablero de ajedrez en la zona "bancos donde hay juego de ajedrez" (Foto 4 y 8)
        CrearMesaAjedrez("Mesa_Ajedrez_1", grupo.transform, new Vector3(74.8f, 0f, 27.6f), 0f);
        CrearMesaAjedrez("Mesa_Ajedrez_2", grupo.transform, new Vector3(79.6f, 0f, 27.4f), 0f);
        CrearMesaAjedrez("Mesa_Ajedrez_3", grupo.transform, new Vector3(84.6f, 0f, 27.6f), 90f);
        CrearMesaAjedrez("Mesa_Ajedrez_4", grupo.transform, new Vector3(76.8f, 0f, 32.8f), 0f);
        CrearMesaAjedrez("Mesa_Ajedrez_5", grupo.transform, new Vector3(83.2f, 0f, 33.2f), 0f);
    }

    static void CrearMesaAjedrez(string nombre, Transform padre, Vector3 pos, float rotY)
    {
        GameObject m = CrearGrupo(nombre, padre, pos);
        m.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

        // Pedestal central de ladrillo naranja (Foto 4)
        CrearCaja("Pedestal_Ladrillo", m.transform, new Vector3(0f, 0.37f, 0f), new Vector3(1.10f, 0.74f, 0.56f), matLadrilloMesa, true);
        // Tablero superior de mesa en cerámica terracota
        CrearCaja("Tablero_Mesa", m.transform, new Vector3(0f, 0.78f, 0f), new Vector3(1.65f, 0.10f, 0.96f), matTerracota, true);
        // Tablero de ajedrez 8x8 incrustado en el centro (Foto 4)
        CrearCaja("Tablero_Ajedrez", m.transform, new Vector3(0f, 0.835f, 0f), new Vector3(0.68f, 0.015f, 0.68f), matAjedrez, false);

        // Dos bancas bajas con hueco inferior rectangular (Foto 4)
        CrearBancaHuecaMesa("Banca_Mesa_1", m.transform, new Vector3(0f, 0f, -0.82f));
        CrearBancaHuecaMesa("Banca_Mesa_2", m.transform, new Vector3(0f, 0f, 0.82f));
    }

    static void CrearBancaHuecaMesa(string nombre, Transform padre, Vector3 posLocal)
    {
        GameObject b = CrearGrupo(nombre, padre, posLocal);
        CrearCaja("Tapa_Sup", b.transform, new Vector3(0f, 0.42f, 0f), new Vector3(1.42f, 0.09f, 0.42f), matTerracota, true);
        CrearCaja("Base_Inf", b.transform, new Vector3(0f, 0.05f, 0f), new Vector3(1.42f, 0.10f, 0.42f), matTerracota, false);
        CrearCaja("Lado_Izq", b.transform, new Vector3(-0.65f, 0.24f, 0f), new Vector3(0.12f, 0.30f, 0.40f), matTerracota, false);
        CrearCaja("Lado_Der", b.transform, new Vector3(0.65f, 0.24f, 0f), new Vector3(0.12f, 0.30f, 0.40f), matTerracota, false);
    }

    static void ConstruirVegetacionYJardineras(Transform padre)
    {
        GameObject veg = CrearGrupo("Arboles_Y_Palmeras", padre);
        NavMeshModifier mod = veg.AddComponent<NavMeshModifier>();
        mod.ignoreFromBuild = true;
        mod.applyToChildren = true;

        // Palmeras altas en jardineras cuadradas de concreto (Fotos 3, 4 y 5)
        Vector3[] posPalmeras =
        {
            new Vector3(72.6f, 0f, 24.4f), // Justo saliendo a la plaza (Fotos 3 y 5)
            new Vector3(77.4f, 0f, 25.0f), // Zona ajedrez frente (Foto 4)
            new Vector3(81.5f, 0f, 29.8f), // Zona ajedrez centro (Foto 4)
            new Vector3(73.8f, 0f, 30.8f)  // Zona ajedrez oeste (Foto 4)
        };
        for (int i = 0; i < posPalmeras.Length; i++)
        {
            CrearJardineraCuadrada($"Jardinera_Palmera_{i + 1}", veg.transform, posPalmeras[i], 1.75f);
            CrearPalmera($"Palmera_{i + 1}", veg.transform, posPalmeras[i], 8.2f + (i % 2) * 1.1f);
        }

        // Jardineras y árboles frondosos en el ingreso Oeste de la plaza (Foto 2)
        CrearJardineraCuadrada("Jardinera_Oeste_1", veg.transform, new Vector3(-1.2f, 0f, 22.8f), 2.3f);
        CrearArbolFrondoso("Arbol_Oeste_1", veg.transform, new Vector3(-1.2f, 0f, 22.8f), 4.6f, 3.2f);
        CrearJardineraCuadrada("Jardinera_Oeste_2", veg.transform, new Vector3(2.8f, 0f, 16.5f), 2.8f);
        CrearArbolFrondoso("Arbol_Oeste_2", veg.transform, new Vector3(2.8f, 0f, 16.5f), 5.4f, 3.8f);

        // Gran árbol de sombra junto a la mesa de la plaza (Fotos 1 y 6)
        CrearJardineraCuadrada("Jardinera_Arbol_Sombra", veg.transform, new Vector3(67.2f, 0f, 34.4f), 2.4f);
        CrearArbolFrondoso("Arbol_Sombra_Plaza", veg.transform, new Vector3(67.2f, 0f, 34.4f), 3.6f, 4.4f);

        // Árboles altos a lo largo de la plaza (Fotos 1, 2, 3, 6)
        CrearArbolFrondoso("Arbol_Plaza_Norte_1", veg.transform, new Vector3(13.5f, 0f, 25.0f), 6.2f, 4.2f);
        CrearArbolFrondoso("Arbol_Plaza_Norte_2", veg.transform, new Vector3(26.5f, 0f, 23.2f), 6.6f, 4.4f);
        CrearArbolFrondoso("Arbol_Plaza_Cancha_1", veg.transform, new Vector3(40.0f, 0f, 37.5f), 4.4f, 2.9f);
        CrearArbolFrondoso("Arbol_Plaza_Cancha_2", veg.transform, new Vector3(58.0f, 0f, 37.5f), 5.6f, 3.8f);
        CrearArbolFrondoso("Arbol_Plaza_Este", veg.transform, new Vector3(70.5f, 0f, 36.2f), 5.8f, 3.6f);

        // Árbol grande inclinado en la parte trasera (Foto 7)
        GameObject arbTras = CrearArbolFrondoso("Arbol_Parte_Trasera", veg.transform, new Vector3(89.6f, 0f, 17.8f), 5.0f, 3.8f);
        arbTras.transform.localRotation = Quaternion.Euler(0f, 0f, 14f);
    }

    static void CrearJardineraCuadrada(string nombre, Transform padre, Vector3 pos, float lado)
    {
        GameObject j = CrearGrupo(nombre, padre, pos);
        float m = lado * 0.5f;
        float g = 0.16f;
        CrearCaja("Borde_N", j.transform, new Vector3(0f, 0.11f, m), new Vector3(lado + g, 0.22f, g), matConcreto, true);
        CrearCaja("Borde_S", j.transform, new Vector3(0f, 0.11f, -m), new Vector3(lado + g, 0.22f, g), matConcreto, true);
        CrearCaja("Borde_E", j.transform, new Vector3(m, 0.11f, 0f), new Vector3(g, 0.22f, lado), matConcreto, true);
        CrearCaja("Borde_O", j.transform, new Vector3(-m, 0.11f, 0f), new Vector3(g, 0.22f, lado), matConcreto, true);
        CrearCaja("Tierra_Pasto", j.transform, new Vector3(0f, 0.03f, 0f), new Vector3(lado - g, 0.06f, lado - g), matPasto, false);
    }

    static void CrearPalmera(string nombre, Transform padre, Vector3 pos, float altura)
    {
        GameObject pal = CrearGrupo(nombre, padre, pos);
        GameObject tronco = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tronco.name = "Tronco";
        tronco.transform.SetParent(pal.transform, false);
        tronco.transform.localPosition = new Vector3(0f, altura * 0.5f, 0f);
        tronco.transform.localScale = new Vector3(0.42f, altura * 0.5f, 0.42f);
        tronco.GetComponent<Renderer>().sharedMaterial = matTronco;

        // Penacho de hojas de palmera arriba
        for (int i = 0; i < 8; i++)
        {
            float ang = i * 45f;
            GameObject piv = CrearGrupo($"Hoja_{i}", pal.transform, new Vector3(0f, altura - 0.15f, 0f));
            piv.transform.localRotation = Quaternion.Euler(22f, ang, 0f);
            CrearCaja("Fronda", piv.transform, new Vector3(0f, 0f, 1.45f), new Vector3(0.55f, 0.07f, 2.9f), matPalmeraHoja, false);
        }
    }

    static GameObject CrearArbolFrondoso(string nombre, Transform padre, Vector3 pos, float alturaTronco, float radioCopa)
    {
        GameObject arb = CrearGrupo(nombre, padre, pos);
        GameObject tronco = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tronco.name = "Tronco";
        tronco.transform.SetParent(arb.transform, false);
        tronco.transform.localPosition = new Vector3(0f, alturaTronco * 0.5f, 0f);
        tronco.transform.localScale = new Vector3(0.48f, alturaTronco * 0.5f, 0.48f);
        tronco.GetComponent<Renderer>().sharedMaterial = matTronco;

        // Copa compuesta por varias esferas solapadas para silueta natural
        Vector3[] offsets =
        {
            new Vector3(0f, alturaTronco + radioCopa * 0.35f, 0f),
            new Vector3(radioCopa * 0.48f, alturaTronco + radioCopa * 0.15f, radioCopa * 0.25f),
            new Vector3(-radioCopa * 0.45f, alturaTronco + radioCopa * 0.18f, -radioCopa * 0.20f),
            new Vector3(0.15f * radioCopa, alturaTronco + radioCopa * 0.20f, -radioCopa * 0.45f),
            new Vector3(-0.20f * radioCopa, alturaTronco + radioCopa * 0.20f, radioCopa * 0.45f)
        };
        for (int i = 0; i < offsets.Length; i++)
        {
            GameObject copa = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            copa.name = $"Copa_{i}";
            copa.transform.SetParent(arb.transform, false);
            copa.transform.localPosition = offsets[i];
            float r = i == 0 ? radioCopa * 1.15f : radioCopa * 0.85f;
            copa.transform.localScale = new Vector3(r * 1.15f, r * 0.72f, r * 1.15f);
            if (copa.TryGetComponent<Collider>(out var c)) Object.DestroyImmediate(c);
            copa.GetComponent<Renderer>().sharedMaterial = i % 2 == 0 ? matFollaje : matFollajeOsc;
        }
        return arb;
    }

    static void ConstruirFarolas(Transform padre)
    {
        GameObject grupo = CrearGrupo("Farolas_Plaza", padre);
        NavMeshModifier mod = grupo.AddComponent<NavMeshModifier>();
        mod.ignoreFromBuild = true;
        mod.applyToChildren = true;

        Vector3[] posiciones =
        {
            new Vector3(5.5f, 0f, 22.8f),
            new Vector3(18.0f, 0f, 24.4f),
            new Vector3(32.0f, 0f, 24.4f),
            new Vector3(46.0f, 0f, 24.4f),
            new Vector3(60.0f, 0f, 24.4f),
            new Vector3(24.0f, 0f, 37.0f),
            new Vector3(42.0f, 0f, 37.0f),
            new Vector3(59.0f, 0f, 37.0f),
            new Vector3(87.2f, 0f, 29.8f), // Zona ajedrez (Foto 4)
            new Vector3(88.2f, 0f, 18.2f)  // Parte trasera (Foto 7)
        };

        for (int i = 0; i < posiciones.Length; i++)
        {
            GameObject f = CrearGrupo($"Farola_Plaza_{i + 1}", grupo.transform, posiciones[i]);
            CrearCaja("Base", f.transform, new Vector3(0f, 0.12f, 0f), new Vector3(0.32f, 0.24f, 0.32f), matConcreto, true);
            GameObject poste = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            poste.name = "Poste";
            poste.transform.SetParent(f.transform, false);
            poste.transform.localPosition = new Vector3(0f, 2.75f, 0f);
            poste.transform.localScale = new Vector3(0.11f, 2.65f, 0.11f);
            poste.GetComponent<Renderer>().sharedMaterial = matPosteNegro;
            if (poste.TryGetComponent<Collider>(out var c)) Object.DestroyImmediate(c);

            CrearCaja("Cabezal", f.transform, new Vector3(0f, 5.42f, 0f), new Vector3(0.45f, 0.10f, 0.45f), matPosteNegro, false);
            CrearCaja("Foco", f.transform, new Vector3(0f, 5.34f, 0f), new Vector3(0.34f, 0.05f, 0.34f), matLuminaria, false);
        }
    }

    static void ConstruirCanchaYAlambrado(Transform padre)
    {
        GameObject cancha = CrearGrupo("Cancha_Y_Alambrado", padre);

        // Murete bajo de hormigón a lo largo del borde Norte de la plaza (Z = 39.2, X = -2..72)
        float xMin = -2.0f;
        float xMax = 72.0f;
        float zCerco = 39.2f;
        float largoCerco = xMax - xMin;
        float altoMalla = 8.4f;

        CrearCaja("Murete_Cancha", cancha.transform,
            new Vector3((xMin + xMax) * 0.5f, 0.48f, zCerco), new Vector3(largoCerco, 0.96f, 0.36f), matConcretoOsc, true);

        // Postes metálicos altos cada ~5.3m y alambrado translúcido
        int tramos = 14;
        float paso = largoCerco / tramos;
        for (int i = 0; i <= tramos; i++)
        {
            float px = xMin + i * paso;
            CrearCaja($"Poste_Cerco_{i}", cancha.transform,
                new Vector3(px, 0.96f + altoMalla * 0.5f, zCerco), new Vector3(0.16f, altoMalla, 0.16f), matConcreto, false);
        }

        // Paneles de malla metálica (alambrado olímpico)
        CrearCaja("Malla_Cancha_Principal", cancha.transform,
            new Vector3((xMin + xMax) * 0.5f, 0.96f + altoMalla * 0.5f, zCerco),
            new Vector3(largoCerco, altoMalla, 0.04f), matMallaCancha, true);

        // 2 torres altas de reflectores de la cancha (Fotos 1 y 6)
        float[] xsTorre = { 22.0f, 52.0f };
        for (int i = 0; i < xsTorre.Length; i++)
        {
            GameObject t = CrearGrupo($"Torre_Reflectores_{i + 1}", cancha.transform, new Vector3(xsTorre[i], 0f, zCerco + 0.35f));
            CrearCaja("Mastil", t.transform, new Vector3(0f, 6.2f, 0f), new Vector3(0.24f, 12.4f, 0.24f), matConcreto, false);
            CrearCaja("Panel_Reflector_1", t.transform, new Vector3(-0.35f, 12.2f, 0.2f), new Vector3(0.65f, 0.42f, 0.12f), matLuminaria, false);
            CrearCaja("Panel_Reflector_2", t.transform, new Vector3(0.35f, 12.2f, 0.2f), new Vector3(0.65f, 0.42f, 0.12f), matLuminaria, false);
        }

        // Campo de césped de la cancha detrás del alambrado (Z: 39.4..65.0)
        CrearCaja("Cancha_Cesped", cancha.transform,
            new Vector3(35.0f, -0.10f, 52.2f), new Vector3(74.0f, 0.20f, 25.6f), matCanchaCesped, false);

        // Líneas blancas de la cancha + 2 arcos simples
        CrearCaja("Linea_Media", cancha.transform, new Vector3(35.0f, 0.02f, 52.2f), new Vector3(0.16f, 0.02f, 22.0f), matMetalBlanco, false);
        CrearCaja("Linea_Borde_Sur", cancha.transform, new Vector3(35.0f, 0.02f, 41.2f), new Vector3(64.0f, 0.02f, 0.16f), matMetalBlanco, false);
        CrearCaja("Linea_Borde_Norte", cancha.transform, new Vector3(35.0f, 0.02f, 63.2f), new Vector3(64.0f, 0.02f, 0.16f), matMetalBlanco, false);
        CrearArcoFutbol("Arco_Oeste", cancha.transform, new Vector3(4.0f, 0f, 52.2f));
        CrearArcoFutbol("Arco_Este", cancha.transform, new Vector3(66.0f, 0f, 52.2f));
    }

    static void CrearArcoFutbol(string nombre, Transform padre, Vector3 pos)
    {
        GameObject a = CrearGrupo(nombre, padre, pos);
        CrearCaja("Poste_1", a.transform, new Vector3(0f, 1.2f, -2.5f), new Vector3(0.12f, 2.4f, 0.12f), matMetalBlanco, false);
        CrearCaja("Poste_2", a.transform, new Vector3(0f, 1.2f, 2.5f), new Vector3(0.12f, 2.4f, 0.12f), matMetalBlanco, false);
        CrearCaja("Travesano", a.transform, new Vector3(0f, 2.4f, 0f), new Vector3(0.12f, 0.12f, 5.12f), matMetalBlanco, false);
    }

    static void ConstruirParteTraseraYEdificioVecino(Transform padre)
    {
        GameObject trasera = CrearGrupo("Parte_Trasera_Y_Vecino", padre);

        // Plataforma elevada de concreto + caseta técnica en el pasillo trasero (Foto 7: X = 86.4, Z = 10..15)
        CrearCaja("Plataforma_Trasera", trasera.transform, new Vector3(86.4f, 0.34f, 13.0f), new Vector3(3.4f, 0.68f, 4.6f), matConcretoOsc, true);
        CrearCaja("Caseta_Trasera", trasera.transform, new Vector3(86.9f, 1.55f, 9.6f), new Vector3(2.2f, 3.1f, 2.2f), matConcretoOsc, true);

        // 3 basureros de reciclaje junto a la esquina del baño (Fotos 5 y 7: amarillo, rojo y tambor blanco)
        GameObject bas = CrearGrupo("Basureros_Reciclaje", trasera.transform, new Vector3(82.45f, 0f, 21.45f));
        CrearCaja("Basurero_Amarillo", bas.transform, new Vector3(0f, 0.42f, 0f), new Vector3(0.42f, 0.84f, 0.42f), matBasuraAmarillo, true);
        CrearCaja("Basurero_Rojo", bas.transform, new Vector3(0.50f, 0.42f, 0f), new Vector3(0.42f, 0.84f, 0.42f), matBasuraRojo, true);
        GameObject tambor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tambor.name = "Tambor_Blanco";
        tambor.transform.SetParent(bas.transform, false);
        tambor.transform.localPosition = new Vector3(1.06f, 0.40f, 0f);
        tambor.transform.localScale = new Vector3(0.48f, 0.40f, 0.48f);
        tambor.GetComponent<Renderer>().sharedMaterial = matBasuraBlanco;

        // Edificio vecino antiguo al Este de la parte trasera y zona de ajedrez (Fotos 4, 5 y 7: X = 91.5)
        GameObject vecino = CrearGrupo("Pabellon_Vecino_Este", trasera.transform);
        CrearCaja("Muro_Vecino_Principal", vecino.transform, new Vector3(92.4f, 4.2f, 18.5f), new Vector3(2.2f, 8.4f, 36.0f), matEdificioViejo, true);
        // Techo/volumen escalonado inclinado de las escaleras del pabellón vecino (Foto 4)
        GameObject rampaTecho = CrearCaja("Escalon_Fachada_Vecino", vecino.transform, new Vector3(91.1f, 5.2f, 29.0f), new Vector3(0.55f, 1.2f, 9.5f), matEdificioViejo, false);
        rampaTecho.transform.localRotation = Quaternion.Euler(-28f, 0f, 0f);
        GameObject ventIncl = CrearCaja("Ventanas_Inclinadas_Vecino", vecino.transform, new Vector3(91.22f, 3.8f, 29.0f), new Vector3(0.18f, 1.7f, 7.6f), matVidrioViejo, false);
        ventIncl.transform.localRotation = Quaternion.Euler(-28f, 0f, 0f);
        // Ventanas inferiores con reja del pabellón vecino (Fotos 4 y 5)
        float[] zsVent = { 10.0f, 16.0f, 22.5f, 33.5f };
        for (int i = 0; i < zsVent.Length; i++)
        {
            CrearCaja($"Ventana_Vecino_{i + 1}", vecino.transform, new Vector3(91.25f, 2.2f, zsVent[i]), new Vector3(0.12f, 1.8f, 1.6f), matVidrioViejo, false);
        }

        // --- DETALLES ESQUINA SURESTE JUNTO AL PASILLO Y PARQUEO DE MOTOS (FOTOS 1 Y 2) ---
        Material matRojoAcanalado = ObtenerOCrearColor("Mat_Vecino_RojoAcanalado", new Color(0.64f, 0.16f, 0.18f), 0.1f, 0.30f);
        Material matTransfVerde = ObtenerOCrearColor("Mat_Transformador_Verde", new Color(0.10f, 0.42f, 0.24f), 0.25f, 0.45f);
        Material matBasAzul = ObtenerOCrearColor("Mat_Tras_BasAzul", new Color(0.12f, 0.34f, 0.72f), 0f, 0.35f);
        Material matBasVerde = ObtenerOCrearColor("Mat_Tras_BasVerde", new Color(0.10f, 0.52f, 0.24f), 0f, 0.35f);

        // Extensión de adoquines de la esquina Sureste + cuadro de pasto verde + tapas de registro (Fotos 1 y 2)
        CrearCaja("Adoquin_Esquina_Sureste", trasera.transform, new Vector3(84.2f, -0.095f, -6.2f), new Vector3(10.0f, 0.20f, 12.6f), matAdoquin, true);
        CrearCaja("Pasto_Esquina_Sureste", trasera.transform, new Vector3(88.8f, -0.085f, -3.2f), new Vector3(4.8f, 0.20f, 7.6f), matPasto, false);
        CrearCaja("Tapa_Reg_SE_1", trasera.transform, new Vector3(81.6f, 0.02f, -1.6f), new Vector3(1.1f, 0.05f, 1.1f), matConcreto, false);
        CrearCaja("Tapa_Reg_SE_2", trasera.transform, new Vector3(80.6f, 0.02f, -1.1f), new Vector3(0.65f, 0.05f, 0.65f), matConcreto, false);

        // Transformador eléctrico verde oscuro con triángulo amarillo sobre la plataforma (Foto 2)
        CrearCaja("Transformador_Verde", trasera.transform, new Vector3(86.4f, 1.25f, 5.2f), new Vector3(1.15f, 1.35f, 1.15f), matTransfVerde, true);
        CrearCaja("Transformador_Peligro", trasera.transform, new Vector3(86.4f, 1.48f, 4.61f), new Vector3(0.28f, 0.32f, 0.03f), matRiesgoAmarillo, false);

        // Pabellón vecino con fachada ROJA acanalada escalonada en el lado Este-Sur (Foto 2: X = 91.5, Z = -10..8)
        CrearCaja("Vecino_Sur_Base", vecino.transform, new Vector3(92.4f, 4.2f, -2.5f), new Vector3(2.2f, 8.4f, 16.5f), matEdificioViejo, true);
        for (int s = 0; s < 14; s++)
        {
            float zs = -9.5f + s * 1.15f;
            float yBase = zs < -3.0f ? 3.4f : Mathf.Lerp(3.4f, 5.6f, (zs + 3.0f) / 10.5f);
            float altoPanel = 7.4f - yBase;
            CrearCaja($"Panel_Rojo_Acan_{s}", vecino.transform, new Vector3(91.15f, yBase + altoPanel * 0.5f, zs), new Vector3(0.32f, altoPanel, 0.78f), matRojoAcanalado, false);
        }
        CrearCaja("Muro_Perforado_Rojo", vecino.transform, new Vector3(91.22f, 1.65f, -7.2f), new Vector3(0.18f, 3.2f, 4.2f), matRojoAcanalado, false);
        // Pedestal de concreto con 2 dispensadores/bebederos grises (Foto 2)
        CrearCaja("Pedestal_Vecino_SE", trasera.transform, new Vector3(89.6f, 0.42f, -8.5f), new Vector3(2.4f, 0.84f, 2.2f), matConcretoOsc, true);
        CrearCaja("Dispensador_SE_1", trasera.transform, new Vector3(89.4f, 1.35f, -8.2f), new Vector3(0.55f, 1.05f, 0.55f), matConcreto, false);
        CrearCaja("Dispensador_SE_2", trasera.transform, new Vector3(89.4f, 1.35f, -9.1f), new Vector3(0.55f, 1.05f, 0.55f), matConcreto, false);

        // Estación de 3 basureros de reciclaje (azul PAPEL, amarillo METAL, verde VIDRIO) en primer plano (Foto 2)
        GameObject estBas = CrearGrupo("Estacion_Reciclaje_SE", trasera.transform, new Vector3(83.2f, 0f, -10.8f));
        CrearCaja("Rec_Azul_Papel", estBas.transform, new Vector3(-0.62f, 0.48f, 0f), new Vector3(0.52f, 0.96f, 0.45f), matBasAzul, true);
        CrearCaja("Rec_Amarillo_Metal", estBas.transform, new Vector3(0f, 0.48f, 0f), new Vector3(0.52f, 0.96f, 0.45f), matBasuraAmarillo, true);
        CrearCaja("Rec_Verde_Vidrio", estBas.transform, new Vector3(0.62f, 0.48f, 0f), new Vector3(0.52f, 0.96f, 0.45f), matBasVerde, true);

        // Basureros rojo y azul pegados a la pared Este del edificio (Fotos 1 y 2)
        CrearCaja("Basurero_Este_Rojo", trasera.transform, new Vector3(82.45f, 0.36f, 4.2f), new Vector3(0.42f, 0.72f, 0.42f), matBasuraRojo, true);
        CrearCaja("Basurero_Este_Azul", trasera.transform, new Vector3(82.45f, 0.36f, 4.75f), new Vector3(0.42f, 0.72f, 0.42f), matBasAzul, true);

        // Poste eléctrico alto de hormigón con cruceta en la esquina Sureste (Foto 1)
        GameObject posteElec = CrearGrupo("Poste_Electrico_SE", trasera.transform, new Vector3(85.0f, 0f, -2.0f));
        GameObject fuste = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        fuste.name = "Fuste";
        fuste.transform.SetParent(posteElec.transform, false);
        fuste.transform.localPosition = new Vector3(0f, 5.2f, 0f);
        fuste.transform.localScale = new Vector3(0.32f, 5.2f, 0.32f);
        fuste.GetComponent<Renderer>().sharedMaterial = matConcretoOsc;
        CrearCaja("Cruceta_Sup", posteElec.transform, new Vector3(0f, 9.8f, 0f), new Vector3(2.2f, 0.14f, 0.14f), matPosteNegro, false);
        CrearCaja("Cruceta_Inf", posteElec.transform, new Vector3(0f, 9.1f, 0f), new Vector3(2.2f, 0.14f, 0.14f), matPosteNegro, false);

        // Ventanitas con barrotes y reflectores de brazo inclinado en la esquina Sureste del edificio (Foto 1)
        for (int p = 0; p < 3; p++)
        {
            float yv = p * 3.70f + 1.85f;
            CrearCaja($"Ventana_SE_P{p}", trasera.transform, new Vector3(80.6f, yv, -0.14f), new Vector3(1.15f, 0.95f, 0.08f), matVidrioViejo, false);
            for (int b = 0; b < 4; b++)
                CrearCaja($"Barrote_SE_{p}_{b}", trasera.transform, new Vector3(80.6f, yv - 0.32f + b * 0.21f, -0.19f), new Vector3(1.15f, 0.04f, 0.04f), matMetalBlanco, false);
        }
        GameObject ref1 = CrearCaja("Reflector_Pared_SE_1", trasera.transform, new Vector3(79.4f, 4.1f, -0.55f), new Vector3(0.10f, 0.10f, 0.95f), matPosteNegro, false);
        ref1.transform.localRotation = Quaternion.Euler(-35f, -15f, 0f);
        GameObject ref2 = CrearCaja("Reflector_Pared_SE_2", trasera.transform, new Vector3(82.55f, 4.1f, 1.8f), new Vector3(0.95f, 0.10f, 0.10f), matPosteNegro, false);
        ref2.transform.localRotation = Quaternion.Euler(0f, 0f, 35f);
    }

    static void ConstruirDetallesFachadaNorte(Transform padre)
    {
        GameObject det = CrearGrupo("Detalles_Fachada_Norte", padre);

        // Tablero eléctrico con señal amarilla junto a la salida de la plaza (Foto 5: X = 76.5, Z = 21.25)
        CrearCaja("Gabinete_Electrico", det.transform, new Vector3(76.6f, 1.15f, 21.22f), new Vector3(0.85f, 2.3f, 0.36f), matConcreto, true);
        CrearCaja("Placa_Riesgo_Electrico", det.transform, new Vector3(76.6f, 1.48f, 21.42f), new Vector3(0.24f, 0.30f, 0.03f), matRiesgoAmarillo, false);

        // Unidades exteriores de aire acondicionado (Fotos 1, 3 y 6)
        Vector3[] posAC =
        {
            new Vector3(68.8f, 0.85f, 21.35f),
            new Vector3(67.6f, 0.85f, 21.35f),
            new Vector3(69.2f, 3.25f, 21.35f),
            new Vector3(67.9f, 3.25f, 21.35f),
            new Vector3(54.0f, 0.85f, 21.35f)
        };
        for (int i = 0; i < posAC.Length; i++)
        {
            CrearCaja($"Unidad_AC_{i + 1}", det.transform, posAC[i], new Vector3(0.85f, 0.65f, 0.35f), matMetalBlanco, false);
        }

        // Antena parabólica azul en la fachada Norte (Fotos 1 y 6)
        GameObject ant = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ant.name = "Antena_Parabolica_Azul";
        ant.transform.SetParent(det.transform, false);
        ant.transform.localPosition = new Vector3(60.5f, 2.35f, 21.55f);
        ant.transform.localRotation = Quaternion.Euler(65f, 25f, 0f);
        ant.transform.localScale = new Vector3(0.85f, 0.06f, 0.85f);
        if (ant.TryGetComponent<Collider>(out var c)) Object.DestroyImmediate(c);
        ant.GetComponent<Renderer>().sharedMaterial = matAntenaAzul;
    }

    // =========================================================================
    // 9. ENTRADA PRINCIPAL OESTE CON PUENTE, CANAL Y RAMPA VERDE (FOTOS 3 Y 4)
    // =========================================================================
    static void ConstruirEntradaPrincipalConPuente(Transform padre)
    {
        GameObject ent = CrearGrupo("Entrada_Principal_Puente", padre);

        Material matRampaVerde = ObtenerOCrearColor("Mat_Entrada_RampaVerde", new Color(0.24f, 0.56f, 0.40f), 0f, 0.25f);
        Material matBarandaTub = ObtenerOCrearColor("Mat_Puente_BarandaMetal", new Color(0.66f, 0.69f, 0.72f), 0.65f, 0.55f);
        Material matSillaMadera = ObtenerOCrearColor("Mat_Puente_SillaMadera", new Color(0.54f, 0.36f, 0.20f), 0f, 0.30f);
        Material matMuralEntrada = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Edificio/Mat_Mural_CircuitoAzul.mat") ?? matConcretoOsc;

        // 1. Explanada exterior de adoquines delante de la entrada principal (X: -8.4..-0.2, Z: -2.0..14.0)
        CrearCaja("Adoquin_Entrada_Principal", ent.transform,
            new Vector3(-4.3f, -0.32f, 6.0f), new Vector3(8.2f, 0.20f, 16.0f), matAdoquin, true);

        // 2. Rampa verde antideslizante entre las dos columnas grises del portal (X: -3.8..0.0, Z: 7.2..11.8, Foto 4)
        GameObject rampa = CrearCaja("Rampa_Verde_Entrada", ent.transform,
            new Vector3(-1.9f, -0.15f, 9.5f), new Vector3(3.9f, 0.14f, 4.55f), matRampaVerde, true);
        rampa.transform.localRotation = Quaternion.Euler(0f, 0f, 3.6f);

        // Escaloncitos de concreto a ambos lados de la rampa verde (Foto 4)
        CrearCaja("Escalon_Izq_1", ent.transform, new Vector3(-1.2f, -0.18f, 12.65f), new Vector3(1.1f, 0.10f, 1.35f), matConcreto, true);
        CrearCaja("Escalon_Izq_2", ent.transform, new Vector3(-2.1f, -0.24f, 12.65f), new Vector3(0.9f, 0.08f, 1.35f), matConcreto, true);
        CrearCaja("Escalon_Der_1", ent.transform, new Vector3(-1.2f, -0.18f, 6.25f), new Vector3(1.1f, 0.10f, 1.35f), matConcreto, true);
        CrearCaja("Escalon_Der_2", ent.transform, new Vector3(-2.1f, -0.24f, 6.25f), new Vector3(0.9f, 0.08f, 1.35f), matConcreto, true);

        // Mural vertical oscuro "HACKEA TUS SUEÑOS" en el pilar/muro lateral derecho junto al portal (Foto 3)
        CrearCaja("Mural_Hackea_Panel", ent.transform, new Vector3(-0.35f, 2.2f, 3.6f), new Vector3(0.10f, 3.6f, 2.6f), matMuralEntrada, false);

        // 3. Canal de drenaje de concreto inclinado en V (X: -11.8..-8.4, Z: -18..26, Foto 3)
        float largoCanal = 44.0f;
        float zCentroCanal = 4.0f;
        CrearCaja("Canal_Fondo", ent.transform, new Vector3(-10.1f, -1.25f, zCentroCanal), new Vector3(1.6f, 0.20f, largoCanal), matConcretoOsc, true);
        GameObject taludE = CrearCaja("Canal_Talud_Este", ent.transform, new Vector3(-8.95f, -0.72f, zCentroCanal), new Vector3(1.65f, 0.18f, largoCanal), matConcreto, true);
        taludE.transform.localRotation = Quaternion.Euler(0f, 0f, 42f);
        GameObject taludO = CrearCaja("Canal_Talud_Oeste", ent.transform, new Vector3(-11.25f, -0.72f, zCentroCanal), new Vector3(1.65f, 0.18f, largoCanal), matConcreto, true);
        taludO.transform.localRotation = Quaternion.Euler(0f, 0f, -42f);

        // Tubo blanco de desagüe saliendo hacia el canal (Foto 3)
        GameObject tubo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tubo.name = "Tubo_Desague_Canal";
        tubo.transform.SetParent(ent.transform, false);
        tubo.transform.localPosition = new Vector3(-8.75f, -0.65f, 6.4f);
        tubo.transform.localRotation = Quaternion.Euler(0f, 0f, 82f);
        tubo.transform.localScale = new Vector3(0.18f, 0.45f, 0.18f);
        if (tubo.TryGetComponent<Collider>(out var tc)) Object.DestroyImmediate(tc);
        tubo.GetComponent<Renderer>().sharedMaterial = matMetalBlanco;

        // 4. Puente peatonal de concreto cruzando el canal alineado con la rampa verde (X: -12.3..-8.2, Z: 7.1..11.9, Foto 3)
        CrearCaja("Puente_Losa_Concreto", ent.transform,
            new Vector3(-10.25f, -0.30f, 9.5f), new Vector3(4.3f, 0.24f, 4.9f), matConcreto, true);

        // Barandas metálicas tubulares dobles a ambos lados del puente (Norte y Sur, Foto 3)
        float[] zsBaranda = { 7.15f, 11.85f };
        foreach (float zb in zsBaranda)
        {
            for (int i = 0; i < 3; i++)
            {
                float xp = Mathf.Lerp(-12.2f, -8.3f, i / 2f);
                CrearCaja($"Puente_Poste_{zb:0.0}_{i}", ent.transform, new Vector3(xp, 0.34f, zb), new Vector3(0.08f, 1.05f, 0.08f), matBarandaTub, true);
            }
            CrearCaja($"Puente_TuboSup_{zb:0.0}", ent.transform, new Vector3(-10.25f, 0.84f, zb), new Vector3(4.1f, 0.07f, 0.07f), matBarandaTub, false);
            CrearCaja($"Puente_TuboMed_{zb:0.0}", ent.transform, new Vector3(-10.25f, 0.42f, zb), new Vector3(4.1f, 0.06f, 0.06f), matBarandaTub, false);
        }

        // Sillita de madera junto a la baranda izquierda del puente (detalle de Foto 3)
        GameObject silla = CrearGrupo("Silla_Madera_Puente", ent.transform, new Vector3(-10.0f, -0.18f, 11.35f));
        CrearCaja("Asiento", silla.transform, new Vector3(0f, 0.42f, 0f), new Vector3(0.46f, 0.05f, 0.46f), matSillaMadera, true);
        CrearCaja("Respaldo", silla.transform, new Vector3(0f, 0.72f, 0.20f), new Vector3(0.46f, 0.48f, 0.05f), matSillaMadera, false);
        CrearCaja("Patas", silla.transform, new Vector3(0f, 0.21f, 0f), new Vector3(0.42f, 0.42f, 0.42f), matSillaMadera, false);

        // 5. Vereda exterior al Oeste del puente + toldos de calamina (iguales a los del pasillo del parqueo) + árboles
        CrearCaja("Vereda_Exterior_Oeste", ent.transform,
            new Vector3(-15.5f, -0.32f, 4.0f), new Vector3(7.2f, 0.20f, 44.0f), matConcreto, true);

        Material matCalaminaToldo = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Parqueo/Mat_Parq_Calamina.mat") ?? matBarandaTub;
        Material matBancaToldo = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Parqueo/Mat_Parq_MaderaOsc.mat") ?? matSillaMadera;
        // Dos tramos largos de toldo con techo de calamina y bancas a ambos lados del puente + tramo techado frente al puente
        CrearToldoPasilloOeste("Toldo_Entrada_Sur", ent.transform, new Vector3(-15.0f, -0.22f, -4.4f), 22.0f, 3.4f, matCalaminaToldo, matBarandaTub, matBancaToldo, true);
        CrearToldoPasilloOeste("Toldo_Entrada_Puente", ent.transform, new Vector3(-15.0f, -0.22f, 9.5f), 5.8f, 3.4f, matCalaminaToldo, matBarandaTub, matBancaToldo, false);
        CrearToldoPasilloOeste("Toldo_Entrada_Norte", ent.transform, new Vector3(-15.0f, -0.22f, 18.8f), 12.8f, 3.4f, matCalaminaToldo, matBarandaTub, matBancaToldo, true);

        CrearArbolFrondoso("Arbol_Entrada_Sur_1", ent.transform, new Vector3(-5.8f, -0.22f, 2.2f), 4.6f, 3.6f);
        CrearArbolFrondoso("Arbol_Entrada_Sur_2", ent.transform, new Vector3(-4.2f, -0.22f, -1.8f), 5.2f, 4.0f);
    }

    static void CrearToldoPasilloOeste(string nombre, Transform padre, Vector3 centro, float largoZ, float anchoX, Material matCalamina, Material matMetal, Material matBanca, bool conBancas)
    {
        GameObject g = CrearGrupo(nombre, padre, centro);
        int postes = Mathf.Max(2, Mathf.RoundToInt(largoZ / 4.4f) + 1);
        for (int i = 0; i < postes; i++)
        {
            float z = Mathf.Lerp(-largoZ * 0.47f, largoZ * 0.47f, postes == 1 ? 0.5f : (float)i / (postes - 1));
            CrearCaja($"Base_E_{i}", g.transform, new Vector3(anchoX * 0.36f, 0.25f, z), new Vector3(0.38f, 0.50f, 0.38f), matConcreto, true);
            CrearCaja($"Poste_E_{i}", g.transform, new Vector3(anchoX * 0.36f, 1.55f, z), new Vector3(0.10f, 2.55f, 0.10f), matMetal, false);
            CrearCaja($"Base_O_{i}", g.transform, new Vector3(-anchoX * 0.36f, 0.25f, z), new Vector3(0.38f, 0.50f, 0.38f), matConcreto, true);
            CrearCaja($"Poste_O_{i}", g.transform, new Vector3(-anchoX * 0.36f, 1.45f, z), new Vector3(0.10f, 2.35f, 0.10f), matMetal, false);
        }

        GameObject techo = CrearCaja("Techo_Calamina_Toldo", g.transform, new Vector3(0f, 2.86f, 0f), new Vector3(anchoX + 0.7f, 0.08f, largoZ + 0.15f), matCalamina, false);
        techo.transform.localRotation = Quaternion.Euler(0f, 0f, -8f);

        if (conBancas)
        {
            int numBancas = Mathf.Max(1, Mathf.RoundToInt(largoZ / 6.2f));
            for (int b = 0; b < numBancas; b++)
            {
                float bz = Mathf.Lerp(-largoZ * 0.34f, largoZ * 0.34f, numBancas == 1 ? 0.5f : (float)b / (numBancas - 1));
                CrearCaja($"Banca_Asiento_{b}", g.transform, new Vector3(-0.35f, 0.46f, bz), new Vector3(0.50f, 0.08f, 2.1f), matBanca, true);
                CrearCaja($"Banca_Respaldo_{b}", g.transform, new Vector3(-0.56f, 0.76f, bz), new Vector3(0.07f, 0.40f, 2.1f), matBanca, false);
                CrearCaja($"Banca_Pata1_{b}", g.transform, new Vector3(-0.35f, 0.23f, bz - 0.85f), new Vector3(0.44f, 0.46f, 0.08f), matPosteNegro, false);
                CrearCaja($"Banca_Pata2_{b}", g.transform, new Vector3(-0.35f, 0.23f, bz + 0.85f), new Vector3(0.44f, 0.46f, 0.08f), matPosteNegro, false);
            }
        }
    }

    // =========================================================================
    // MATERIALES Y TEXTURAS PROCEDURALES (Adoquines, Ajedrez, Malla Olímpica)
    // =========================================================================
    static void CargarMateriales()
    {
        AsegurarCarpeta();

        matAdoquin = ObtenerOCrearTexturado("Mat_Plaza_Adoquin", "Tex_Plaza_Adoquin.png", CrearTexturaAdoquin, new Vector2(36f, 6f), 0.18f);
        matBaldosaGris = ObtenerOCrearTexturado("Mat_Plaza_BaldosaGris", "Tex_Plaza_Baldosa.png", CrearTexturaBaldosaGris, new Vector2(4f, 3f), 0.35f);
        matAjedrez = ObtenerOCrearTexturado("Mat_Plaza_Ajedrez", "Tex_Plaza_Ajedrez.png", CrearTexturaAjedrez, Vector2.one, 0.55f);
        matMallaCancha = ObtenerOCrearMallaTransparente("Mat_Plaza_MallaCancha", "Tex_Plaza_Malla.png", new Vector2(60f, 10f));

        matPasto = ObtenerOCrearColor("Mat_Plaza_Pasto", new Color(0.24f, 0.44f, 0.17f), 0f, 0.08f);
        matCanchaCesped = ObtenerOCrearColor("Mat_Plaza_CanchaCesped", new Color(0.18f, 0.52f, 0.20f), 0f, 0.10f);
        matConcreto = ObtenerOCrearColor("Mat_Plaza_Concreto", new Color(0.74f, 0.74f, 0.72f), 0f, 0.18f);
        matConcretoOsc = ObtenerOCrearColor("Mat_Plaza_ConcretoOsc", new Color(0.52f, 0.52f, 0.50f), 0f, 0.14f);
        matTerracota = ObtenerOCrearColor("Mat_Plaza_Terracota", new Color(0.68f, 0.37f, 0.27f), 0.05f, 0.42f);
        matLadrilloMesa = ObtenerOCrearColor("Mat_Plaza_LadrilloMesa", new Color(0.76f, 0.42f, 0.22f), 0f, 0.22f);
        matPosteNegro = ObtenerOCrearColor("Mat_Plaza_PosteNegro", new Color(0.13f, 0.15f, 0.16f), 0.4f, 0.45f);
        matLuminaria = ObtenerOCrearColor("Mat_Plaza_Luminaria", new Color(0.95f, 0.96f, 0.90f), 0f, 0.8f, new Color(0.9f, 0.92f, 0.78f));
        matTronco = ObtenerOCrearColor("Mat_Plaza_Tronco", new Color(0.36f, 0.27f, 0.20f), 0f, 0.10f);
        matFollaje = ObtenerOCrearColor("Mat_Plaza_Follaje", new Color(0.16f, 0.40f, 0.14f), 0f, 0.12f);
        matFollajeOsc = ObtenerOCrearColor("Mat_Plaza_FollajeOsc", new Color(0.11f, 0.30f, 0.10f), 0f, 0.10f);
        matPalmeraHoja = ObtenerOCrearColor("Mat_Plaza_PalmeraHoja", new Color(0.22f, 0.46f, 0.16f), 0f, 0.15f);
        matEdificioViejo = ObtenerOCrearColor("Mat_Plaza_EdificioVecino", new Color(0.70f, 0.69f, 0.63f), 0f, 0.12f);
        matVidrioViejo = ObtenerOCrearColor("Mat_Plaza_VidrioVecino", new Color(0.30f, 0.38f, 0.44f), 0.2f, 0.75f);
        matMetalBlanco = ObtenerOCrearColor("Mat_Plaza_MetalBlanco", new Color(0.90f, 0.91f, 0.92f), 0.2f, 0.45f);
        matAntenaAzul = ObtenerOCrearColor("Mat_Plaza_AntenaAzul", new Color(0.12f, 0.26f, 0.56f), 0.2f, 0.5f);
        matBasuraAmarillo = ObtenerOCrearColor("Mat_Plaza_BasuraAmarillo", new Color(0.86f, 0.72f, 0.16f), 0f, 0.35f);
        matBasuraRojo = ObtenerOCrearColor("Mat_Plaza_BasuraRojo", new Color(0.76f, 0.26f, 0.24f), 0f, 0.35f);
        matBasuraBlanco = ObtenerOCrearColor("Mat_Plaza_BasuraBlanco", new Color(0.84f, 0.82f, 0.75f), 0f, 0.3f);
        matRiesgoAmarillo = ObtenerOCrearColor("Mat_Plaza_RiesgoAmarillo", new Color(0.95f, 0.82f, 0.12f), 0f, 0.35f);
    }

    static Texture2D CrearTexturaAdoquin()
    {
        int w = 256, h = 256;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        Color junta = new Color(0.32f, 0.24f, 0.22f);
        Color[] tonos =
        {
            new Color(0.68f, 0.42f, 0.36f),
            new Color(0.63f, 0.38f, 0.33f),
            new Color(0.72f, 0.46f, 0.39f),
            new Color(0.58f, 0.36f, 0.31f)
        };
        int altoFila = 16;
        int anchoBloque = 32;
        for (int y = 0; y < h; y++)
        {
            int fila = y / altoFila;
            int dy = y % altoFila;
            int offsetX = (fila % 2 == 0) ? 0 : anchoBloque / 2;
            for (int x = 0; x < w; x++)
            {
                int xs = (x + offsetX) % w;
                int col = xs / anchoBloque;
                int dx = xs % anchoBloque;
                bool esJunta = dy < 2 || dx < 2;
                Color c = esJunta ? junta : tonos[(fila * 7 + col * 3) % tonos.Length];
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        return tex;
    }

    static Texture2D CrearTexturaBaldosaGris()
    {
        int w = 128, h = 128;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        Color baseC = new Color(0.76f, 0.78f, 0.80f);
        Color linea = new Color(0.56f, 0.58f, 0.60f);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool j = (x % 32) < 2 || (y % 32) < 2;
                tex.SetPixel(x, y, j ? linea : baseC);
            }
        }
        tex.Apply();
        return tex;
    }

    static Texture2D CrearTexturaAjedrez()
    {
        int w = 128, h = 128;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        Color oscuro = new Color(0.10f, 0.11f, 0.13f);
        Color claro = new Color(0.95f, 0.95f, 0.94f);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool borde = x < 8 || x >= w - 8 || y < 8 || y >= h - 8;
                if (borde)
                {
                    tex.SetPixel(x, y, oscuro);
                }
                else
                {
                    int cx = (x - 8) * 8 / (w - 16);
                    int cy = (y - 8) * 8 / (h - 16);
                    tex.SetPixel(x, y, ((cx + cy) % 2 == 0) ? claro : oscuro);
                }
            }
        }
        tex.Apply();
        return tex;
    }

    static Texture2D CrearTexturaMalla()
    {
        int w = 64, h = 64;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        Color alambre = new Color(0.75f, 0.78f, 0.80f, 0.72f);
        Color vacio = new Color(0f, 0f, 0f, 0f);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int d1 = Mathf.Abs((x + y) % 16);
                int d2 = Mathf.Abs((x - y + 64) % 16);
                bool esAlambre = d1 <= 1 || d2 <= 1;
                tex.SetPixel(x, y, esAlambre ? alambre : vacio);
            }
        }
        tex.Apply();
        return tex;
    }

    static Material ObtenerOCrearTexturado(string nombreMat, string nombreTex, System.Func<Texture2D> generador, Vector2 tiling, float smoothness)
    {
        string rutaTex = $"{CarpetaMat}/{nombreTex}";
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(rutaTex);
        if (tex == null)
        {
            Texture2D nueva = generador();
            File.WriteAllBytes(rutaTex, nueva.EncodeToPNG());
            Object.DestroyImmediate(nueva);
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
        if (mat.HasProperty("_BaseMap")) { mat.SetTexture("_BaseMap", tex); mat.SetTextureScale("_BaseMap", tiling); }
        if (mat.HasProperty("_MainTex")) { mat.SetTexture("_MainTex", tex); mat.SetTextureScale("_MainTex", tiling); }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material ObtenerOCrearMallaTransparente(string nombreMat, string nombreTex, Vector2 tiling)
    {
        string rutaTex = $"{CarpetaMat}/{nombreTex}";
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(rutaTex);
        if (tex == null)
        {
            Texture2D nueva = CrearTexturaMalla();
            File.WriteAllBytes(rutaTex, nueva.EncodeToPNG());
            Object.DestroyImmediate(nueva);
            AssetDatabase.ImportAsset(rutaTex);
            TextureImporter imp = AssetImporter.GetAtPath(rutaTex) as TextureImporter;
            if (imp != null)
            {
                imp.alphaIsTransparency = true;
                imp.SaveAndReimport();
            }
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
        if (mat.HasProperty("_BaseMap")) { mat.SetTexture("_BaseMap", tex); mat.SetTextureScale("_BaseMap", tiling); }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
        if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
        if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
        if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", 0f); // Doble cara
        if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void AsegurarCarpeta()
    {
        if (!AssetDatabase.IsValidFolder(CarpetaMat))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materiales"))
                AssetDatabase.CreateFolder("Assets", "Materiales");
            AssetDatabase.CreateFolder("Assets/Materiales", "Plaza");
        }
    }

    static Material ObtenerOCrearColor(string nombre, Color color, float metallic = 0f, float smoothness = 0.2f, Color? emision = null)
    {
        string ruta = $"{CarpetaMat}/{nombre}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        mat = new Material(sh);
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
}
