using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameHudController : MonoBehaviour
{
    #region Serialized Fields

    [Header("TextMeshPro HUD Elements")]
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text fireballText;
    [SerializeField] private TMP_Text statusText;

    [Header("End State Overlay")]
    [SerializeField] private GameObject endStatePanel;
    [SerializeField] private TMP_Text endStateTitleText;

    #endregion

    #region Public Methods

    public void InitializeHud()
    {
        if (endStatePanel != null)
        {
            endStatePanel.SetActive(false);
        }
    }

    public void RefreshHud(PlayerMotor player, float remainingTimeSeconds)
    {
        UpdateHpLabel(player);
        UpdateTimerLabel(remainingTimeSeconds);
        UpdateFireballLabel(player);
        UpdateStatusLabel(player);
    }

    public void ShowEndState(bool didWin)
    {
        if (endStatePanel != null)
        {
            endStatePanel.SetActive(true);
        }

        if (endStateTitleText != null)
        {
            endStateTitleText.text = didWin ? "STAGE CLEAR!" : "GAME OVER";
        }
    }

    public void RestartCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    #endregion

    #region Private Helpers

    private void UpdateHpLabel(PlayerMotor player)
    {
        if (hpText == null || player == null)
        {
            return;
        }

        hpText.text = $"HP: {player.currentHp}";
    }

    private void UpdateTimerLabel(float remainingTimeSeconds)
    {
        if (timerText == null)
        {
            return;
        }

        float clampedTime = Mathf.Max(0f, remainingTimeSeconds);
        int minutes = Mathf.FloorToInt(clampedTime / 60f);
        float seconds = clampedTime % 60f;
        timerText.text = $"TIME: {minutes:00}:{seconds:00.0}";
    }

    private void UpdateFireballLabel(PlayerMotor player)
    {
        if (fireballText == null || player == null)
        {
            return;
        }

        fireballText.text = player.fireballCharges > 0
            ? $"FIREBALLS: {player.fireballCharges} [F / Click]"
            : "FIREBALLS: 0";
    }

    private void UpdateStatusLabel(PlayerMotor player)
    {
        if (statusText == null || player == null)
        {
            return;
        }

        if (player.isInvincible)
        {
            statusText.text = $"INVINCIBLE: {player.remainingInvincibilitySeconds:0.0}s";
            return;
        }

        statusText.text = "Reach the Goal!";
    }

    #endregion
}