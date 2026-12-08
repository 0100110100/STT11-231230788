
using UnityEngine;

public static class CoinWallet
{
    private const string COIN_KEY = "TotalCoins";

    public static int TotalCoins
    {
        get
        {
            return PlayerPrefs.GetInt(COIN_KEY, 0);
        }
    }

    public static void AddCoins(int amount)
    {
        int coins = TotalCoins + amount;

        PlayerPrefs.SetInt(COIN_KEY, coins);
        PlayerPrefs.Save();

        Debug.Log("Da nhat Coin! Tong Coin: " + coins);
    }

    public static bool SpendCoins(int amount)
    {
        if (TotalCoins < amount)
            return false;

        PlayerPrefs.SetInt(COIN_KEY, TotalCoins - amount);
        PlayerPrefs.Save();

        return true;
    }
}
