using System.Runtime.CompilerServices;
using TMPro;
using Unity.Profiling;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class MarioControl : MonoBehaviour
{
    private const string AxisName = "Horizontal";
    GameObject mario;
    public Animator animator;
    float movement;
    public float movimientoSpeed = 5f;
    Rigidbody2D rb;
    private Vector3 originalScale;
    public bool canControl = true;

    public LayerMask capaPiso;
    public float groundCheckRadius = 0.2f;
    public Transform detectarPiso;
    public bool estaPiso;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Puntuación
    // Puntuación
    public int puntuacion = 0;
    public int puntosPoSalto = 10;
    public TextMeshProUGUI textoPuntuacion;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        originalScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        movement = Input.GetAxis(AxisName);
        // Only flip the sprite when input is significant to avoid flipping when idle (dead zone)
        float deadZone = 0.1f;
        if (movement > deadZone)
        {
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
        else if (movement < -deadZone)
        {
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }

        estaPiso = Physics2D.OverlapCircle(
            detectarPiso.position,
            groundCheckRadius,
            capaPiso);

        // If controls are disabled (e.g., Game Over), stop processing input
        if (!canControl)
        {
            animator.SetFloat("velocidadX", 0f);
            animator.SetBool("estaPiso", estaPiso);
            animator.SetFloat("velocidadY", rb.linearVelocity != null ? rb.linearVelocity.y : 0f);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space) && estaPiso)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 6f);
        }

        animator.SetFloat("velocidadX", Mathf.Abs(movement));
        animator.SetBool("estaPiso", estaPiso);
        animator.SetFloat("velocidadY", rb.linearVelocity.y);


        // Debug.Log(movement);

    }

    private void FixedUpdate()
    {
        if (!canControl)
        {
            if (rb != null)
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(movement * movimientoSpeed, rb.linearVelocity.y);
    }
    public void AñadirPuntos(int cantidad)
    {
        puntuacion += cantidad;
        ActualizarPuntuacion();
        Debug.Log($"✅ +{cantidad} puntos. Total: {puntuacion}");
    }

    // Called by GameEngine to reset player position and velocity on respawn
    public void ResetToSpawn(Vector3 spawnPos)
    {
        transform.position = spawnPos;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        // Allow control after respawn
        canControl = true;
    }

    // Actualiza el texto de UI
    private void ActualizarPuntuacion()
    {
        if (textoPuntuacion != null)
        {
            textoPuntuacion.text = $"Puntuación: {puntuacion}";
        }
    }


}