using UnityEngine;
using UnityEngine.UI;
using System;

public class SpendView : MonoBehaviour
{
    public Button SpendButton;
    public event Action OnSpendButtonClicked;

    private void Awake()
    {
        SpendButton?.onClick.AddListener(HandleSpendButtonClick);
    }

    private void OnDestroy()
    {
        SpendButton?.onClick.RemoveListener(HandleSpendButtonClick);
    }

    private void HandleSpendButtonClick() => OnSpendButtonClicked?.Invoke();

}
