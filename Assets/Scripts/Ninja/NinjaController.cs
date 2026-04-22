using UnityEngine;
using TMPro;

public class NinjaController : MonoBehaviour
{
    private const string AxisName = "Horizontal";
    public Animator animator;
    float movement;
    public float movimientoSpeed = 5f;
    Rigidbody2D rb;
    private Vector3 originalScale;

    public LayerMask capaPiso;
    public float groundCheckRadius = 0.2f;
    public Transform detectarPiso;
    public Vector2 detectarPisoOffset = new Vector2(0f, -0.5f);
    public bool estaPiso;

    // Contador de pasos por dirección
    public float distanciaParaPaso = 0.2f; // umbral por paso
    private Vector3 posicionAnterior;
    private float acumulado = 0f;
    public int pasosDerecha = 0;
    public int pasosIzquierda = 0;

    // Texto opcional en pantalla (TextMeshPro)
    public TMP_Text textoPasos;
    // Tiempo de juego (Ejercicio 2)
    public int tiempo = 0; // segundos completos
    private float tiempoAcumulado = 0f; // acumulador de fracciones de segundo
    public string objetivoTag = "Goal"; // tag del objeto objetivo (configurable)
    public TMP_Text textoTiempo; // texto opcional para mostrar tiempo

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        originalScale = transform.localScale;
        posicionAnterior = transform.position;

        // Crear detectarPiso si no fue asignado
        if (detectarPiso == null)
        {
            GameObject go = new GameObject("DetectarPiso");
            go.transform.SetParent(transform);
            go.transform.localPosition = detectarPisoOffset;
            detectarPiso = go.transform;
        }

        // Si capaPiso no está asignada usar Default temporalmente
        if (capaPiso == 0)
            capaPiso = LayerMask.GetMask("Default");
    }

    void Update()
    {
        movement = Input.GetAxis(AxisName);

        // Dirección del personaje (flip) — conserva la escala original y solo invierte el eje X
        if (movement > 0f)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (movement < 0f)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);

        // Detectar suelo
        if (detectarPiso != null)
            estaPiso = Physics2D.OverlapCircle(detectarPiso.position, groundCheckRadius, capaPiso);
        else
            estaPiso = false;

        // Animaciones (si existen)
        if (animator != null)
        {
            animator.SetFloat("velocidadX", Mathf.Abs(movement));
            animator.SetFloat("velocidadY", rb != null ? rb.linearVelocity.y : 0f);
        }

        // Contador de pasos: acumular solo desplazamiento horizontal
        float distanciaX = Mathf.Abs(transform.position.x - posicionAnterior.x);
        acumulado += distanciaX;

        // Tiempo de juego: aumentar cada segundo
        tiempoAcumulado += Time.deltaTime;
        if (tiempoAcumulado >= 1f)
        {
            int segundos = Mathf.FloorToInt(tiempoAcumulado);
            tiempo += segundos;
            tiempoAcumulado -= segundos;
        }

        // Cuando acumulado supera el umbral y el personaje está en el suelo,
        // incrementa el contador correspondiente según la dirección actual
        if (acumulado >= distanciaParaPaso && Mathf.Abs(movement) > 0.1f && estaPiso)
        {
            if (movement > 0f)
                pasosDerecha++;
            else if (movement < 0f)
                pasosIzquierda++;

            acumulado = 0f;
        }

        posicionAnterior = transform.position;

        // Actualizar UI si existe
        if (textoPasos != null)
            textoPasos.text = "Derecha: " + pasosDerecha + "   Izquierda: " + pasosIzquierda;

        if (textoTiempo != null)
            textoTiempo.text = "Tiempo: " + tiempo + " s";
    }

    private void FixedUpdate()
    {
        if (rb != null)
            rb.linearVelocity = new Vector2(movement * movimientoSpeed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null)
            return;

        // Detectar objetivo por tag o por componente de moneda (coinController)
        bool esObjetivo = other.CompareTag(objetivoTag) || other.GetComponent<coinController>() != null;
        if (esObjetivo)
        {
            // Mostrar tiempo final
            Debug.Log("Tiempo final: " + tiempo + " s");
            if (textoTiempo != null)
                textoTiempo.text = "Tiempo final: " + tiempo + " s";

            // Reiniciar cronómetro
            tiempo = 0;
            tiempoAcumulado = 0f;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (detectarPiso != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(detectarPiso.position, groundCheckRadius);
        }
    }
}
