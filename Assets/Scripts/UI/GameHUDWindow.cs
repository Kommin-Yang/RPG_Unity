using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameHUDWindow : UIWindow
{
    [Header("Player Stats UI")]
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private Slider _manaSlider;
    [SerializeField] private TextMeshProUGUI _playerNameText;
    [SerializeField] private TextMeshProUGUI _levelText;

    public void UpdateHealth(int current, int max)
    {
        _healthSlider.maxValue = max;
        _healthSlider.value = current;
    }

    public void InitializeProfile(string name, int level)
    {
        _playerNameText.text = name;
        _levelText.text = $"{level}";
    }
}