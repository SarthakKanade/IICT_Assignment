using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Countdown, Playing, Won, Lost }

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private CameraOrbit cameraOrbit;
    [SerializeField] private Health playerHealth;
    [SerializeField] private WaveManager waveManager;

    public event Action<GameState> OnStateChanged;
    public event Action<string> OnCountdownStep;

    public GameState State { get; private set; }
    public float ElapsedTime { get; private set; }

    // Static so it survives the scene reload and lets Restart skip the menu
    private static bool autoStartOnLoad;

    private void OnEnable()
    {
        playerHealth.OnDied += HandlePlayerDied;
        waveManager.OnAllWavesCleared += HandleVictory;
    }

    private void OnDisable()
    {
        playerHealth.OnDied -= HandlePlayerDied;
        waveManager.OnAllWavesCleared -= HandleVictory;
    }

    private void Start()
    {
        SetState(GameState.Menu);

        if (autoStartOnLoad)
        {
            autoStartOnLoad = false;
            StartGame();
        }
    }

    private void Update()
    {
        if (State == GameState.Playing) ElapsedTime += Time.deltaTime;
    }

    public void StartGame()
    {
        if (State != GameState.Menu) return;
        StartCoroutine(CountdownRoutine());
    }

    public void RestartGame()
    {
        autoStartOnLoad = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        autoStartOnLoad = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private IEnumerator CountdownRoutine()
    {
        SetState(GameState.Countdown);

        foreach (string step in new[] { "3", "2", "1", "START!" })
        {
            OnCountdownStep?.Invoke(step);
            yield return new WaitForSeconds(0.8f);
        }

        SetState(GameState.Playing);
        waveManager.BeginWaves();
    }

    private void HandlePlayerDied() => End(GameState.Lost);
    private void HandleVictory() => End(GameState.Won);

    private void End(GameState result)
    {
        // If death and victory land in the same frame, the first one wins
        if (State != GameState.Playing) return;
        SetState(result);
    }

    private void SetState(GameState next)
    {
        State = next;

        bool playing = next == GameState.Playing;
        player.enabled = playing;
        cameraOrbit.enabled = playing;

        bool lockCursor = playing || next == GameState.Countdown;
        Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockCursor;

        OnStateChanged?.Invoke(next);
    }
}
