using System;
using UnityEngine;

public class CoinModel {
    public int CurrentGold { get; private set; } = 0;

    public event Action<int> OnGoldChanged;
    
    // Adds gold to the current amount and triggers the OnGoldChanged event.   
    public void AddGold(int amount) 
    {
        CurrentGold += amount;
        OnGoldChanged?.Invoke(CurrentGold);
    }

    public bool SpendGold(int amount) 
    {
        if (CurrentGold >= amount) 
        {
            CurrentGold -= amount;
            OnGoldChanged?.Invoke(CurrentGold);
            Debug.Log($"Spent {amount} gold. CurrentGold: {CurrentGold}");
            return true;
        }
        Debug.LogWarning($"Not enough gold to spend. CurrentGold: {CurrentGold}, Attempted to spend: {amount}");
        return false;
    }
}
