using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    public event EventHandler OnDashPerformed;
    public event EventHandler OnPausePerformed;

    private PlayerInputActions playerInputActions;

    
    private void Awake()
    {
        Instance = this;

        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();

        // Subscribe to events
        playerInputActions.Player.Dash.performed += Dash_performed;
        playerInputActions.Player.Pause.performed += Pause_performed;
    }


    private void OnDestroy()
    {
        // Unsubscribe from events
        playerInputActions.Player.Dash.performed -= Dash_performed;
        playerInputActions.Player.Pause.performed -= Pause_performed;

        playerInputActions.Dispose();
    }

    private void Dash_performed(InputAction.CallbackContext obj)
    {
        OnDashPerformed?.Invoke(this, EventArgs.Empty);
    }
    private void Pause_performed(InputAction.CallbackContext obj)
    {
        OnPausePerformed?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>().normalized;
        return inputVector;
    }

    public bool GetFirePressed() 
    {
        return playerInputActions.Player.Fire.IsPressed();
    }
}
