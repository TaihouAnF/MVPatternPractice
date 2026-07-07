using UnityEngine;
using UnityEngine.UI;
using System;

public class CoinView : MonoBehaviour {

    public Text CoinText;
    public Button MineButton;   // Use to mine and add coins

    public event Action OnMineButtonClicked;

    private void Awake() { 
        MineButton?.onClick.AddListener(HandleMineButtonClicked);
    }
    
    private void OnDestroy() {
        MineButton?.onClick.RemoveListener(HandleMineButtonClicked);
    }

    public void UpdateCoinText(int currentGold) {
        CoinText.text = "金币: " + currentGold.ToString();
    }

    private void HandleMineButtonClicked() => OnMineButtonClicked?.Invoke();
}
