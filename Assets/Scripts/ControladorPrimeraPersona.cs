using UnityEngine;
using UnityEngine.InputSystem;

// Mueve al jugador en primera persona con CharacterController e Input Actions.
// Soporta agacharse con [C] (alternar) o manteniendo [Ctrl Izq] para reducir el daño del humo.
[RequireComponent(typeof(CharacterController))]
public class ControladorPrimeraPersona : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] InputActionReference accionMover;
    [SerializeField] InputActionReference accionMirar;
    [SerializeField] InputActionReference accionCorrer;

    [Header("Velocidades (m/s)")]
    [SerializeField] float velocidadCaminar = 3.2f;
    [SerializeField] float velocidadCorrer = 5.4f;
    [SerializeField] float velocidadAgachado = 2.0f;
    [SerializeField] float gravedad = -20f;

    [Header("Agacharse")]
    [SerializeField] float alturaAgachado = 1.1f;
    [SerializeField] float alturaCamaraAgachado = 0.85f;
    [SerializeField] float suavizadoAgacharse = 10f;

    [Header("Mirada")]
    [SerializeField] float sensibilidad = 0.12f;
    [SerializeField] float limiteVertical = 85f;

    CharacterController controlador;
    float velocidadVertical;
    float giroVertical;
    float alturaPie;
    float centroYPie;
    float alturaCamaraPie;
    bool agachadoAlternado;
    bool agachado;

    public bool EstaAgachado => agachado;
    public Transform Camara => camara;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        alturaPie = controlador.height;
        centroYPie = controlador.center.y;
        alturaCamaraPie = camara != null ? camara.localPosition.y : 1.6f;
    }

    void OnEnable()
    {
        if (accionMover != null) accionMover.action.Enable();
        if (accionMirar != null) accionMirar.action.Enable();
        if (accionCorrer != null) accionCorrer.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        ActualizarAgachado();
        Mirar();
        Mover();
    }

    void ActualizarAgachado()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                agachadoAlternado = !agachadoAlternado;
            }
            bool ctrlPresionado = Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed;
            agachado = agachadoAlternado || ctrlPresionado;
        }

        float objetivoAltura = agachado ? alturaAgachado : alturaPie;
        float objetivoCentroY = agachado ? alturaAgachado * 0.5f : centroYPie;
        float objetivoCamY = agachado ? alturaCamaraAgachado : alturaCamaraPie;

        float k = Mathf.Clamp01(Time.deltaTime * suavizadoAgacharse);
        controlador.height = Mathf.Lerp(controlador.height, objetivoAltura, k);
        Vector3 c = controlador.center;
        c.y = Mathf.Lerp(c.y, objetivoCentroY, k);
        controlador.center = c;

        if (camara != null)
        {
            Vector3 p = camara.localPosition;
            p.y = Mathf.Lerp(p.y, objetivoCamY, k);
            camara.localPosition = p;
        }
    }

    void Mirar()
    {
        if (accionMirar == null || camara == null) return;
        Vector2 raton = accionMirar.action.ReadValue<Vector2>() * sensibilidad;

        transform.Rotate(0f, raton.x, 0f);
        giroVertical = Mathf.Clamp(giroVertical - raton.y, -limiteVertical, limiteVertical);
        camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
    }

    void Mover()
    {
        if (accionMover == null) return;
        Vector2 entrada = accionMover.action.ReadValue<Vector2>();
        float velocidad;
        if (agachado)
        {
            velocidad = velocidadAgachado;
        }
        else
        {
            velocidad = (accionCorrer != null && accionCorrer.action.IsPressed()) ? velocidadCorrer : velocidadCaminar;
        }

        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Vector3 movimiento = direccion * velocidad;

        if (controlador.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }
        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controlador.Move(movimiento * Time.deltaTime);
    }

    // CharacterController impide mover al jugador directamente: se apaga, se mueve y se enciende.
    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
        velocidadVertical = 0f;
    }
}
