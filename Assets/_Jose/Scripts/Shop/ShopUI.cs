using UnityEngine;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _interactionText;
    [SerializeField] private TMP_Text _coinsText;

    [SerializeField] private PlayerWallet _wallet;
    [SerializeField] private ShopInteractor _interactor;

    void LateUpdate()
    {
        UpdateCoins();
        UpdateInteraction();
    }

    void UpdateCoins()
    {
        _coinsText.text = "Monedas: " + _wallet.Coins;
    }

    void UpdateInteraction()
    {
        ShopItem item = _interactor.CurrentItem;

        if (item != null && item.isActiveAndEnabled)
        {
            _interactionText.gameObject.SetActive(true);

            if (_wallet.Coins >= item.Price)
            {
                _interactionText.text =
                    item.ItemName + "\n" +
                    "<color=yellow>" + item.Price + " monedas</color>\n" +
                    "[E] Comprar";
            }
            else
            {
                _interactionText.text =
                    item.ItemName + "\n" +
                    "<color=yellow>" + item.Price + " monedas</color>\n" +
                    "<color=red>Dinero insuficiente</color>";
            }
        }
        else
        {
            _interactionText.gameObject.SetActive(false);
        }
    }
}
