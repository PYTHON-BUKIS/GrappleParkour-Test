using UnityEngine;

public class Grapple : MonoBehaviour
{
    [SerializeField] private float maxGrappleDistance = 12f;
    [SerializeField] private LayerMask grappleLayer;

    private Rigidbody2D rb;
    private LineRenderer lr;
    private DistanceJoint2D dj;
    private bool isGrapple;
    private Vector3 point;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lr = GetComponent<LineRenderer>();
        dj = GetComponent<DistanceJoint2D>();
        lr.enabled = false;
        dj.enabled = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (Camera.main == null)
            {
                return;
            }

            Vector3 worldMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            worldMouse.z = 0f;

            Vector2 origin = transform.position;
            Vector2 toMouse = (Vector2)worldMouse - origin;
            float distance = toMouse.magnitude;

            if (distance > 0.001f)
            {
                float castDistance = Mathf.Min(distance, maxGrappleDistance);
                Vector2 direction = toMouse.normalized;

                RaycastHit2D hit = Physics2D.Raycast(origin, direction, castDistance, grappleLayer);
                if (hit.collider != null)
                {
                    point = hit.point;
                    isGrapple = true;

                    lr.enabled = true;
                    lr.SetPosition(0, transform.position);
                    lr.SetPosition(1, point);

                    dj.enabled = true;
                    dj.autoConfigureDistance = false;
                    dj.distance = Vector2.Distance(transform.position, point);
                    dj.connectedAnchor = point;
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isGrapple = false;
            lr.enabled = false;
            dj.enabled = false;
        }

        if (isGrapple)
        {
            lr.SetPosition(0, transform.position);
            lr.SetPosition(1, point);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, maxGrappleDistance);
    }
}
