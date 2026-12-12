using System.IO;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Recrea:
/// 1. Parqueo frontal de la facultad (Z < 0): adoquines, líneas y topes amarillos, espacio discapacitados azul,
///    autos estacionados, galerías con techo de calamina y bancas, calle y arbustos.
/// 2. Parqueo de motos con techo de calamina, baranda metálica, motos y pasillo peatonal gris (X: 66..80).
/// 3. Zona de izado de banderas (Santa Cruz, Bolivia, UAGRM) en el lado Oeste del parqueo (X: 6..16).
/// 4. Ventanilla de CAJA al lado derecho de los ascensores (X = 37.2, Z: 7.4..15.0) con TV, rejas y mesa.
/// 5. Pasillo de la Biblioteca y CI Redes (Z: 0..7.4): pilares cuadrados, paneles de colores (Azul/Verde/Rojo/Turquesa),
///    rejas metálicas CERRADAS con fierros en Biblioteca y CI Redes para que nadie pueda entrar.
/// </summary>
public static class ConstruirParqueoYPasilloPB
{
    const string CarpetaMat = "Assets/Materiales/Parqueo";

    static Material matAdoquin, matCalamina, matConcreto, matAsfalto, matAmarillo, matAzulDiscap;
    static Material matMetalGris, matRejaGris, matMaderaOsc, matCorcho, matParedBlanca, matVidrio;
    static Material matPanelAzul, matPanelVerde, matPanelRojo, matPanelTurquesa, matPlacaNegra;
    static Material matAutoBlanco, matAutoPlata, matAutoGris, matLlanta, matCristalAuto;
    static Material matMotoRoja, matMotoNegra, matSetoVerde, matBasuraAmarillo, matBasuraAzul;
    static Material matBanderaVerde, matBanderaBlanco, matBanderaRojo, matBanderaAmarillo, matBanderaAzul;
    static Material matTvPantalla, matCajaLetrero;

    public static void ConstruirTodo(Transform raizEdificio)
    {
        CargarMateriales();
        GameObject root = CrearGrupo("Parqueo_Caja_Y_PasilloPB", raizEdificio);

        // 1. Ventanilla de CAJA al lado derecho de los ascensores (Foto 5)
        ConstruirZonaCaja(root.transform);

        // 2. Pasillo de Biblioteca y CI Redes + rejas cerradas con fierros (Fotos 6, 7, 8 y 9)
        ConstruirPasilloBibliotecaYRedes(root.transform);

        // 3. Parqueo general de la facultad con adoquines, autos, topes, calamina y calle (Fotos 1, 2, 3 y 4)
        ConstruirParqueoFacultad(root.transform);

        // 4. Parqueo de motos con techo de calamina y pasillo peatonal (Fotos 4 y 10)
        ConstruirParqueoMotos(root.transform);

        // 5. Zona de izado de banderas (Foto 1 y Plano Foto 11)
        ConstruirZonaBanderas(root.transform);
    }

