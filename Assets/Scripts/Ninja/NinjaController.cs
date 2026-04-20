using UnityEngine;
using TMPro;

public class NinjaController : MonoBehaviour
{
    private const string AxisName = "Horizontal";
    public Animator animator;
    float movement;
    public float movimientoSpeed = 5f;
    Rigidbody2D rb;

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

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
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

        // Dirección del personaje (flip)
        if (movement > 0f) transform.localScale = new Vector3(1, 1, 1);
        else if (movement < 0f) transform.localScale = new Vector3(-1, 1, 1);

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
    }

    private void FixedUpdate()
    {
        if (rb != null)
            rb.linearVelocity = new Vector2(movement * movimientoSpeed, rb.linearVelocity.y);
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
