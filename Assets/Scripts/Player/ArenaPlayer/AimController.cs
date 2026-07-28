using Photon.Pun;
using UnityEngine;
using UnityEngine.InputSystem;

public class AimController : MonoBehaviour
{
    [SerializeField] private float gamepadSens = 10f;
    [SerializeField] private float mouseSens = 50f;

    private float gamepadMultiplier = 1000f;
    private float mouseMultiplier = 1000f;
    private Vector2 clampPadding = new Vector2(50f, 50f);

    private Camera cameraAim;
    private Vector2 virtualCursorPos;

    private PhotonView PV;

    private RectTransform crosshairUI => Aim.Instance.CrosshairUI;
    private Transform weaponPosition => Aim.Instance.WeaponPosition;

    private void Awake()
    {
        PV = GetComponent<PhotonView>();
    }

    // Start is called before the first frame update
    void Start()
    {
        mouseMultiplier *= (mouseSens / 100);
        gamepadMultiplier *= (gamepadSens / 100);

        cameraAim = Camera.main;

        virtualCursorPos = new Vector2(Screen.width / 2, Screen.height / 2);
    }

    // Update is called once per frame
    void Update()
    {
        if (!PV.IsMine) return;

        Vector2 rightStick = Gamepad.current?.rightStick.ReadValue() ?? Vector2.zero;
        Vector2 mouseDelta = Mouse.current?.delta.ReadValue() ?? Vector2.zero;

        // Apply inputs
        if (rightStick.sqrMagnitude > 0.01f)
        {
            virtualCursorPos += rightStick * gamepadMultiplier * Time.deltaTime;
        }

        if (mouseDelta.sqrMagnitude > 0.01f)
        {
           virtualCursorPos += mouseDelta * mouseMultiplier * Time.deltaTime;
        }


        // Clamp to screen
        virtualCursorPos.x = Mathf.Clamp(virtualCursorPos.x, clampPadding.x, Screen.width - clampPadding.x);
        virtualCursorPos.y = Mathf.Clamp(virtualCursorPos.y, clampPadding.y, Screen.height - clampPadding.y);

        crosshairUI.position = virtualCursorPos;

        LookAtMouse();
    }
    private void LookAtMouse() {
        Ray ray = Camera.main.ScreenPointToRay(virtualCursorPos);
        Vector3 targetPoint;
        Transform playerTransform = Aim.Instance.ArenaPlayerTransform;

        if (Physics.Raycast(ray, out RaycastHit hit)) {
            targetPoint = hit.point;
        } else {
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
            if (!groundPlane.Raycast(ray, out float distance)) return;
            targetPoint = ray.GetPoint(distance);
        }

        // Clamp weapon look direction
        Vector3 weaponToTarget = (targetPoint - weaponPosition.position).normalized;
        Vector3 forward = playerTransform.forward;
        float maxAngle = 60f;

        float angleToTarget = Vector3.Angle(forward, weaponToTarget);
        if (angleToTarget > maxAngle) {
            weaponToTarget = Vector3.Slerp(forward, weaponToTarget, maxAngle / angleToTarget);
        }

        // Aim gun at clamped target
        weaponPosition.rotation = Quaternion.LookRotation(weaponToTarget);

        // Rotate body only on horizontal plane
        Vector3 lookAt = new Vector3(targetPoint.x, playerTransform.position.y, targetPoint.z);
        playerTransform.LookAt(lookAt);
    }

}