    // =========================================================================
    // 1. VENTANILLA DE CAJA (FOTO 5) — Al lado derecho de los ascensores (X = 37.2)
    // =========================================================================
    static void ConstruirZonaCaja(Transform padre)
    {
        GameObject caja = CrearGrupo("Zona_Caja_Pagos", padre);
        float xPared = 37.06f; // Cara Oeste de Muro_SalaAux_Oeste (X = 37.2)

        // Ventanilla horizontal con vidrio + repisa de granito oscuro + 5 barrotes horizontales de acero (Z: 11.0..14.6)
        CrearCaja("Caja_Marco", caja.transform, new Vector3(xPared, 1.55f, 12.8f), new Vector3(0.08f, 1.25f, 3.6f), matMetalGris, false);
        CrearCaja("Caja_Vidrio", caja.transform, new Vector3(xPared + 0.02f, 1.55f, 12.8f), new Vector3(0.03f, 1.15f, 3.48f), matVidrio, false);
        CrearCaja("Caja_Repisa", caja.transform, new Vector3(xPared - 0.10f, 0.94f, 12.8f), new Vector3(0.28f, 0.06f, 3.72f), matLlanta, true);

        for (int i = 0; i < 5; i++)
        {
            float yBar = 1.08f + i * 0.24f;
            CrearCaja($"Caja_Barrote_{i}", caja.transform, new Vector3(xPared - 0.04f, yBar, 12.8f), new Vector3(0.03f, 0.03f, 3.55f), matMetalGris, false);
        }
        // Divisores verticales de la ventanilla
        CrearCaja("Caja_Div_1", caja.transform, new Vector3(xPared - 0.03f, 1.55f, 12.2f), new Vector3(0.03f, 1.18f, 0.04f), matMetalGris, false);
        CrearCaja("Caja_Div_2", caja.transform, new Vector3(xPared - 0.03f, 1.55f, 13.4f), new Vector3(0.03f, 1.18f, 0.04f), matMetalGris, false);

        // Televisor / Pantalla superior con aviso y QR (Foto 5)
        CrearCaja("Caja_TV_Marco", caja.transform, new Vector3(xPared - 0.04f, 2.68f, 12.6f), new Vector3(0.06f, 0.68f, 1.18f), matLlanta, false);
        CrearCaja("Caja_TV_Pantalla", caja.transform, new Vector3(xPared - 0.075f, 2.68f, 12.6f), new Vector3(0.02f, 0.60f, 1.10f), matTvPantalla, false);
        CrearTexto("Caja_TV_Texto", caja.transform, "CONECTA UAGRM\nRegístrate en segundos", new Vector3(xPared - 0.10f, 2.68f, 12.6f), 90f, 0.95f, Color.white);

        // Letrero "CAJA | CUP/PSA"
        CrearCaja("Caja_Letrero_Placa", caja.transform, new Vector3(xPared - 0.03f, 2.38f, 11.45f), new Vector3(0.03f, 0.26f, 0.85f), matCajaLetrero, false);
        CrearTexto("Caja_Letrero_Txt", caja.transform, "CAJA | CUP/PSA", new Vector3(xPared - 0.06f, 2.38f, 11.45f), 90f, 0.85f, new Color(0.08f, 0.18f, 0.48f));

        // Cartelera de corcho a la derecha de la ventanilla (Foto 5)
        CrearCaja("Caja_Cartelera", caja.transform, new Vector3(xPared - 0.03f, 1.60f, 10.65f), new Vector3(0.05f, 1.35f, 0.85f), matCorcho, false);

        // Mesa larga de madera frente a la ventanilla (Foto 5)
        GameObject mesa = CrearGrupo("Caja_Mesa_Madera", caja.transform, new Vector3(36.45f, 0f, 13.75f));
        CrearCaja("Tablero", mesa.transform, new Vector3(0f, 0.78f, 0f), new Vector3(0.58f, 0.06f, 1.75f), matMaderaOsc, true);
        CrearCaja("Pata_1", mesa.transform, new Vector3(-0.22f, 0.38f, -0.78f), new Vector3(0.07f, 0.76f, 0.07f), matMaderaOsc, false);
        CrearCaja("Pata_2", mesa.transform, new Vector3(0.22f, 0.38f, -0.78f), new Vector3(0.07f, 0.76f, 0.07f), matMaderaOsc, false);
        CrearCaja("Pata_3", mesa.transform, new Vector3(-0.22f, 0.38f, 0.78f), new Vector3(0.07f, 0.76f, 0.07f), matMaderaOsc, false);
        CrearCaja("Pata_4", mesa.transform, new Vector3(0.22f, 0.38f, 0.78f), new Vector3(0.07f, 0.76f, 0.07f), matMaderaOsc, false);

        // Puerta de madera marrón al lado derecho de la cartelera (Foto 5: Z = 8.8..10.4)
        CrearCaja("Caja_Puerta_Madera", caja.transform, new Vector3(37.20f, 1.15f, 9.60f), new Vector3(0.06f, 2.30f, 1.54f), matMaderaOsc, true);

        // Letrero "CUIDEMOS EL ASCENSOR" en la pared Este del ascensor (X = 33.75, Foto 5)
        CrearCaja("Letrero_Ascensor_Placa", caja.transform, new Vector3(33.74f, 1.55f, 6.2f), new Vector3(0.03f, 0.24f, 0.42f), matCajaLetrero, false);
        CrearTexto("Letrero_Ascensor_Txt", caja.transform, "CUIDEMOS EL\nASCENSOR", new Vector3(33.78f, 1.55f, 6.2f), -90f, 0.55f, new Color(0.08f, 0.16f, 0.40f));
    }

