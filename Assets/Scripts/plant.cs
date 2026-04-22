using System.Collections;
using UnityEngine;

public class plant : MonoBehaviour
{

    private bool yaGolpeo = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (yaGolpeo) return;

        if (collision.transform.root.CompareTag("Player"))
        {
            yaGolpeo = true;

            GameEngine.instance.RestarVidas();

            // Do not destroy the plant. Start a short cooldown before it can hit again.
            StartCoroutine(ResetHitCooldown());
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

    private IEnumerator ResetHitCooldown()
    {
        yield return new WaitForSeconds(1f);
        yaGolpeo = false;
    }
}
