using UnityEngine;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _interactionText;
    [SerializeField] private TMP_Text _coinsText;

    [SerializeField] private PlayerWallet _wallet;
    [SerializeField] private ShopInteractor _interactor;

    private PlayerUpgrades _upgrades;
    private PlayerHealth _health;

    void Start()
    {
        _upgrades = _wallet.GetComponentInParent<PlayerUpgrades>();
        _health = _wallet.GetComponentInParent<PlayerHealth>();

        _interactionText.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        UpdateCoins();
        UpdateInteraction();
    }

    // Actualizar contador de monedas
    void UpdateCoins()
    {
        _coinsText.text = "Monedas: " + _wallet.Coins;
    }

    // Actualizar informacion del producto
    void UpdateInteraction()
    {
        ShopItem item = _interactor.CurrentItem;

        if (item == null || !item.isActiveAndEnabled)
        {
            _interactionText.gameObject.SetActive(false);
            return;
        }

        _interactionText.gameObject.SetActive(true);

        string text = item.ItemName + "\n";

        // PRODUCTOS DE MEJORA
        if (item.IsUpgrade)
        {
            if (_upgrades == null)
            {
                _interactionText.text = "Mejora no disponible";
                return;
            }

            text += "Nivel " + item.GetLevel(_upgrades) +
                    "/" + _upgrades.MaxLevel + "\n";

            // VIDA MÁXIMA
            if (item.Type == ShopItem.ItemType.MaxHealthUpgrade &&
                _upgrades.MaxHealthLevel < _upgrades.MaxLevel)
            {
                if (!item.CanBuy(_wallet))
                {
                    _interactionText.text = text + "<color=red>No disponible</color>";
                    return;
                }

                text += "+" + _upgrades.HealthIncrease + " de vida actual y máxima\n";
            }

            if (!item.CanBuy(_wallet))
            {
                _interactionText.text = text +
                    "<color=green>NIVEL MAXIMO</color>";

                return;
            }
        }

        // BOTIQUINES
        if (item.Type == ShopItem.ItemType.Medkit)
        {
            if (_health == null)
            {
                _interactionText.text = "Botiquin no disponible";
                return;
            }

            if (_health.CurrentHealth >= _health.MaxHealth)
            {
                _interactionText.text = text +
                    "<color=green>VIDA COMPLETA</color>";

                return;
            }

            if (!item.CanBuy(_wallet))
            {
                _interactionText.text = text +
                    "<color=red>No disponible</color>";

                return;
            }

            text += "Recupera hasta " + item.HealAmount +
                    " de vida\n";
        }

        // PRECIO DEL PRODUCTO
        int price = item.GetPrice(_wallet);

        text += "<color=yellow>" + price +
                " monedas</color>\n";

        // COMPROBAR DINERO
        if (_wallet.Coins >= price)
        {
            if (item.IsUpgrade)
            {
                text += "[E] Mejorar";
            }
            else
            {
                text += "[E] Comprar";
            }
        }
        else
        {
            text += "<color=red>Dinero insuficiente</color>";
        }

        _interactionText.text = text;
    }
}