    // =========================================================================
    // 2. PASILLO BIBLIOTECA Y CI REDES + REJAS CERRADAS CON FIERROS (FOTOS 6-9)
    // =========================================================================
    static void ConstruirPasilloBibliotecaYRedes(Transform padre)
    {
        GameObject pas = CrearGrupo("Pasillo_Biblioteca_CIRedes", padre);
        float zPared = 7.26f; // Cara Sur de los cuartos (Z = 7.4)

        // Pilares cuadrados blancos a lo largo del borde Sur del pasillo (Fotos 3, 6 y 8)
        float[] xsPilares = { 38.0f, 44.5f, 51.0f, 57.5f, 64.0f, 70.5f, 77.0f };
        for (int i = 0; i < xsPilares.Length; i++)
        {
            CrearCaja($"Pilar_Cuadrado_Pasillo_{i + 1}", pas.transform,
                new Vector3(xsPilares[i], 1.75f, 0.55f), new Vector3(0.62f, 3.50f, 0.62f), matParedBlanca, true);
        }

        // Tubos fluorescentes en el techo del pasillo (Foto 6 y 8)
        for (float x = 40.0f; x <= 74.0f; x += 6.5f)
        {
            CrearCaja($"Fluorescente_Pas_{x:0}", pas.transform, new Vector3(x, 3.42f, 4.0f), new Vector3(1.25f, 0.05f, 0.12f), matCajaLetrero, false);
        }

        // Panel gigante AZUL (Informática / Telecomunicaciones, Foto 6)
        CrearCaja("Panel_Azul", pas.transform, new Vector3(40.2f, 1.55f, zPared), new Vector3(4.8f, 2.45f, 0.05f), matPanelAzul, false);
        CrearTexto("Panel_Azul_Txt", pas.transform, "Informática\nCiencias de la Computación", new Vector3(40.2f, 2.0f, zPared - 0.05f), 0f, 1.8f, Color.white);

        // Puerta metálica gris con escudo entre panel azul y verde (Foto 6)
        CrearCaja("Puerta_Gris_Pasillo", pas.transform, new Vector3(44.2f, 1.15f, zPared), new Vector3(1.15f, 2.30f, 0.06f), matMetalGris, true);
        CrearRejillaVentilacion("Vent_Sobre_PuertaGris", pas.transform, new Vector3(44.2f, 2.90f, zPared), 1.15f, 0.95f);

        // Panel gigante VERDE ("Ingeniería en Sistemas", Foto 3 y 6)
        CrearCaja("Panel_Verde", pas.transform, new Vector3(48.6f, 1.55f, zPared), new Vector3(4.2f, 2.45f, 0.05f), matPanelVerde, false);
        CrearTexto("Panel_Verde_Txt", pas.transform, "Ingeniería en\nSistemas", new Vector3(48.6f, 2.05f, zPared - 0.05f), 0f, 1.9f, Color.white);
        CrearRejillaVentilacion("Vent_Sobre_Verde", pas.transform, new Vector3(48.6f, 3.10f, zPared), 4.2f, 0.55f);

        // Placa negra de reconocimiento a la izquierda de la Biblioteca (Foto 7)
        CrearCaja("Placa_Reconocimiento_Bib", pas.transform, new Vector3(51.55f, 1.65f, zPared), new Vector3(1.15f, 0.72f, 0.04f), matPlacaNegra, false);
        CrearTexto("Placa_Rec_Txt", pas.transform, "BIBLIOTECA DE LA F.I.C.C.T.\nRECONOCIMIENTO", new Vector3(51.55f, 1.68f, zPared - 0.04f), 0f, 0.65f, Color.white);

        // --- PUERTA DE LA BIBLIOTECA CON FIERROS CERRADOS (FOTO 7: X = 52.5..55.5, Z = 7.4) ---
        GameObject bibPuerta = CrearGrupo("Puerta_Biblioteca_CerradaFierros", pas.transform);
        // Doble hoja de vidrio detrás de la reja
        CrearCaja("Bib_Vidrio_Izq", bibPuerta.transform, new Vector3(53.25f, 1.17f, 7.42f), new Vector3(1.42f, 2.32f, 0.05f), matVidrio, false);
        CrearCaja("Bib_Vidrio_Der", bibPuerta.transform, new Vector3(54.75f, 1.17f, 7.42f), new Vector3(1.42f, 2.32f, 0.05f), matVidrio, false);
        CrearCaja("Bib_Marco_Centro", bibPuerta.transform, new Vector3(54.0f, 1.17f, 7.40f), new Vector3(0.08f, 2.34f, 0.08f), matMetalGris, false);
        // Reja superior fija (Y = 2.35..3.50)
        CrearRejaFierrosCerrada("Bib_Reja_Superior", bibPuerta.transform, new Vector3(54.0f, 2.92f, 7.26f), 3.05f, 1.15f, 5, false);
        // Reja principal CERRADA con fierros (Y = 0..2.35, Collider sólido para que nadie entre!)
        CrearRejaFierrosCerrada("Bib_Reja_Cerrada_Principal", bibPuerta.transform, new Vector3(54.0f, 1.17f, 7.22f), 3.05f, 2.34f, 11, true);

        // Letrero en relieve "BIBLIOTECA FICCT" + basurero amarillo y azul (Foto 7)
        CrearTexto("Letrero_Bib_Relieve", pas.transform, "BIBLIOTECA FICCT", new Vector3(57.2f, 2.45f, zPared - 0.04f), 0f, 1.6f, new Color(0.18f, 0.20f, 0.24f));
        CrearCaja("Basurero_Pas_Amarillo", pas.transform, new Vector3(57.6f, 0.36f, 6.85f), new Vector3(0.42f, 0.72f, 0.38f), matBasuraAmarillo, true);
        CrearCaja("Basurero_Pas_Azul", pas.transform, new Vector3(61.9f, 0.36f, 6.85f), new Vector3(0.42f, 0.72f, 0.38f), matBasuraAzul, true);

        // Panel gigante ROJO ("Ingeniería en Redes y Telecomunicaciones", Foto 7)
        CrearCaja("Panel_Rojo", pas.transform, new Vector3(60.0f, 1.55f, zPared), new Vector3(3.1f, 2.45f, 0.05f), matPanelRojo, false);
        CrearTexto("Panel_Rojo_Txt", pas.transform, "Ingeniería en\nRedes y Telecom.", new Vector3(60.0f, 2.05f, zPared - 0.05f), 0f, 1.55f, Color.white);

        // Panel TURQUESA antes de CI Redes (Foto 8)
        CrearCaja("Panel_Turquesa", pas.transform, new Vector3(62.7f, 1.55f, zPared), new Vector3(1.55f, 2.45f, 0.05f), matPanelTurquesa, false);

        // --- PUERTA DE CI REDES CON FIERROS CERRADOS (FOTO 9: X = 63.6..65.2, Z = 7.4) ---
        GameObject redesPuerta = CrearGrupo("Puerta_CIRedes_CerradaFierros", pas.transform);
        // Cartel superior "CENTRO INTERNO DE INGENIERÍA EN REDES Y TELECOMUNICACIONES"
        CrearCaja("CIRedes_Cartel_Base", redesPuerta.transform, new Vector3(64.4f, 2.66f, zPared), new Vector3(1.85f, 0.52f, 0.05f), matCajaLetrero, false);
        CrearTexto("CIRedes_Cartel_Txt", redesPuerta.transform, "CENTRO INTERNO DE INGENIERÍA EN\nREDES Y TELECOMUNICACIONES", new Vector3(64.4f, 2.66f, zPared - 0.04f), 0f, 0.72f, new Color(0.06f, 0.16f, 0.36f));
        // Puerta interior de madera (Foto 9) + cartelitos blancos
        CrearCaja("CIRedes_HojaMadera", redesPuerta.transform, new Vector3(64.4f, 1.17f, 7.42f), new Vector3(1.52f, 2.32f, 0.06f), matMaderaOsc, true);
        CrearCaja("CIRedes_Afiche_1", redesPuerta.transform, new Vector3(64.1f, 1.45f, 7.38f), new Vector3(0.32f, 0.36f, 0.01f), matCajaLetrero, false);
        CrearCaja("CIRedes_Afiche_2", redesPuerta.transform, new Vector3(64.7f, 1.45f, 7.38f), new Vector3(0.32f, 0.36f, 0.01f), matCajaLetrero, false);
        // Reja metálica CERRADA con fierros horizontales (Collider sólido para que nadie pueda entrar!)
        CrearRejaFierrosCerrada("CIRedes_Reja_Cerrada", redesPuerta.transform, new Vector3(64.4f, 1.17f, 7.22f), 1.65f, 2.34f, 11, true);

        // Escritorio marrón de madera junto a CI Redes + aire acondicionado arriba (Fotos 8 y 9)
        GameObject esc = CrearGrupo("Escritorio_Pasillo_CIRedes", pas.transform, new Vector3(66.2f, 0f, 6.75f));
        CrearCaja("Tablero", esc.transform, new Vector3(0f, 0.74f, 0f), new Vector3(1.45f, 0.05f, 0.68f), matMaderaOsc, true);
        CrearCaja("Lado_I", esc.transform, new Vector3(-0.68f, 0.37f, 0f), new Vector3(0.06f, 0.74f, 0.64f), matMaderaOsc, false);
        CrearCaja("Lado_D", esc.transform, new Vector3(0.68f, 0.37f, 0f), new Vector3(0.06f, 0.74f, 0.64f), matMaderaOsc, false);
        CrearCaja("Fondo", esc.transform, new Vector3(0f, 0.42f, 0.28f), new Vector3(1.36f, 0.62f, 0.05f), matMaderaOsc, false);
        CrearCaja("AC_Sobre_Escritorio", pas.transform, new Vector3(66.2f, 2.85f, 7.05f), new Vector3(0.82f, 0.55f, 0.35f), matCajaLetrero, false);
    }

