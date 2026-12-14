# Simulador de Evacuación ante Incendios — Edificio FICCT (Unity 6)

Proyecto interactivo en primera persona desarrollado en **Unity 6 (`6000.4.9f1`, URP)** que recrea el edificio completo de 4 pisos + Planta Baja, la plaza exterior, el parqueo con techo de calamina y la zona de encuentro, integrando evacuación de 24 personas con `NavMesh`, extintor funcional, propagación dinámica de fuego y humo, derrumbes/rutas bloqueadas, señalización de emergencia con Shader Graph y rescate de civiles.

---

## Cómo ejecutar el juego (sin abrir Unity)

1. Abre la carpeta **`Build/`** dentro del proyecto (`EvacuacionesClase/Build/`).
2. Ejecuta **`EvacuacionesClase.exe`** (Windows 64-bit).
3. No requiere tener Unity instalado ni abierto.

---

## Controles

| Tecla / Botón | Acción |
| :--- | :--- |
| **`W` `A` `S` `D`** | Moverse en primera persona |
| **`Mouse`** | Mirar alrededor |
| **`Shift Izquierdo`** | Correr (estando de pie) |
| **`C`** (alternar) / **`Ctrl`** (mantener) | Agacharse (reduce significativamente el daño por humo) |
| **`E`** | Recoger un extintor cercano / Abrir o cerrar puertas |
| **`Click Izquierdo`** o **`F`** | Disparar chorro de espuma del extintor (apaga fuegos pequeños) |
| **`Click Derecho`** | Abrir o cerrar cualquier puerta interactiva |
| **`R`** | Reiniciar la escena (al ganar o perder) |

---

## Misiones y Objetivos

1. **Prepararse antes de la alarma:** al iniciar, las 24 personas caminan realizando rutinas cotidianas por pasillos, aulas, laboratorios y oficinas. Recoge un **extintor** con **`E`** (hay uno justo junto al punto de inicio en Planta Baja y otros en pisos superiores).
2. **Al sonar la alarma:** se cortan todas las luces normales del edificio, se encienden las luces rojas de emergencia y las señales luminosas de salida cambian de estado. Comienza el humo y la propagación progresiva del incendio.
3. **Sofocar fuegos pequeños y evitar fuegos grandes:** usa el extintor (**Click Izq / `F`**) para apagar los **fuegos pequeños** que van surgiendo por todo el edificio. Los **fuegos grandes** no se pueden apagar y obligan a evacuar.
4. **Protegerse del humo:** en pisos superiores el humo quita más vida cuanto más alto estés (`Planta Baja = sin daño`, `Piso 1 < Piso 2 < Piso 3 < Piso 4`). **Agáchate con `C` o `Ctrl`** para reducir el daño. Al salir al aire libre (zona segura, parqueo, plaza, puente o terraza abierta) el humo se despeja por completo.
5. **Sortear rutas bloqueadas y derrumbes:**
   - En **Planta Baja**, a los 9 segundos el pasillo Este junto a los ascensores se bloquea con un derrumbe (`NavMeshObstacle` con `carving`), obligando a rodear por el lado Oeste.
   - Entre el **Piso 3 y el Piso 2**, un derrumbe abre un hueco en el pasillo del 3er piso que bloquea el centro del 2do piso (si caes al lado de los baños puedes subir la losa inclinada hacia las escaleras, pero desde las escaleras no se puede pasar al otro lado).
6. **Misión principal — Rescatar a los 4 civiles con sistema de puntaje:** localiza y acércate a las personas que necesitan guía para llevarlas a la zona segura (`Punto de Encuentro`):
   - **Ing. Peinado (Decano FICCT)** — Oficina del Decanato en el 2do piso (sobre la terraza, sin pasillo): **`+50 pts`**
   - **Vegetta777** — Terraza del 1er piso: **`+30 pts`**
   - **Estudiante Pasillo P2** — Pasillo del 2do piso: **`+20 pts`**
   - **Estudiante Auditorio** — Salón Auditorio del 4to piso: **`+10 pts`**
   - Al rescatar a todos aparece la pantalla de victoria **`¡TODOS ESTÁN A SALVO!`** con el puntaje total (**`110 pts`**).

---

## Dónde está implementado cada requerimiento

