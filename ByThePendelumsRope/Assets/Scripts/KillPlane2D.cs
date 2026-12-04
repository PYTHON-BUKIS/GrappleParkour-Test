using UnityEngine;

public class KillPlane2D : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private float spawnOffsetY = 3f;
    [SerializeField] private float resetCooldown = 0.1f;

    private bool isResetting = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isResetting) return;

        if (collision.CompareTag("Player"))
        {
            isResetting = true;

            Vector3 targetPos = respawnPoint != null
                ? respawnPoint.position
                : new Vector3(transform.position.x, transform.position.y + spawnOffsetY, 0f);

            ResetPlayer(collision.gameObject, targetPos);

            Invoke(nameof(ResetCooldown), resetCooldown);
        }
    }

    private void ResetPlayer(GameObject playerObj, Vector3 targetPos)
    {
        if (playerObj == null) return;

        Rigidbody2D rb = playerObj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.position = targetPos;
        }
        else
        {
            playerObj.transform.position = targetPos;
        }
    }

    private void ResetCooldown()
    {
        isResetting = false;
    }
}