    static void CrearRejaFierrosCerrada(string nombre, Transform padre, Vector3 centro, float ancho, float alto, int numBarras, bool conCollider)
    {
        GameObject r = CrearGrupo(nombre, padre, centro);
        // Marco perimetral metálico
        CrearCaja("Marco_Izq", r.transform, new Vector3(-ancho * 0.5f + 0.03f, 0f, 0f), new Vector3(0.06f, alto, 0.06f), matRejaGris, false);
        CrearCaja("Marco_Der", r.transform, new Vector3(ancho * 0.5f - 0.03f, 0f, 0f), new Vector3(0.06f, alto, 0.06f), matRejaGris, false);
        CrearCaja("Marco_Sup", r.transform, new Vector3(0f, alto * 0.5f - 0.03f, 0f), new Vector3(ancho, 0.06f, 0.06f), matRejaGris, false);
        CrearCaja("Marco_Inf", r.transform, new Vector3(0f, -alto * 0.5f + 0.03f, 0f), new Vector3(ancho, 0.06f, 0.06f), matRejaGris, false);
        if (ancho > 2.2f)
            CrearCaja("Marco_Centro", r.transform, Vector3.zero, new Vector3(0.06f, alto, 0.06f), matRejaGris, false);

        for (int i = 0; i < numBarras; i++)
        {
            float t = (i + 0.5f) / numBarras;
            float y = Mathf.Lerp(-alto * 0.5f + 0.08f, alto * 0.5f - 0.08f, t);
            CrearCaja($"Barrote_{i}", r.transform, new Vector3(0f, y, 0f), new Vector3(ancho - 0.08f, 0.06f, 0.04f), matRejaGris, false);
        }

        if (conCollider)
        {
            BoxCollider bc = r.AddComponent<BoxCollider>();
            bc.size = new Vector3(ancho, alto, 0.14f);
            bc.center = Vector3.zero;
        }
    }

    static void CrearRejillaVentilacion(string nombre, Transform padre, Vector3 centro, float ancho, float alto)
    {
        GameObject g = CrearGrupo(nombre, padre, centro);
        int lamas = Mathf.Max(3, Mathf.RoundToInt(alto / 0.14f));
        for (int i = 0; i < lamas; i++)
        {
            float y = Mathf.Lerp(-alto * 0.42f, alto * 0.42f, (float)i / (lamas - 1));
            CrearCaja($"Lama_{i}", g.transform, new Vector3(0f, y, 0f), new Vector3(ancho, 0.04f, 0.08f), matMetalGris, false);
        }
    }

