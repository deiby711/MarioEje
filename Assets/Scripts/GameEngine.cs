using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEngine : MonoBehaviour
{
    public  static GameEngine instance;
    public TMP_Text coinText;
    public TMP_Text vidasText;
    public TMP_Text gameOverText;
    public int tiempoRestante = 30;
    public TMP_Text timerText;
    private Coroutine timerRoutine;
    public int puntos;
    public TMP_Text puntosText;

    public int monedas;
    public int vidas = 3;
    private Transform playerTransform;
    private Vector3 playerSpawnPos;
    private MarioControl playerControl;
    

    // Reset game state when restarting
    public void ResetGame()
    {
        vidas = 3;
        monedas = 0;
        tiempoRestante = 30;
        Debug.Log("GameEngine: ResetGame called. vidas reset to 3, monedas to 0.");
        UpdateVidasText();
        // Reset player position if cached
        if (playerControl != null)
            playerControl.ResetToSpawn(playerSpawnPos);
        // Hide Game Over overlay if present and re-enable control
        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);
        if (playerControl != null)
            playerControl.canControl = true;

        // Restart timer
        StopTimer();
        StartTimer();
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            // Make sure the game engine persists between scenes if desired
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            // If another instance already exists, destroy this duplicate GameObject
            Destroy(gameObject);
            return;
        }
    }
    
    
    
    
   // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Cache player and spawn position (player tag expected: "Player")
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerSpawnPos = playerTransform.position;
            playerControl = playerObj.GetComponent<MarioControl>();
        }

        // Hide Game Over overlay at start of gameplay scene
        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        UpdateVidasText();

        // Initialize and start level timer
        UpdateTimerText();
        StartTimer();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Timer control
    public void AñadirTiempo(int segundos)
    {
        tiempoRestante += segundos;
        Debug.Log($"Tiempo añadido: {segundos}. Tiempo restante: {tiempoRestante}");
        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        if (timerText != null)
            timerText.text = "Tiempo: " + tiempoRestante;
    }

    private void StartTimer()
    {
        if (timerRoutine == null)
            timerRoutine = StartCoroutine(TimerCoroutine());
    }

    private void StopTimer()
    {
        if (timerRoutine != null)
        {
            StopCoroutine(timerRoutine);
            timerRoutine = null;
        }
    }

    private System.Collections.IEnumerator TimerCoroutine()
    {
        while (tiempoRestante > 0)
        {
            yield return new WaitForSeconds(1f);
            tiempoRestante--;
            UpdateTimerText();
            if (tiempoRestante <= 0)
            {
                // Time up
                if (gameOverText != null)
                    gameOverText.text = "PERDISTE";
                GameOver("PERDISTE");
                yield break;
            }
        }
        timerRoutine = null;
    }
    public  void SumarMonedas()
    {
        monedas++;
        //Debug.Log(monedas);
        if (coinText != null)
            coinText.text = "Monedas: " + monedas;
        else
            Debug.LogWarning("GameEngine.coinText no está asignado. Monedas: " + monedas);
    }

    // Añade puntos al contador global según el valor del objeto recogido
    public void AñadirPuntos(int cantidad)
    {
        puntos += cantidad;
        Debug.Log($"Puntos añadidos: {cantidad}. Total puntos: {puntos}");
        if (puntosText != null)
            puntosText.text = "Puntos: " + puntos;
    }

    public void RestarVidas()
    {
        if (vidas > 0)
        {
            vidas--;
            Debug.Log("Vidas restantes: " + vidas);
            UpdateVidasText();

            if (vidas == 0)
            {
                GameOver();
            }
            else
            {
                RespawnPlayer();
            }
        }
    }

    private void UpdateVidasText()
    {
        if (vidasText != null)
            vidasText.text = "Vidas: " + vidas;
    }

    private void RespawnPlayer()
    {
        if (playerControl != null)
        {
            playerControl.ResetToSpawn(playerSpawnPos);
        }
        else if (playerTransform != null)
        {
            playerTransform.position = playerSpawnPos;
            var rb = playerTransform.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
    }

    private void GameOver(string message = "GAME OVER")
    {
        Debug.Log("GAME OVER: " + message);

        // Stop timer if running
        StopTimer();

        if (playerControl != null)
            playerControl.canControl = false;

        if (playerTransform != null)
        {
            var rb = playerTransform.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
        // Show Game Over overlay (TextMeshPro) in the current scene
        if (gameOverText != null)
        {
            gameOverText.text = message;
            gameOverText.gameObject.SetActive(true);
        }
    }
}