| Requerimiento | Archivo(s) donde está implementado | Detalle técnico |
| :--- | :--- | :--- |
| **1. Más de 20 personas con NavMesh, Rescate y Sistema de Puntaje Componentizado** | `Assets/Scripts/Emergencia/CivilRescatable.cs`<br>`Assets/Scripts/Emergencia/SistemaPuntajeRescate.cs`<br>`Assets/Scripts/Emergencia/PersonaEvacuando.cs`<br>`Assets/Editor/PobladorPersonas.cs`<br>`Assets/Scripts/Emergencia/AnimacionMinecraft.cs` | 24 personas estilo Minecraft (incluyendo Ing. Peinado en el Decanato del 2do piso, Vegetta777 en la terraza, Dino Verde con cara humana y Hot Dog). `CivilRescatable` (SRP) define nombre, rol y puntos de cada rescatable (`50/30/20/10 pts`) y emite el evento `AlRescatarCivil` (Patrón Observer). `SistemaPuntajeRescate` escucha el evento, suma puntos, actualiza el HUD y muestra `"¡TODOS ESTÁN A SALVO!"` con el puntaje final. |
| **2. Extintor (raycast + partículas, apaga fuegos pequeños y no apaga fuegos grandes)** | `Assets/Scripts/Emergencia/ExtintorRecogible.cs`<br>`Assets/Scripts/Emergencia/ControladorExtintor.cs`<br>`Assets/Scripts/Emergencia/Fuego.cs` | 5 extintores recogibles con `E`. `ControladorExtintor` instancia el modelo en mano con `ParticleSystem` de espuma y lanza `Physics.RaycastAll` contra `Fuego.IntentarApagar()`. Los focos con `esFuegoGrande = true` rechazan el apagado y avisan que se debe evacuar. |
| **3. Propagación del fuego y humo + agacharse** | `Assets/Scripts/Emergencia/Fuego.cs`<br>`Assets/Scripts/Emergencia/PropagadorIncendio.cs`<br>`Assets/Scripts/Emergencia/HumoAmbiente.cs`<br>`Assets/Scripts/ControladorPrimeraPersona.cs`<br>`Assets/Scripts/Emergencia/SaludJugador.cs` | Corrutina `CrecerConElTiempo()` en cada fuego; `PropagadorIncendio` activa focos por oleadas y genera continuamente nuevos fuegos apagables en 30 puntos de los 5 niveles. `ControladorPrimeraPersona` gestiona el agachado (`C`/`Ctrl`). `SaludJugador` aplica menor daño agachado y escala el daño por piso (sin daño en PB). `HumoAmbiente` despeja la niebla al aire libre. |
| **4. Ruta bloqueada con `NavMeshObstacle` (`carving`) + Derrumbe Piso 3 → Piso 2** | `Assets/Scripts/Emergencia/RutaBloqueada.cs`<br>`Assets/Scripts/Emergencia/PersonaEvacuando.cs`<br>`Assets/Editor/ConstruirEdificioCompleto.cs` | `RutaBloqueada` activa a los 9 s un derrumbe con `NavMeshObstacle` (`carving = true`) en Planta Baja, forzando el recálculo de rutas de los agentes. Adicionalmente, `CrearLosaPiso2ConHuecoDerrumbe` y `ConstruirDerrumbePiso2` crean el hueco en el Piso 3 y el bloqueo con salida unidireccional en el Piso 2. |
| **5. Señalización con Shader Graph e iluminación de emergencia (corte de luces normales)** | `Assets/Shaders/SG_SenalEmergencia.shadergraph`<br>`Assets/Materiales/Mat_SenalEmergencia.mat`<br>`Assets/Scripts/Emergencia/SenalSalidaEmergencia.cs`<br>`Assets/Scripts/Emergencia/LucesAlarma.cs` | Shader Graph URP (`Shader Graphs/SG_SenalEmergencia`) con estados `Normal` (verde fijo), `Emergencia` (ámbar parpadeante) y `Bloqueada` (rojo parpadeando rápido). Al iniciar la emergencia, `LucesAlarma.Activar()` apaga las 20 luces normales y deja activas solo las 15 luces de emergencia y las señales luminosas. |
| **6. Puertas funcionales (abrir y cerrar)** | `Assets/Scripts/Emergencia/PuertaInteractiva.cs`<br>`Assets/Scripts/Emergencia/ControladorPuertas.cs` | Más de 90 puertas interactivas (aulas, laboratorios, oficinas, baños, vidrio de terraza/Auditorio/laboratorios y puerta corrediza). Se abren/cierran con `Click Der` o `E`, bloquean al jugador cerradas y permiten el paso de NPCs. |
| **7. Arquitectura completa del edificio, exteriores y decoración navideña** | `Assets/Editor/ConstruirEdificioCompleto.cs`<br>`Assets/Editor/MobiliarioEdificio.cs`<br>`Assets/Editor/ConstruirPlazaExterior.cs`<br>`Assets/Editor/ConstruirParqueoYPasilloPB.cs`<br>`Assets/Editor/DecoradorNavideno.cs` | Edificio de 5 niveles (PB + 4 pisos), aulas, laboratorios PC/iMac, oficinas administrativas, Salón Auditorio, baños H/M completos, ventanilla de Caja, pasillo con rejas cerradas en Biblioteca y CI Redes, plaza con mesas de ajedrez y cancha, parqueo con techo de calamina, motos, banderas, puente de entrada principal con toldos y decoración navideña completa. |
| **8. Escena principal y ejecutable** | `Assets/Scenes/Escenario.unity`<br>`Build/EvacuacionesClase.exe` | Escena principal lista para jugar y compilación standalone de Windows 64-bit. |
