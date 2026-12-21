using UnityEngine;
using UnityEngine.Events;

public class ShopItem : MonoBehaviour
{
    public enum ItemType
    {
        Normal,
        DamageUpgrade,
        FireRateUpgrade,
        ArmorUpgrade,
        AmmoUpgrade,
        Medkit,
        MaxHealthUpgrade
    }

    [Header("Configuracion del producto")]
    [SerializeField] private string _itemName;
    [SerializeField] private ItemType _itemType;
    [SerializeField] private int _price;
    [SerializeField] private bool _repeatable = true;

    [Header("Configuracion de mejoras")]
    [SerializeField] private int _priceIncrease = 50;

    [Header("Precios de vida maxima")]
    [SerializeField] private int[] _maxHealthPrices = { 150, 300, 500, 750, 1000 };

    [Header("Configuracion del botiquin")]
    [SerializeField] private int _healAmount = 50;

    [Header("Evento para productos normales")]
    [SerializeField] private UnityEvent _onPurchase;

    private bool _purchased = false;

    public string ItemName => _itemName;
    public ItemType Type => _itemType;
    public int HealAmount => _healAmount;

    // Comprobar si el producto es una mejora
    public bool IsUpgrade =>
        _itemType != ItemType.Normal &&
        _itemType != ItemType.Medkit;

    // Obtener el nivel actual de cada mejora
    public int GetLevel(PlayerUpgrades upgrades)
    {
        if (upgrades == null)
            return 0;

        switch (_itemType)
        {
            case ItemType.DamageUpgrade:
                return upgrades.DamageLevel;

            case ItemType.FireRateUpgrade:
                return upgrades.FireRateLevel;

            case ItemType.ArmorUpgrade:
                return upgrades.ArmorLevel;

            case ItemType.AmmoUpgrade:
                return upgrades.AmmoLevel;

            case ItemType.MaxHealthUpgrade:
                return upgrades.MaxHealthLevel;

            default:
                return 0;
        }
    }

    // Calcular el precio progresivo
    public int GetPrice(PlayerWallet wallet)
    {
        PlayerUpgrades upgrades =
            wallet.GetComponentInParent<PlayerUpgrades>();

        if (_itemType == ItemType.MaxHealthUpgrade)
        {
            int level = GetLevel(upgrades);

            if (_maxHealthPrices == null || level < 0 || level >= _maxHealthPrices.Length)
                return 0;

            return _maxHealthPrices[level];
        }

        return _price + GetLevel(upgrades) * _priceIncrease;
    }

    // Comprobar si se puede comprar
    public bool CanBuy(PlayerWallet wallet)
    {
        PlayerUpgrades upgrades =
            wallet.GetComponentInParent<PlayerUpgrades>();

        PlayerHealth health =
            wallet.GetComponentInParent<PlayerHealth>();

        switch (_itemType)
        {
            case ItemType.DamageUpgrade:
                return upgrades != null &&
                       upgrades.CanUpgradeDamage();

            case ItemType.FireRateUpgrade:
                return upgrades != null &&
                       upgrades.CanUpgradeFireRate();

            case ItemType.ArmorUpgrade:
                return upgrades != null &&
                       upgrades.CanUpgradeArmor();

            case ItemType.AmmoUpgrade:
                return upgrades != null &&
                       upgrades.CanUpgradeAmmo();

            case ItemType.MaxHealthUpgrade:
                return upgrades != null &&
                       health != null &&
                       health.CurrentHealth > 0 &&
                       upgrades.CanUpgradeMaxHealth() &&
                       GetPrice(wallet) > 0;

            case ItemType.Medkit:
                return health != null &&
                       health.CanHeal &&
                       _healAmount > 0;

            default:
                return !_purchased || _repeatable;
        }
    }

    // Realizar la compra
    public void Buy(PlayerWallet wallet)
    {
        if (wallet == null)
            return;

        if (!CanBuy(wallet))
        {
            Debug.Log("Producto no disponible");
            return;
        }

        int price = GetPrice(wallet);

        if (!wallet.SpendCoins(price))
        {
            Debug.Log("Dinero insuficiente");
            return;
        }

        PlayerUpgrades upgrades =
            wallet.GetComponentInParent<PlayerUpgrades>();

        PlayerHealth health =
            wallet.GetComponentInParent<PlayerHealth>();

        switch (_itemType)
        {
            case ItemType.DamageUpgrade:
                upgrades.UpgradeDamage();
                break;

            case ItemType.FireRateUpgrade:
                upgrades.UpgradeFireRate();
                break;

            case ItemType.ArmorUpgrade:
                upgrades.UpgradeArmor();
                break;

            case ItemType.AmmoUpgrade:
                upgrades.UpgradeAmmo();
                break;

            case ItemType.MaxHealthUpgrade:
                if (!health.TryUpgradeMaxHealth())
                {
                    wallet.AddCoins(price);
                    return;
                }
                break;

            case ItemType.Medkit:
                if (!health.TryHeal(_healAmount))
                {
                    wallet.AddCoins(price);
                    return;
                }
                break;

            case ItemType.Normal:
                _purchased = true;

                _onPurchase?.Invoke();

                if (!_repeatable)
                {
                    gameObject.SetActive(false);
                }
                break;
        }

        Debug.Log("Has comprado: " + _itemName);
    }
}