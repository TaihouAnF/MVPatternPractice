using System;
using UnityEngine;

namespace MVPInterfaces
{
    public interface ICoinView
    {
        event Action OnMineButtonClicked;
        void SetGoldText(string text);
    }

    public interface IShopView
    {
        event Action OnSpendButtonClicked;
    }
}
