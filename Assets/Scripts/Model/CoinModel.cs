using System;

public class CoinModel{
    public int CurrentGold {get; private set; } = 0;

    public event Action<int> OnGoldChanged;
    
    // Adds gold to the current amount and triggers the OnGoldChanged event.   
    public void AddGold(int amount) {
        CurrentGold += amount;
        OnGoldChanged?.Invoke(CurrentGold);
    }
}
