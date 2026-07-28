using UnityEngine;

public class ArenaPlayerCursor : MonoBehaviour
{
    private void OnEnable()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        PauseMenu.OnPauseOpened += PauseMenu_OnPauseOpened;
        PauseMenu.OnPauseClosed += PauseMenu_OnPauseClosed;
    }

    private void OnDisable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        PauseMenu.OnPauseOpened -= PauseMenu_OnPauseOpened;
        PauseMenu.OnPauseClosed -= PauseMenu_OnPauseClosed;
    }

    private void PauseMenu_OnPauseOpened(object sender, System.EventArgs e)
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    private void PauseMenu_OnPauseClosed(object sender, System.EventArgs e)
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

}