    // =========================================================================
    // 3. PARQUEO GENERAL DE LA FACULTAD (FOTOS 1, 2, 3, 4 Y PLANO 11)
    // =========================================================================
    static void ConstruirParqueoFacultad(Transform padre)
    {
        GameObject parq = CrearGrupo("Parqueo_Facultad", padre);

        // Explanada principal de adoquines del parqueo (X: -4..84, Z: -16.5..0)
        // Nota: mantiene Y = -0.105 para no tapar el disco verde del PuntoEncuentro en (38, 0.02, -6.5)
        CrearCaja("Piso_Adoquin_Parqueo", parq.transform,
            new Vector3(40.0f, -0.105f, -8.25f), new Vector3(88.0f, 0.20f, 16.5f), matAdoquin, true);

        // Acera de concreto en el borde Sur del parqueo (Z: -18.5..-16.5)
        CrearCaja("Acera_Sur_Parqueo", parq.transform,
            new Vector3(40.0f, -0.06f, -17.5f), new Vector3(92.0f, 0.22f, 2.2f), matConcreto, true);

        // Calle vehicular asfaltada más allá del parqueo (Z: -26..-18.6)
        CrearCaja("Calle_Campus_Sur", parq.transform,
            new Vector3(40.0f, -0.14f, -22.5f), new Vector3(104.0f, 0.20f, 8.0f), matAsfalto, false);

        // Seto verde de arbustos a lo largo de la calle + rompemuelles (Foto 1 y 2)
        CrearCaja("Seto_Calle_Oeste", parq.transform, new Vector3(14.0f, 0.45f, -19.2f), new Vector3(18.0f, 0.90f, 0.95f), matSetoVerde, true);
        CrearCaja("Seto_Calle_Centro", parq.transform, new Vector3(42.0f, 0.45f, -19.2f), new Vector3(22.0f, 0.90f, 0.95f), matSetoVerde, true);
        CrearCaja("Rompemuelles", parq.transform, new Vector3(24.0f, 0.04f, -22.5f), new Vector3(1.1f, 0.14f, 6.5f), matAmarillo, false);

        // Líneas amarillas de parqueo y topes amarillos pegados al edificio (Fotos 1, 2 y 3)
        // Dejamos X = 32..44 libre frente al PuntoEncuentro (38, 0, -6.5)
        float[] xsCajones = { 17.5f, 21.0f, 24.5f, 28.0f, 45.5f, 49.0f, 52.5f, 56.0f, 59.5f, 63.0f };
        for (int i = 0; i < xsCajones.Length; i++)
        {
            float x = xsCajones[i];
            CrearCaja($"Linea_Amarilla_{i}", parq.transform, new Vector3(x - 1.7f, 0.006f, -2.8f), new Vector3(0.12f, 0.01f, 5.2f), matAmarillo, false);
            CrearCaja($"Tope_Amarillo_{i}", parq.transform, new Vector3(x, 0.09f, -0.75f), new Vector3(1.85f, 0.16f, 0.22f), matAmarillo, false);
        }

        // Espacio azul de estacionamiento para discapacitados (Foto 4: X = 63.5, Z = -2.8)
        CrearCaja("Espacio_Discapacitados_Azul", parq.transform, new Vector3(63.2f, 0.008f, -2.9f), new Vector3(3.1f, 0.01f, 4.6f), matAzulDiscap, false);

        // 3 Autos estacionados (Foto 1 SUV blanco, Foto 2/3 vagoneta plateada y auto oscuro)
        CrearAuto("Auto_SUV_Blanco", parq.transform, new Vector3(19.2f, 0f, -3.1f), 0f, matAutoBlanco);
        CrearAuto("Auto_Vagoneta_Plata", parq.transform, new Vector3(50.8f, 0f, -3.1f), 0f, matAutoPlata);
        CrearAuto("Auto_Oscuro", parq.transform, new Vector3(47.2f, 0f, -3.1f), 180f, matAutoGris);

        // Galerías/paradas con techo inclinado de calamina y bancas en el borde Sur del parqueo (Fotos 1, 2 y 10)
        CrearTechoCalaminaConBancas("Parada_Calamina_Oeste", parq.transform, new Vector3(25.0f, 0f, -16.8f), 16.0f, 3.2f);
        CrearTechoCalaminaConBancas("Parada_Calamina_Centro", parq.transform, new Vector3(48.0f, 0f, -16.8f), 18.0f, 3.2f);
    }

    static void CrearTechoCalaminaConBancas(string nombre, Transform padre, Vector3 centro, float largo, float fondo)
    {
        GameObject g = CrearGrupo(nombre, padre, centro);
        int postes = Mathf.Max(3, Mathf.RoundToInt(largo / 4.2f) + 1);
        for (int i = 0; i < postes; i++)
        {
            float x = Mathf.Lerp(-largo * 0.46f, largo * 0.46f, (float)i / (postes - 1));
            CrearCaja($"Base_Poste_N_{i}", g.transform, new Vector3(x, 0.25f, fondo * 0.35f), new Vector3(0.38f, 0.50f, 0.38f), matConcreto, true);
            CrearCaja($"Poste_N_{i}", g.transform, new Vector3(x, 1.55f, fondo * 0.35f), new Vector3(0.10f, 2.55f, 0.10f), matMetalGris, false);
            CrearCaja($"Base_Poste_S_{i}", g.transform, new Vector3(x, 0.25f, -fondo * 0.35f), new Vector3(0.38f, 0.50f, 0.38f), matConcreto, true);
            CrearCaja($"Poste_S_{i}", g.transform, new Vector3(x, 1.45f, -fondo * 0.35f), new Vector3(0.10f, 2.35f, 0.10f), matMetalGris, false);
        }

        // Techo de calamina inclinado
        GameObject techo = CrearCaja("Techo_Calamina", g.transform, new Vector3(0f, 2.85f, 0f), new Vector3(largo, 0.08f, fondo + 0.7f), matCalamina, false);
        techo.transform.localRotation = Quaternion.Euler(8f, 0f, 0f);

        // Bancas oscuras debajo de la galería (Fotos 1, 2 y 10)
        int numBancas = Mathf.Max(2, Mathf.RoundToInt(largo / 5.5f));
        for (int b = 0; b < numBancas; b++)
        {
            float bx = Mathf.Lerp(-largo * 0.32f, largo * 0.32f, numBancas == 1 ? 0.5f : (float)b / (numBancas - 1));
            CrearCaja($"Banca_Asiento_{b}", g.transform, new Vector3(bx, 0.46f, 0f), new Vector3(2.1f, 0.08f, 0.50f), matMaderaOsc, true);
            CrearCaja($"Banca_Respaldo_{b}", g.transform, new Vector3(bx, 0.76f, -0.22f), new Vector3(2.1f, 0.40f, 0.07f), matMaderaOsc, false);
            CrearCaja($"Banca_Pata1_{b}", g.transform, new Vector3(bx - 0.85f, 0.23f, 0f), new Vector3(0.08f, 0.46f, 0.44f), matLlanta, false);
            CrearCaja($"Banca_Pata2_{b}", g.transform, new Vector3(bx + 0.85f, 0.23f, 0f), new Vector3(0.08f, 0.46f, 0.44f), matLlanta, false);
        }
    }

