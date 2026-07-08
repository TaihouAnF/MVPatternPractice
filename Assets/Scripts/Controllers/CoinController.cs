using UnityEngine;

public class CoinController : MonoBehaviour {

    public CoinView MinerView;
    public SpendView ShopView;
    private CoinModel model;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        model = new CoinModel();
        model.OnGoldChanged += MinerView.UpdateCoinText; // might be better to let view to register itself since it might be destroyed before the model.
                                                    // However this is MVC and view should not know model. 
                                                    // In this case, the controller has the same lifecycle as the view, 
                                                    // so it is safe to let the controller register the view to the model.
        MinerView.OnMineButtonClicked += HandleMineButtonClicked;
        ShopView.OnSpendButtonClicked += HandleSpendButtonClicked;
        MinerView.UpdateCoinText(model.CurrentGold);
    }

    private void OnDestroy() {
        if (model != null) model.OnGoldChanged -= MinerView.UpdateCoinText;
        if (MinerView != null) MinerView.OnMineButtonClicked -= HandleMineButtonClicked;
        if (ShopView != null) ShopView.OnSpendButtonClicked -= HandleSpendButtonClicked;
    }

    private void HandleMineButtonClicked() => model.AddGold(10);
    private void HandleSpendButtonClicked() => model.SpendGold(30);
}
