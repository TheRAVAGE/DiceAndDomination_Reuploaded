using System.Collections;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Photon.Pun;

public class PauseMenu : MonoBehaviourPunCallbacks
{
    public static event EventHandler OnPauseOpened;
    public static event EventHandler OnPauseClosed;

    [SerializeField] private GameObject pauseMenuContainer;

    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    private bool isPaused;

    private void Start()
    {
        GameInput.Instance.OnPausePerformed += GameInput_OnPausePerformed;

        pauseMenuContainer.SetActive(false);

        resumeButton.onClick.AddListener(TogglePauseMenu);

        mainMenuButton.onClick.AddListener(() =>
        {
            StartCoroutine(LeaveRoomAndLoadScene("ConnectToServer"));
        });

        quitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }

    private void GameInput_OnPausePerformed(object sender, System.EventArgs e)
    {
        TogglePauseMenu();
    }

    private void TogglePauseMenu()
    {
        isPaused = !isPaused;
        if(isPaused)
        {
            pauseMenuContainer.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            OnPauseOpened?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            pauseMenuContainer.SetActive(false);

            OnPauseClosed?.Invoke(this, EventArgs.Empty);
        }
    }

    private IEnumerator LeaveRoomAndLoadScene(string sceneName)
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            while (PhotonNetwork.InRoom)
            {
                yield return null;
            }
        }

        PhotonNetwork.Disconnect();
        while (PhotonNetwork.IsConnected)
        {
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("ConnectToServer");
    }
}
