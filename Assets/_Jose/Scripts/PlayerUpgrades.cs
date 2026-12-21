using UnityEngine;

public class PlayerUpgrades : MonoBehaviour
{
    [Header("Niveles de mejora")]
    [SerializeField] private int _damageLevel = 0;
    [SerializeField] private int _fireRateLevel = 0;
    [SerializeField] private int _armorLevel = 0;
    [SerializeField] private int _ammoLevel = 0;

    [SerializeField] private int _maxHealthLevel = 0;

    [Header("Configuracion")]
    [SerializeField] private int _maxLevel = 5;

    [SerializeField] private float _damageIncrease = 0.20f;
    [SerializeField] private float _fireRateIncrease = 0.15f;
    [SerializeField] private float _armorIncrease = 0.10f;
    [SerializeField] private int _ammoIncrease = 5;

    [SerializeField] private int _healthIncrease = 20;

    // Propiedades de los niveles
    public int DamageLevel => _damageLevel;
    public int FireRateLevel => _fireRateLevel;
    public int ArmorLevel => _armorLevel;
    public int AmmoLevel => _ammoLevel;
    public int MaxHealthLevel => _maxHealthLevel;
    public int HealthIncrease => _healthIncrease;
    public int MaxLevel => _maxLevel;

    // Multiplicadores de las mejoras
    public float DamageMultiplier =>
        1f + (_damageLevel * _damageIncrease);

    public float FireRateMultiplier =>
        1f + (_fireRateLevel * _fireRateIncrease);

    public float Defense =>
        Mathf.Clamp(_armorLevel * _armorIncrease, 0f, 0.5f);

    public int ExtraAmmo =>
        _ammoLevel * _ammoIncrease;

    // Vida adicional según el nivel de mejora
    public int ExtraHealth =>
        _maxHealthLevel * _healthIncrease;

    // Comprobar si podemos seguir mejorando
    public bool CanUpgradeDamage()
    {
        return _damageLevel < _maxLevel;
    }

    public bool CanUpgradeFireRate()
    {
        return _fireRateLevel < _maxLevel;
    }

    public bool CanUpgradeArmor()
    {
        return _armorLevel < _maxLevel && Defense < 0.5f;
    }

    public bool CanUpgradeAmmo()
    {
        return _ammoLevel < _maxLevel;
    }

    // Mejorar daño
    public void UpgradeDamage()
    {
        if (!CanUpgradeDamage())
            return;

        _damageLevel++;

        Debug.Log("Nivel de daño: " + _damageLevel);
    }

    // Mejorar cadencia
    public void UpgradeFireRate()
    {
        if (!CanUpgradeFireRate())
            return;

        _fireRateLevel++;

        Debug.Log("Nivel de cadencia: " + _fireRateLevel);
    }

    // Mejorar armadura
    public void UpgradeArmor()
    {
        if (!CanUpgradeArmor())
            return;

        _armorLevel++;

        Debug.Log("Nivel de armadura: " + _armorLevel);
    }

    // Mejorar capacidad del cargador
    public void UpgradeAmmo()
    {
        if (!CanUpgradeAmmo())
            return;

        _ammoLevel++;

        Debug.Log("Nivel de cargador: " + _ammoLevel);
    }

    // Comprobar si podemos seguir mejorando la vida máxima
    public bool CanUpgradeMaxHealth()
    {
        return _maxHealthLevel < _maxLevel && _healthIncrease > 0;
    }

    // Mejorar la vida máxima
    public bool TryUpgradeMaxHealth()
    {
        if (!CanUpgradeMaxHealth())
            return false;

        _maxHealthLevel++;

        Debug.Log("Nivel de vida máxima: " + _maxHealthLevel);

        return true;
    }

    // Recuperar el nivel de mejora al cambiar de escena
    public void RestoreMaxHealthLevel(int level)
    {
        _maxHealthLevel = Mathf.Clamp(level, 0, _maxLevel);
    }
}