    static void CrearAuto(string nombre, Transform padre, Vector3 pos, float rotY, Material matCarroceria)
    {
        GameObject a = CrearGrupo(nombre, padre, pos);
        a.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

        // Chasis + cabina + vidrios
        CrearCaja("Chasis", a.transform, new Vector3(0f, 0.62f, 0f), new Vector3(1.82f, 0.72f, 4.30f), matCarroceria, true);
        CrearCaja("Cabina", a.transform, new Vector3(0f, 1.24f, -0.15f), new Vector3(1.62f, 0.62f, 2.35f), matCarroceria, false);
        CrearCaja("Parabrisas_F", a.transform, new Vector3(0f, 1.24f, 1.04f), new Vector3(1.50f, 0.50f, 0.06f), matCristalAuto, false);
        CrearCaja("Parabrisas_T", a.transform, new Vector3(0f, 1.24f, -1.34f), new Vector3(1.50f, 0.50f, 0.06f), matCristalAuto, false);
        CrearCaja("Ventanas_Lat", a.transform, new Vector3(0f, 1.24f, -0.15f), new Vector3(1.65f, 0.46f, 2.05f), matCristalAuto, false);

        // 4 ruedas
        Vector3[] ruedas =
        {
            new Vector3(-0.88f, 0.34f, 1.32f), new Vector3(0.88f, 0.34f, 1.32f),
            new Vector3(-0.88f, 0.34f, -1.32f), new Vector3(0.88f, 0.34f, -1.32f)
        };
        for (int i = 0; i < ruedas.Length; i++)
        {
            GameObject r = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            r.name = $"Rueda_{i}";
            r.transform.SetParent(a.transform, false);
            r.transform.localPosition = ruedas[i];
            r.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            r.transform.localScale = new Vector3(0.68f, 0.14f, 0.68f);
            if (r.TryGetComponent<Collider>(out var c)) Object.DestroyImmediate(c);
            r.GetComponent<Renderer>().sharedMaterial = matLlanta;
        }
    }

    // =========================================================================
    // 4. PARQUEO DE MOTOS CON TECHO DE CALAMINA Y PASILLO (FOTOS 4, 10 Y 11)
    // =========================================================================
    static void ConstruirParqueoMotos(Transform padre)
    {
        GameObject motos = CrearGrupo("Parqueo_Motos_Y_Pasillo", padre);

        // Pasillo peatonal de concreto a la derecha del parqueo de motos (Foto 10 y Plano 11: X = 76.2..79.4, Z = -16..0)
        CrearCaja("Pasillo_Peatonal_Sur", motos.transform,
            new Vector3(77.8f, -0.08f, -8.2f), new Vector3(3.2f, 0.20f, 16.4f), matConcreto, true);

        // Baranda metálica tubular separando el pasillo del parqueo de motos (Foto 10: X = 76.0)
        for (float z = -14.5f; z <= -2.5f; z += 3.0f)
            CrearCaja($"Baranda_Poste_{z:0}", motos.transform, new Vector3(76.0f, 0.52f, z), new Vector3(0.06f, 1.04f, 0.06f), matMetalGris, true);
        CrearCaja("Baranda_Tubo_Sup", motos.transform, new Vector3(76.0f, 0.96f, -8.5f), new Vector3(0.06f, 0.06f, 12.2f), matMetalGris, false);
        CrearCaja("Baranda_Tubo_Med", motos.transform, new Vector3(76.0f, 0.56f, -8.5f), new Vector3(0.05f, 0.05f, 12.2f), matMetalGris, false);

        // Cobertizo de techo de calamina para las motos (X: 66.5..75.8, Z: -13.5..-3.5, Fotos 4 y 10)
        float xMin = 66.5f, xMax = 75.8f, zMin = -13.5f, zMax = -3.8f;
        float[] xsP = { xMin, (xMin + xMax) * 0.5f, xMax };
        float[] zsP = { zMin, -8.6f, zMax };
        foreach (float px in xsP)
        {
            foreach (float pz in zsP)
            {
                CrearCaja($"Poste_Motos_{px:0}_{pz:0}", motos.transform, new Vector3(px, 1.38f, pz), new Vector3(0.09f, 2.76f, 0.09f), matMetalGris, true);
            }
        }
        GameObject techoM = CrearCaja("Techo_Calamina_Motos", motos.transform,
            new Vector3((xMin + xMax) * 0.5f, 2.86f, (zMin + zMax) * 0.5f),
            new Vector3(xMax - xMin + 0.8f, 0.08f, zMax - zMin + 0.8f), matCalamina, false);
        techoM.transform.localRotation = Quaternion.Euler(0f, 0f, -6f);

        // 6 Motos estacionadas debajo del techo de calamina (Fotos 4 y 10)
        CrearMoto("Moto_1_Delivery", motos.transform, new Vector3(68.2f, 0f, -6.2f), 15f, matMotoRoja, true);
        CrearMoto("Moto_2", motos.transform, new Vector3(70.0f, 0f, -6.2f), 5f, matMotoNegra, false);
        CrearMoto("Moto_3", motos.transform, new Vector3(71.8f, 0f, -6.2f), -8f, matMotoRoja, false);
        CrearMoto("Moto_4", motos.transform, new Vector3(73.6f, 0f, -6.2f), 10f, matMotoNegra, false);
        CrearMoto("Moto_5", motos.transform, new Vector3(72.0f, 0f, -10.8f), -75f, matMotoNegra, false);
        CrearMoto("Moto_6", motos.transform, new Vector3(73.8f, 0f, -10.8f), -85f, matMotoRoja, false);
    }

