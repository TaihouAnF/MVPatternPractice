using UnityEngine;
using UnityEngine.UI;
using System;
using MVPInterfaces;

public class SpendView : MonoBehaviour, IShopView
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
