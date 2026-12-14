using UnityEngine;

// Handles the player's collision with reusable obstacle prefabs.
public class RunnerPlayerEvents : MonoBehaviour
{
    [SerializeField] EndlessRunnerGame game;

    public void SetGame(EndlessRunnerGame owner) { game = owner; }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (game && other.gameObject.name.StartsWith("Runner Obstacle"))
            game.EndGame();
    }
}
