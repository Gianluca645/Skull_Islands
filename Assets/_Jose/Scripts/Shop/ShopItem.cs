using UnityEngine;
using UnityEngine.Events;

public class ShopItem : MonoBehaviour
{
    [SerializeField] private string _itemName;
    [SerializeField] private int _price;
    [SerializeField] private bool _repeatable = true;

    [SerializeField] private UnityEvent _onPurchase;

    public string ItemName => _itemName;
    public int Price => _price;

    private bool _purchased = false;

    public void Buy(PlayerWallet wallet)
    {
        if (_purchased && !_repeatable)
            return;

        if (wallet.SpendCoins(_price))
        {
            Debug.Log("Has comprado " + _itemName);

            _purchased = true;

            _onPurchase?.Invoke();

            if (!_repeatable)
            {
                gameObject.SetActive(false);
            }
        }
        else
        {
            Debug.Log("No tienes suficientes monedas");
        }
    }
}