using UnityEngine;

public class starController : MonoBehaviour
{
    // Tag configurable para el jugador (por defecto 'Player')
    public string playerTag = "Player";
    public int value = 3;
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;
        if (collision == null) return;

        // Usar root por si el collider está en un hijo
        if (collision.transform.root.CompareTag(playerTag))
        {
            collected = true;
            if (GameEngine.instance != null)
            {
                GameEngine.instance.AñadirPuntos(value);
                // Star also gives extra time
                GameEngine.instance.AñadirTiempo(5);
            }
            else
                Debug.LogWarning("GameEngine.instance es null. No se pudo añadir puntos/tiempo.");

            Destroy(gameObject);
        }
    }
}