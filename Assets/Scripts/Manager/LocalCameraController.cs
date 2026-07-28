using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class LocalCameraController : MonoBehaviourPunCallbacks
{
    public float zoomSpeed = 100f;
    public float minZoom = 50f;
    public float maxZoom =80f;
    public float smoothTime = 0.25f;

    public float edgeScrollSpeed = 15f;         // How fast the camera moves
    public int edgeBoundary = 20;                 // Pixel range to trigger edge scrolling

    //Default position and rotation
    public Vector3 defaultPosition = new Vector3(-32f, 38.2f, 6f);
    public Vector3 defaultRotation = new Vector3(75f, 0f, 0f);

    private Camera cam;
    private float targetZoom;
    private float zoomVelocity = 0f;

    public Vector2 xBounds = new Vector2(0f, 50f);
    public Vector2 zBounds = new Vector2(0f, 50f);
    private bool isEdgeScrolling = false;

    // Only enable camera control for the local player
    void Start()
    {

        if (!PhotonNetwork.IsConnected || !PhotonNetwork.IsConnectedAndReady || !PhotonNetwork.LocalPlayer.IsLocal)
        {
            enabled = false;
            return;
        }


        cam = GetComponent<Camera>();
        targetZoom = cam.fieldOfView;

        ResetCamera();
    }

    void Update()
    {
        HandleZoom();
        HandleEdgeScrolling();
        HandleReset();

        if (Input.GetMouseButtonDown(1))
            isEdgeScrolling = false;
        else if (Input.GetMouseButton(1))
            isEdgeScrolling = true;
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        // Update target zoom value
        if (Mathf.Abs(scroll) > 0.01f)
        {
            targetZoom -= scroll * zoomSpeed;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }

        // Smooth zoom transition
        cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, targetZoom, ref zoomVelocity, smoothTime);
        //Debug.Log("Scroll: " + scroll + " | Camera: " + cam.name);
    }

    void HandleEdgeScrolling()
    {
        if (!isEdgeScrolling) return;
        if (!Input.GetMouseButton(1)) return;

        Vector3 move = Vector3.zero;
        Vector3 right = transform.right;
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

        Vector3 mousePos = Input.mousePosition;

        // Horizontal movement
        if (mousePos.x >= Screen.width - edgeBoundary)
            move += right;
        else if (mousePos.x <= edgeBoundary)
            move -= right;

        // Vertical movement
        if (mousePos.y >= Screen.height - edgeBoundary)
            move += forward;
        else if (mousePos.y <= edgeBoundary)
            move -= forward;

        transform.position += move * edgeScrollSpeed * Time.deltaTime;

        // Limit position to bounds
        Vector3 clampedPos = transform.position;
        clampedPos.x = Mathf.Clamp(clampedPos.x, xBounds.x, xBounds.y);
        clampedPos.z = Mathf.Clamp(clampedPos.z, zBounds.x, zBounds.y);
        transform.position = clampedPos;
    }


    void HandleReset()
    {
        // Middle mouse button resets camera
        if (Input.GetMouseButtonDown(2))
        {
            ResetCamera();
        }
    }

    void ResetCamera()
    {
        transform.position = defaultPosition;
        transform.eulerAngles = defaultRotation;
        targetZoom = 60f; 
        cam.fieldOfView = targetZoom;
    }
}
