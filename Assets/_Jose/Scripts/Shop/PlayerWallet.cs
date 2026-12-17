using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private int _coins = 100;

    public int Coins => _coins;

    public void AddCoins(int amount)
    {
        if (amount > 0)
        {
            _coins += amount;
        }
    }

    public bool SpendCoins(int amount)
    {
        if (amount < 0 || _coins < amount)
        {
            return false;
        }

        _coins -= amount;
        return true;
    }
}
