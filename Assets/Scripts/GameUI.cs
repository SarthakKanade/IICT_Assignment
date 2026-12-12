using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField] private GameManager game;
    [SerializeField] private Health playerHealth;
    [SerializeField] private WaveManager waveManager;

    [Header("Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject endPanel;

    [Header("HUD")]
    [SerializeField] private Text timerText;
    [SerializeField] private Text waveInfoText;
    [SerializeField] private Text lifeText;
    [SerializeField] private Text bannerText;
    [SerializeField] private Image hurtOverlay;

    [Header("End Screen")]
    [SerializeField] private Text endTitleText;
    [SerializeField] private Text endTimeText;

    private int lastHealth;
    private float hurtAlpha;

    private void OnEnable()
    {
        game.OnStateChanged += HandleStateChanged;
        game.OnCountdownStep += ShowBanner;
        playerHealth.OnHealthChanged += HandleHealthChanged;
        waveManager.OnWaveStarting += HandleWaveStarting;
        waveManager.OnWaveUpdated += HandleWaveUpdated;
    }

    private void OnDisable()
    {
        game.OnStateChanged -= HandleStateChanged;
        game.OnCountdownStep -= ShowBanner;
        playerHealth.OnHealthChanged -= HandleHealthChanged;
        waveManager.OnWaveStarting -= HandleWaveStarting;
        waveManager.OnWaveUpdated -= HandleWaveUpdated;
    }

    private void Start()
    {
        lastHealth = playerHealth.CurrentHealth;
        HandleHealthChanged(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        HandleWaveUpdated(1, waveManager.TotalWaves, 0);
        timerText.text = "Time: 00:00";
        SetHurtAlpha(0f);
    }

    private void Update()
    {
        if (game.State == GameState.Playing)
            timerText.text = $"Time: {FormatTime(game.ElapsedTime)}";

        if (hurtAlpha > 0f)
        {
            hurtAlpha = Mathf.MoveTowards(hurtAlpha, 0f, 1.5f * Time.deltaTime);
            SetHurtAlpha(hurtAlpha);
        }
    }

    private void HandleStateChanged(GameState state)
    {
        bool ended = state == GameState.Won || state == GameState.Lost;

        startPanel.SetActive(state == GameState.Menu);
        hudPanel.SetActive(state == GameState.Countdown || state == GameState.Playing);
        endPanel.SetActive(ended);

        if (state == GameState.Playing || ended)
        {
            StopAllCoroutines();
            bannerText.gameObject.SetActive(false);
        }

        if (ended)
        {
            endTitleText.text = state == GameState.Won ? "YOU WIN!" : "YOU LOSE";
            endTimeText.text = $"Time: {FormatTime(game.ElapsedTime)}";
        }
    }

    private void HandleHealthChanged(int current, int max)
    {
        lifeText.text = $"Life: {current}/{max}";

        if (current < lastHealth)
        {
            hurtAlpha = 0.35f;
            SetHurtAlpha(hurtAlpha);
        }
        lastHealth = current;
    }

    private void HandleWaveUpdated(int wave, int totalWaves, int enemies)
    {
        waveInfoText.text = $"Wave {wave} / {totalWaves}  |  Enemies: {enemies}";
    }

    private void HandleWaveStarting(int wave)
    {
        if (game.State == GameState.Playing)
            StartCoroutine(FlashBanner($"WAVE {wave}", 1.5f));
    }

    private IEnumerator FlashBanner(string message, float seconds)
    {
        ShowBanner(message);
        yield return new WaitForSeconds(seconds);
        bannerText.gameObject.SetActive(false);
    }

    private void ShowBanner(string message)
    {
        bannerText.text = message;
        bannerText.gameObject.SetActive(true);
    }

    private void SetHurtAlpha(float alpha)
    {
        if (hurtOverlay == null) return;
        Color overlayColor = hurtOverlay.color;
        overlayColor.a = alpha;
        hurtOverlay.color = overlayColor;
    }

    private static string FormatTime(float time)
    {
        return $"{Mathf.FloorToInt(time / 60f):00}:{Mathf.FloorToInt(time % 60f):00}";
    }
}
