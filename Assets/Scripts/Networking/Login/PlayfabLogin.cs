using UnityEngine;
using TMPro;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class PlayfabLogin : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private GameObject messageMenu;

    [Header("Login")]
    [SerializeField] private TMP_InputField emailLoginInput;
    [SerializeField] private TMP_InputField passwordLoginInput;
    [SerializeField] private GameObject loginMenu;

    [Header("Register")]
    [SerializeField] private TMP_InputField usernameRegisterInput;
    [SerializeField] private TMP_InputField emailRegisterInput;
    [SerializeField] private TMP_InputField passwordRegisterInput;
    [SerializeField] private GameObject registerMenu;

    [Header("Reset Password")]
    [SerializeField] private TMP_InputField emailResetInput;
    [SerializeField] private GameObject resetPasswordMenu;

    [Header("Welcome User")]
    [SerializeField] private GameObject welcomeUserMenu;
    [SerializeField] private TextMeshProUGUI welcomeUserText;

    private void Start()
    {
        if (string.IsNullOrEmpty(PlayFabSettings.TitleId))
        {
            PlayFabSettings.TitleId = "67348";
        }
    }

    #region Register User

    public void RegisterUser()
    {
        if (string.IsNullOrEmpty(usernameRegisterInput.text))
        {
            SendMessageText("Please enter a username.");
            return;
        }

        if(string.IsNullOrEmpty(emailRegisterInput.text))
        {
            SendMessageText("Please enter a valid email.");
            return;
        }

        if(passwordRegisterInput.text.Length < 4)
        {
            SendMessageText("Password must be at least 4 characters long.");
            return;
        }

        var request = new RegisterPlayFabUserRequest
        {
            DisplayName = usernameRegisterInput.text,
            Email = emailRegisterInput.text,
            Password = passwordRegisterInput.text,

            RequireBothUsernameAndEmail = false
        };

        PlayFabClientAPI.RegisterPlayFabUser(request, OnRegisterSuccess, OnError);
    }

    private void OnRegisterSuccess(RegisterPlayFabUserResult result)
    {
        SendMessageText("New account is created");
        OpenLoginMenu();
    }
    #endregion

    #region Login

    public void Login()
    {
        var request = new LoginWithEmailAddressRequest
        {
            Email = emailLoginInput.text,
            Password = passwordLoginInput.text,

            InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
            {
                GetPlayerProfile = true
            }
        };

        PlayFabClientAPI.LoginWithEmailAddress(request, OnLoginSuccess, OnError);
    }

    private void OnLoginSuccess(LoginResult result)
    {
        string name = null;
        if(result.InfoResultPayload != null)
        {
            name = result.InfoResultPayload.PlayerProfile.DisplayName;
        }

        welcomeUserMenu.SetActive(true);
        welcomeUserText.text = "Welcome " + name;

        if(GameManager.Instance != null)
        {
            // Assigns playfab display name and id
            GameManager.Instance.AssignPlayerData(name, result.PlayFabId);
        }

        StartCoroutine(LoadNextScene());
    }
    #endregion

    #region Play as Guest

    public void PlayAsGuest()
    {
        string guestID = System.Guid.NewGuid().ToString(); // generate unique custom id for guest
        string customDisplayName = "Guest_" + guestID.Substring(0, 6);

        var request = new LoginWithCustomIDRequest
        {
            CustomId = guestID,
            CreateAccount = true
        };

        // Login as a guest with Playfab
        PlayFabClientAPI.LoginWithCustomID(request, (result) => OnGuestLoginSuccess(result, customDisplayName), OnError);
    }

    private void OnGuestLoginSuccess(LoginResult result, string customDisplayName)
    {
        var updateRequest = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = customDisplayName
        };

        PlayFabClientAPI.UpdateUserTitleDisplayName(updateRequest, (updateResult) =>
        {
            Debug.Log("Guest display name: " + customDisplayName);

            welcomeUserMenu.SetActive(true);
            welcomeUserText.text = "Welcome " + customDisplayName;

            if(GameManager.Instance != null)
            {
                // Assigns playfab display name and id
                GameManager.Instance.AssignPlayerData(customDisplayName, result.PlayFabId);
            }

            StartCoroutine(LoadNextScene());
        }, OnError);
    }

    #endregion

    #region Reset Password

    public void ResetPassword()
    {
        var request = new SendAccountRecoveryEmailRequest
        {
            Email = emailResetInput.text,
            TitleId = "67348"
        };

        PlayFabClientAPI.SendAccountRecoveryEmail(request, OnResetSuccess, OnErrorRecovery);
    }


    private void OnResetSuccess(SendAccountRecoveryEmailResult result)
    {
        SendMessageText("Reset Email Sent");
        OpenLoginMenu();
    }
    private void OnErrorRecovery(PlayFabError error)
    {
        SendMessageText("Password Reset has been sent to the provided email address");
    }

    #endregion

    private void OnError(PlayFabError error)
    {
        string customErrorMessage = CustomErrorMessage(error);
        SendMessageText(customErrorMessage);
        Debug.Log(error.GenerateErrorReport());
    }

    #region Menus
    public void OpenLoginMenu()
    {
        loginMenu.SetActive(true);
        registerMenu.SetActive(false);
        resetPasswordMenu.SetActive(false);

        titleText.text = "Login";
    }

    public void OpenRegisterPage()
    {
        loginMenu.SetActive(false);
        registerMenu.SetActive(true);
        resetPasswordMenu.SetActive(false);

        titleText.text = "Register";
    }

    public void OpenResetPasswordMenu()
    {
        loginMenu.SetActive(false);
        registerMenu.SetActive(false);
        resetPasswordMenu.SetActive(true);

        titleText.text = "Reset Password";
    }
    #endregion

    private IEnumerator LoadNextScene()
    {
        SendMessageText("Logging in...");
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("ConnectToServer");
    }

    private void SendMessageText(string message)
    {
        messageMenu.SetActive(true);
        messageText.text = message;
    }

    private string CustomErrorMessage(PlayFabError error)
    {
        switch (error.Error)
        {
            case PlayFabErrorCode.InvalidEmailAddress:
                return "Please enter a valid email address.";

            case PlayFabErrorCode.InvalidPassword:
                return "Your password is incorrect.";

            case PlayFabErrorCode.EmailAddressNotAvailable:
                return "This email is already in use. Please try another.";

            case PlayFabErrorCode.UsernameNotAvailable:
                return "This username is already taken.";

            case PlayFabErrorCode.NameNotAvailable:
                return "This username is already taken. Please choose a different one.";

            case PlayFabErrorCode.AccountNotFound:
                return "No account found with the given credentials.";

            case PlayFabErrorCode.InvalidParams:
                return "Please double check your email, password and username.";

            case PlayFabErrorCode.UnknownError:
                return "An unknown error occurred. Please try again.";

            default:
                return "Something went wrong. Please try again later.";

        }
    }
}
