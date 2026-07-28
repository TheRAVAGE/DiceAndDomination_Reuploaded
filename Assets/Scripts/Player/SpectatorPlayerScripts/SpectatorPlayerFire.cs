using Photon.Pun;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpectatorPlayerFire : MonoBehaviour {

    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float launchHeight = 5f;
    [SerializeField] private float distanceToTargetClamp = 5f;
    [SerializeField] private float fireRate = 1f;

    [SerializeField] private float gamepadSens = 10f;
    [SerializeField] private float mouseSens = 50f;

    public Transform aimTarget;
    private RectTransform crosshairUI => Aim.Instance.CrosshairUI;
    private float gamepadMultiplier = 1000f;
    private float mouseMultiplier = 1000f;
    private float nextFireTime;
    private Vector2 clampPadding = new Vector2(50f, 50f);
    private Vector2 aimPoint;

    private Camera cameraAim;
    private LineRenderer lineRenderer;
    private PhotonView PV;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
    }

    void Start() {

        mouseMultiplier *= (mouseSens / 100);
        gamepadMultiplier *= (gamepadSens / 100);

        nextFireTime = Time.time;

        cameraAim = Camera.main;

        aimPoint = new Vector2(Screen.width / 2, Screen.height / 2);
        
        lineRenderer = GetComponentInChildren<LineRenderer>();

    }


    void Update() {

        if (!PV.IsMine) return;

        Vector2 rightStick = Gamepad.current?.rightStick.ReadValue() ?? Vector2.zero;
        Vector2 mouseDelta = Mouse.current?.delta.ReadValue() ?? Vector2.zero;

        // Apply inputs
        if (rightStick.sqrMagnitude > 0.01f) {
            aimPoint += rightStick * gamepadMultiplier * Time.deltaTime;
        }

        if (mouseDelta.sqrMagnitude > 0.01f) {
            aimPoint += mouseDelta * mouseMultiplier * Time.deltaTime;
        }

        // Clamp to screen
        aimPoint.x = Mathf.Clamp(aimPoint.x, clampPadding.x, Screen.width - clampPadding.x);
        aimPoint.y = Mathf.Clamp(aimPoint.y, clampPadding.y, Screen.height - clampPadding.y);

        crosshairUI.position = aimPoint;

        Ray ray = Camera.main.ScreenPointToRay(aimPoint);
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit)) {
            targetPoint = hit.point;
        } else {
            Plane groundPlane = new Plane(Vector3.up, new Vector3(0, transform.position.y, 0));
            if (!groundPlane.Raycast(ray, out float distance)) return;
            targetPoint = ray.GetPoint(distance);
        }
        aimTarget.position = targetPoint;

        if (Vector3.Distance(firePoint.position, aimTarget.position) <= distanceToTargetClamp) {
            Vector3 direction = (aimTarget.position - firePoint.position).normalized;
            aimTarget.position = firePoint.position + direction * distanceToTargetClamp;
        }

        LookAt();

        if(Time.time >= nextFireTime && GameInput.Instance.GetFirePressed())
        {
            nextFireTime = Time.time + 1f / fireRate;
            FireProjectile();

            StartCoroutine(FadeLineRenderer(0.1f, 0f));
            StartCoroutine(FadeLineRendererAfterDelay(0.3f, 0.2f, 1f));
        }

    }

    private void LookAt()
    {
        Transform playerTransform = Aim.Instance.ArenaPlayerTransform;

        Vector3 flatTargetPos = new Vector3(aimTarget.position.x, playerTransform.position.y, aimTarget.position.z);
        playerTransform.LookAt(flatTargetPos);
    }

    void FireProjectile() {
        string path = Path.Combine("PhotonPrefabs", "MortarProjectile");
        GameObject proj = PhotonNetwork.Instantiate(path, firePoint.position, Quaternion.identity);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        Vector3 velocity = CalculateMortarVelocity(firePoint.position, aimTarget.position, launchHeight);
        proj.GetComponent<PhotonView>().RPC("RPC_Launch", RpcTarget.All, velocity);
    }

    Vector3 CalculateMortarVelocity(Vector3 start, Vector3 end, float arcHeight) {
        float gravity = Mathf.Abs(Physics.gravity.y);
        Vector3 direction = new Vector3(end.x - start.x, 0f, end.z - start.z);
        float horizontalDistance = direction.magnitude;
        float verticalDistance = end.y - start.y;

        float timeToApex = Mathf.Sqrt(2 * arcHeight / gravity);
        float totalTime = timeToApex + Mathf.Sqrt(2 * (arcHeight - verticalDistance) / gravity);

        Vector3 horizontalVelocity = direction / totalTime;
        float verticalVelocity = Mathf.Sqrt(2 * gravity * arcHeight);

        return horizontalVelocity + Vector3.up * verticalVelocity;
    }

    private IEnumerator FadeLineRendererAfterDelay(float delay, float duration, float targetAlpha)
    {
        yield return new WaitForSeconds(delay);
        yield return FadeLineRenderer(duration, targetAlpha);
    }

    private IEnumerator FadeLineRenderer(float duration, float targetAlpha)
    {
        float startAlpha = lineRenderer.startColor.a;
        float timeElapsed = 0f;

        Color startColour = lineRenderer.startColor;
        Color endColour = lineRenderer.endColor;

        while(timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, t);

            Color fadedStart = new Color(startColour.r, startColour.g, startColour.b, newAlpha);
            Color fadedEnd = new Color(endColour.r, endColour.g, endColour.b, newAlpha);

            lineRenderer.startColor = fadedStart;
            lineRenderer.endColor = fadedEnd;

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        Color finalStart = new Color(startColour.r, startColour.g, startColour.b, targetAlpha);
        Color finalEnd = new Color(endColour.r, endColour.g, endColour.b, targetAlpha);

        lineRenderer.startColor = finalStart;
        lineRenderer.endColor = finalEnd;
    }
}