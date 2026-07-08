using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public CoinView minerView;
    public SpendView shopView;
    private CoinPresenter presenter;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CoinModel model = new CoinModel();
        presenter = new CoinPresenter(model, minerView, shopView);
    }

    private void OnDestroy()
    {
        presenter?.OnDestroy();
    }
}