    static void CrearMoto(string nombre, Transform padre, Vector3 pos, float rotY, Material matTanque, bool conCajaDelivery)
    {
        GameObject m = CrearGrupo(nombre, padre, pos);
        m.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

        // Dos ruedas
        for (int i = 0; i < 2; i++)
        {
            GameObject r = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            r.name = $"Rueda_{i}";
            r.transform.SetParent(m.transform, false);
            r.transform.localPosition = new Vector3(0f, 0.30f, i == 0 ? 0.65f : -0.65f);
            r.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            r.transform.localScale = new Vector3(0.58f, 0.08f, 0.58f);
            if (r.TryGetComponent<Collider>(out var c)) Object.DestroyImmediate(c);
            r.GetComponent<Renderer>().sharedMaterial = matLlanta;
        }
        CrearCaja("Cuerpo", m.transform, new Vector3(0f, 0.62f, 0f), new Vector3(0.32f, 0.38f, 1.35f), matTanque, true);
        CrearCaja("Asiento", m.transform, new Vector3(0f, 0.84f, -0.22f), new Vector3(0.28f, 0.12f, 0.68f), matLlanta, false);
        CrearCaja("Manubrio", m.transform, new Vector3(0f, 1.02f, 0.48f), new Vector3(0.76f, 0.06f, 0.08f), matMetalGris, false);
        if (conCajaDelivery)
            CrearCaja("Caja_Delivery", m.transform, new Vector3(0f, 1.08f, -0.68f), new Vector3(0.46f, 0.44f, 0.46f), matMotoRoja, false);
    }

    // =========================================================================
    // 5. ZONA DE IZADO DE BANDERAS (FOTO 1 Y PLANO 11: X = 6..15, Z = -12)
    // =========================================================================
    static void ConstruirZonaBanderas(Transform padre)
    {
        GameObject band = CrearGrupo("Zona_Izar_Banderas", padre, new Vector3(9.5f, 0f, -12.0f));

        // Base/pedestal de hormigón blanco-gris con borde
        CrearCaja("Pedestal_Banderas", band.transform, new Vector3(0f, 0.22f, 0f), new Vector3(7.4f, 0.44f, 2.2f), matConcreto, true);
        CrearCaja("Seto_Detras_Banderas", band.transform, new Vector3(0f, 0.45f, -1.65f), new Vector3(7.8f, 0.90f, 0.85f), matSetoVerde, true);

        // 1) Bandera de Santa Cruz (Verde - Blanco - Verde)
        CrearMastilYBandera("Bandera_SantaCruz", band.transform, new Vector3(-2.4f, 0.44f, 0f), 7.2f,
            matBanderaVerde, matBanderaBlanco, matBanderaVerde);

        // 2) Bandera de Bolivia (Rojo - Amarillo - Verde) — mástil central un poco más alto
        CrearMastilYBandera("Bandera_Bolivia", band.transform, new Vector3(0f, 0.44f, 0f), 7.8f,
            matBanderaRojo, matBanderaAmarillo, matBanderaVerde);

        // 3) Bandera de la UAGRM / Facultad (Rojo - Azul)
        CrearMastilYBandera("Bandera_UAGRM", band.transform, new Vector3(2.4f, 0.44f, 0f), 7.2f,
            matBanderaRojo, matBanderaAzul, matBanderaAzul);
    }

    static void CrearMastilYBandera(string nombre, Transform padre, Vector3 pos, float altura, Material franjaSup, Material franjaMed, Material franjaInf)
    {
        GameObject m = CrearGrupo(nombre, padre, pos);
        GameObject asta = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        asta.name = "Mastil";
        asta.transform.SetParent(m.transform, false);
        asta.transform.localPosition = new Vector3(0f, altura * 0.5f, 0f);
        asta.transform.localScale = new Vector3(0.09f, altura * 0.5f, 0.09f);
        asta.GetComponent<Renderer>().sharedMaterial = matMetalGris;

        // Paño de bandera con 3 franjas horizontales
        float yTop = altura - 0.55f;
        CrearCaja("Franja_Sup", m.transform, new Vector3(0.72f, yTop + 0.28f, 0f), new Vector3(1.38f, 0.28f, 0.04f), franjaSup, false);
        CrearCaja("Franja_Med", m.transform, new Vector3(0.72f, yTop, 0f), new Vector3(1.38f, 0.28f, 0.04f), franjaMed, false);
        CrearCaja("Franja_Inf", m.transform, new Vector3(0.72f, yTop - 0.28f, 0f), new Vector3(1.38f, 0.28f, 0.04f), franjaInf, false);
    }

    // =========================================================================
    // MATERIALES Y UTILIDADES
    // =========================================================================
    static void CargarMateriales()
    {
        if (!AssetDatabase.IsValidFolder(CarpetaMat))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materiales"))
                AssetDatabase.CreateFolder("Assets", "Materiales");
            AssetDatabase.CreateFolder("Assets/Materiales", "Parqueo");
        }

