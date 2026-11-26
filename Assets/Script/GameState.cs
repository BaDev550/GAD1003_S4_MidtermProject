using System;
using UnityEngine;
using UnityEngine.SceneManagement;

enum CurrGameState : UInt16
{
    Active = 0,
    Won,
    Loss // mybe baby
}

public class GameState : MonoBehaviour
{
    [SerializeField] private Canvas _gameplayUI;
    [SerializeField] private Canvas _winUI;
    private CurrGameState _state = CurrGameState.Active;

    public void Win() {
        _state = CurrGameState.Won;
        ToggleWinUI(true);
    }

    public void Loss() {
        _state = CurrGameState.Loss;
        ToggleWinUI(false);
        RestartLevel();
    }

    void ToggleWinUI(bool enabled)
    {
        _gameplayUI.gameObject.SetActive(!enabled);
        _winUI.gameObject.SetActive(enabled);
    }

    void RestartLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
