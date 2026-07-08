using UnityEngine;
using UnityEngine.UI;
using System;
using MVPInterfaces;

public class CoinView : MonoBehaviour, ICoinView {
    
    public Text CoinText;
    public Button MineButton;   // Use to mine and add coins

    public event Action OnMineButtonClicked;

    private void Awake() { 
        MineButton?.onClick.AddListener(HandleMineButtonClicked);
    }
    
    private void OnDestroy() {
        MineButton?.onClick.RemoveListener(HandleMineButtonClicked);
    }

    public void SetGoldText(string text) => CoinText.text = text;

    private void HandleMineButtonClicked() => OnMineButtonClicked?.Invoke();
}
