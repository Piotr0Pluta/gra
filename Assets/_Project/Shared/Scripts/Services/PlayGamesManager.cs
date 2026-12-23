using UnityEngine;
using GooglePlayGames;
using GooglePlayGames.BasicApi;

public class PlayGamesManager : MonoBehaviour
{
    private static PlayGamesManager _instance;
    private static bool _activated;

    public static PlayGamesManager Instance => _instance;

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (_instance != this || _activated)
            return;
        PlayGamesPlatform.Activate();
        _activated = true;
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
    }

    internal void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            Debug.Log("Google Play Games: Zalogowano pomyślnie!");
        }
        else
        {
            Debug.Log("Google Play Games: Błąd logowania -> " + status);
        }
    }

    public bool IsAuthenticated
    {
        get
        {
            if (_instance == null)
                return false;
            return PlayGamesPlatform.Instance.IsAuthenticated();
        }
    }

    public void SignIn()
    {
        if (_instance == null)
            return;

        if (!_activated)
        {
            PlayGamesPlatform.Activate();
            _activated = true;
        }

        PlayGamesPlatform.Instance.ManuallyAuthenticate(ProcessAuthentication);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic()
    {
        _instance = null;
        _activated = false;
    }
}
