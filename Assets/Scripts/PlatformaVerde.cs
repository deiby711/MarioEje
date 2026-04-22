using UnityEngine;

public class PlatformaVerde : MonoBehaviour
{
    public int puntosPoSalto = 10;
    private bool yaContabilizado = false;

    // Se llama cuando algo ENTRA en el trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            MarioControl mario = collision.GetComponent<MarioControl>();
            if (mario != null && !yaContabilizado)
            {
                mario.AñadirPuntos(puntosPoSalto);
                yaContabilizado = true;
                Debug.Log($"✅ ¡Entraste en plataforma VERDE! +{puntosPoSalto} puntos");
            }
        }
    }

    // Se llama cuando algo SALE del trigger
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            yaContabilizado = false;  // Resetea para la próxima entrada
        }
    }
}