        // Reutiliza la textura de adoquines de la plaza si existe
        matAdoquin = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Plaza/Mat_Plaza_Adoquin.mat")
                     ?? ObtenerOCrearColor("Mat_Parq_Adoquin", new Color(0.66f, 0.40f, 0.34f), 0f, 0.18f);
        matConcreto = ObtenerOCrearColor("Mat_Parq_Concreto", new Color(0.76f, 0.76f, 0.74f), 0f, 0.2f);
        matAsfalto = ObtenerOCrearColor("Mat_Parq_Asfalto", new Color(0.26f, 0.27f, 0.29f), 0f, 0.12f);
        matCalamina = ObtenerOCrearColor("Mat_Parq_Calamina", new Color(0.70f, 0.73f, 0.76f), 0.55f, 0.55f);
        matAmarillo = ObtenerOCrearColor("Mat_Parq_Amarillo", new Color(0.92f, 0.76f, 0.14f), 0f, 0.3f);
        matAzulDiscap = ObtenerOCrearColor("Mat_Parq_AzulDiscap", new Color(0.20f, 0.56f, 0.76f), 0f, 0.25f);
        matMetalGris = ObtenerOCrearColor("Mat_Parq_MetalGris", new Color(0.62f, 0.65f, 0.68f), 0.65f, 0.55f);
        matRejaGris = ObtenerOCrearColor("Mat_Parq_RejaGris", new Color(0.38f, 0.44f, 0.48f), 0.45f, 0.45f);
        matMaderaOsc = ObtenerOCrearColor("Mat_Parq_MaderaOsc", new Color(0.42f, 0.26f, 0.16f), 0f, 0.3f);
        matCorcho = ObtenerOCrearColor("Mat_Parq_Corcho", new Color(0.68f, 0.54f, 0.36f), 0f, 0.12f);
        matParedBlanca = ObtenerOCrearColor("Mat_Parq_ParedBlanca", new Color(0.91f, 0.91f, 0.90f), 0f, 0.2f);
        matVidrio = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Edificio/Mat_Vidrio_Auditorio.mat")
                    ?? ObtenerOCrearColor("Mat_Parq_Vidrio", new Color(0.60f, 0.78f, 0.88f), 0.1f, 0.85f);

        matPanelAzul = ObtenerOCrearColor("Mat_Panel_Azul", new Color(0.10f, 0.46f, 0.76f), 0f, 0.35f);
        matPanelVerde = ObtenerOCrearColor("Mat_Panel_Verde", new Color(0.45f, 0.72f, 0.14f), 0f, 0.35f);
        matPanelRojo = ObtenerOCrearColor("Mat_Panel_Rojo", new Color(0.78f, 0.18f, 0.14f), 0f, 0.35f);
        matPanelTurquesa = ObtenerOCrearColor("Mat_Panel_Turquesa", new Color(0.14f, 0.66f, 0.58f), 0f, 0.35f);
        matPlacaNegra = ObtenerOCrearColor("Mat_Placa_Negra", new Color(0.12f, 0.14f, 0.16f), 0.2f, 0.6f);

        matAutoBlanco = ObtenerOCrearColor("Mat_Auto_Blanco", new Color(0.95f, 0.95f, 0.96f), 0.25f, 0.75f);
        matAutoPlata = ObtenerOCrearColor("Mat_Auto_Plata", new Color(0.74f, 0.76f, 0.78f), 0.55f, 0.72f);
        matAutoGris = ObtenerOCrearColor("Mat_Auto_Gris", new Color(0.24f, 0.26f, 0.30f), 0.4f, 0.7f);
        matLlanta = ObtenerOCrearColor("Mat_Llanta", new Color(0.11f, 0.11f, 0.12f), 0.05f, 0.25f);
        matCristalAuto = ObtenerOCrearColor("Mat_Cristal_Auto", new Color(0.16f, 0.22f, 0.28f), 0.3f, 0.85f);
        matMotoRoja = ObtenerOCrearColor("Mat_Moto_Roja", new Color(0.78f, 0.12f, 0.12f), 0.3f, 0.7f);
        matMotoNegra = ObtenerOCrearColor("Mat_Moto_Negra", new Color(0.14f, 0.15f, 0.17f), 0.35f, 0.65f);
        matSetoVerde = ObtenerOCrearColor("Mat_Seto_Verde", new Color(0.18f, 0.42f, 0.14f), 0f, 0.1f);
        matBasuraAmarillo = ObtenerOCrearColor("Mat_Pas_BasAmarillo", new Color(0.90f, 0.76f, 0.12f), 0f, 0.35f);
        matBasuraAzul = ObtenerOCrearColor("Mat_Pas_BasAzul", new Color(0.12f, 0.28f, 0.68f), 0f, 0.35f);

        matBanderaVerde = ObtenerOCrearColor("Mat_Band_Verde", new Color(0.08f, 0.52f, 0.22f), 0f, 0.15f);
        matBanderaBlanco = ObtenerOCrearColor("Mat_Band_Blanco", new Color(0.96f, 0.96f, 0.96f), 0f, 0.15f);
        matBanderaRojo = ObtenerOCrearColor("Mat_Band_Rojo", new Color(0.82f, 0.12f, 0.14f), 0f, 0.15f);
        matBanderaAmarillo = ObtenerOCrearColor("Mat_Band_Amarillo", new Color(0.95f, 0.82f, 0.10f), 0f, 0.15f);
        matBanderaAzul = ObtenerOCrearColor("Mat_Band_Azul", new Color(0.10f, 0.24f, 0.64f), 0f, 0.15f);

        matTvPantalla = ObtenerOCrearColor("Mat_Caja_TV", new Color(0.14f, 0.34f, 0.68f), 0.1f, 0.7f, new Color(0.12f, 0.26f, 0.55f));
        matCajaLetrero = ObtenerOCrearColor("Mat_Caja_Letrero", new Color(0.94f, 0.95f, 0.97f), 0f, 0.3f);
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

    static void CrearTexto(string nombre, Transform padre, string texto, Vector3 pos, float rotY, float tam, Color color)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.fontSize = tam;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.rectTransform.sizeDelta = new Vector2(4.2f, 1.4f);
    }
}
