using UnityEngine;

public class CoinController : MonoBehaviour {

    public CoinView view;
    private CoinModel model;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        model = new CoinModel();
        model.OnGoldChanged += view.UpdateCoinText; // might be better to let view to register itself since it might be destroyed before the model.
                                                    // However this is MVC and view should not know model. 
                                                    // In this case, the controller has the same lifecycle as the view, 
                                                    // so it is safe to let the controller register the view to the model.
        view.OnMineButtonClicked += HandleMineButtonClicked;
        view.UpdateCoinText(model.CurrentGold);
    }

    private void OnDestroy() {
        if (model != null) model.OnGoldChanged -= view.UpdateCoinText;
        if (view != null) view.OnMineButtonClicked -= HandleMineButtonClicked;
    }

    private void HandleMineButtonClicked() => model.AddGold(10);
}
