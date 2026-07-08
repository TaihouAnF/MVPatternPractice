using System;
using MVPInterfaces;

public class CoinPresenter
{
    private CoinModel model;
    private ICoinView coinView;
    private IShopView shopView;

    public CoinPresenter(CoinModel coinModel, ICoinView coinView, IShopView shopView)
    {
        this.model = coinModel;
        this.coinView = coinView;
        this.shopView = shopView;

        this.coinView.OnMineButtonClicked += HandleMine;
        this.shopView.OnSpendButtonClicked += HandleBuy;

        // Presenter capture the data change and pass it to coinView
        this.model.OnGoldChanged += HandleGoldChanged;
        HandleGoldChanged(this.model.CurrentGold);
    }

    public void OnDestroy()
    {
        coinView.OnMineButtonClicked -= HandleMine;
        shopView.OnSpendButtonClicked -= HandleBuy;
        model.OnGoldChanged -= HandleGoldChanged;
    }

    private void HandleMine() => model.AddGold(10); 
    private void HandleBuy() => model.SpendGold(30);

    private void HandleGoldChanged(int newGold)
    {
        string formattedText = "金币: " + newGold.ToString();
        coinView.SetGoldText(formattedText);
    }
}
