using UnityEngine;

public class coinController : MonoBehaviour
{
    // Tag configurable para el jugador (por defecto 'Player')
    public string playerTag = "Player";
    public int value = 1; // Valor por defecto (moneda = 1, star = 3)
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;
        if (collision == null) return;

        // Use root in case collider is on a child object
        if (collision.transform.root.CompareTag(playerTag))
        {
            collected = true;
            if (GameEngine.instance != null)
                GameEngine.instance.AñadirPuntos(value);
            else
                Debug.LogWarning("GameEngine.instance es null. No se pudo añadir puntos.");

            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
