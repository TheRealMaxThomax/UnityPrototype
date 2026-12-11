using UnityEngine;

// Scene-local marker for "the player arrives here". Place one per entrance in each scene.
// If the scene was entered through a ScenePortal aiming at this Spawn Point Id, it moves the Player
// here and turns them to the fixed Facing (enter from the bottom -> face Up, from the left -> face Right, etc.).
// Pressing Play directly in a scene (no portal used) does nothing — the Player stays where it was placed.
public class SceneSpawnPoint : MonoBehaviour
{
    private enum SpawnFacing { Down, Up, Left, Right }

    [SerializeField] private string spawnPointId;
    [SerializeField] private SpawnFacing facing = SpawnFacing.Up;

    private Vector2 FacingVector
    {
        get
        {
            switch (facing)
            {
                case SpawnFacing.Up: return Vector2.up;
                case SpawnFacing.Left: return Vector2.left;
                case SpawnFacing.Right: return Vector2.right;
                default: return Vector2.down;
            }
        }
    }

    private void Start()
    {
        if (!SceneTransition.IsArrivingAt(spawnPointId))
        {
            return;
        }

        PlayerInputReader player = FindFirstObjectByType<PlayerInputReader>();
        if (player == null)
        {
            Debug.LogWarning($"SceneSpawnPoint '{name}' found no Player in the scene to move.", this);
            SceneTransition.ClearArrival();
            return;
        }

        Vector3 position = new Vector3(transform.position.x, transform.position.y, player.transform.position.z);
        player.transform.position = position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = position;
            rb.linearVelocity = Vector2.zero;
        }

        PlayerAnimator animator = player.GetComponent<PlayerAnimator>();
        if (animator != null)
        {
            animator.SetFacing(FacingVector);
        }

        SceneTransition.ClearArrival();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)(FacingVector * 0.8f));
    }
}
