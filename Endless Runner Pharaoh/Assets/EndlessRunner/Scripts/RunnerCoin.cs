using UnityEngine;

// Collects a coin when the player's collider enters its trigger.
public class RunnerCoin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        EndlessRunnerGame game = FindAnyObjectByType<EndlessRunnerGame>();
        if (game && other.GetComponent<RunnerPlayerEvents>())
            game.CollectCoin(gameObject);
    }
}
