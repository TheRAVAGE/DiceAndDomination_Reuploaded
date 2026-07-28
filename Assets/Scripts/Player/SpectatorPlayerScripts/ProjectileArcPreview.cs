using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ProjectileArcPreview : MonoBehaviour {
    public Transform firePoint;
    public Transform aimTarget;
    public float arcHeight = 5f;
    public int resolution = 30;
    public float minDistance = 0.5f; // Minimum distance to render arc

    private LineRenderer lr;
    private Vector3 lastFirePointPos;
    private Vector3 lastAimTargetPos;

    private PhotonView PV;

    private void Awake()
    {
        PV = GetComponentInParent<PhotonView>();
    }

    void Start() {

        if (!PV.IsMine)
        {
            Destroy(gameObject);
        }

        lr = GetComponent<LineRenderer>();
        lr.enabled = true; // Start disabled
    }

    void Update() {

        Vector3 start = firePoint.position;
        Vector3 end = aimTarget.position;

        // Check if positions have changed significantly
        if (Vector3.Distance(start, lastFirePointPos) < 0.1f &&
            Vector3.Distance(end, lastAimTargetPos) < 0.1f) {
            return; // Skip recalculation if no movement
        }

        lastFirePointPos = start;
        lastAimTargetPos = end;

        Vector3[] points = new Vector3[resolution];

        // Clamp target Y to prevent extreme downward aim
        if (end.y < start.y - 1f) {
            end.y = start.y - 1f;
        }

        float gravity = Mathf.Abs(Physics.gravity.y);

        // Calculate direction and vertical distance
        Vector3 direction = new Vector3(end.x - start.x, 0f, end.z - start.z);
        float horizontalDistance = direction.magnitude;
        float verticalDistance = end.y - start.y;

        // Calculate time to apex and descent
        float timeToApex = Mathf.Sqrt(2 * arcHeight / gravity);
        float descendHeight = Mathf.Max(arcHeight - verticalDistance, 0.1f);
        float timeFromApex = Mathf.Sqrt(2 * descendHeight / gravity);
        float totalTime = Mathf.Clamp(timeToApex + timeFromApex, 0.1f, 5f);

        // Calculate velocities
        Vector3 horizontalVelocity = direction.normalized * (horizontalDistance / totalTime);
        float verticalVelocity = Mathf.Sqrt(2 * gravity * arcHeight);
        Vector3 initialVelocity = horizontalVelocity + Vector3.up * verticalVelocity;

        // Generate arc points
        for (int i = 0; i < resolution; i++) {
            float t = (i / (float)(resolution - 1)) * totalTime;
            Vector3 point = start + initialVelocity * t + 0.5f * Physics.gravity * t * t;
            points[i] = point;
        }

        lr.positionCount = resolution;
        lr.SetPositions(points);
    }
}