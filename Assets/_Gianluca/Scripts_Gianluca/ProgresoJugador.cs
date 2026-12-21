using UnityEngine;

// Recupera las mejoras y monedas al comenzar el nivel.
// Al morir conserva las mejoras y pierde las monedas.
// Al salir en barco conserva mejoras, monedas y vida.

public class ProgresoJugador : MonoBehaviour
{
    PlayerUpgrades _mejoras;
    PlayerWallet _cartera;
    PlayerHealth _vida;
    LevelController _levelController;
    bool _muerto;

    void Start()
    {
        _mejoras = GetComponentInParent<PlayerUpgrades>();
        _cartera = GetComponentInParent<PlayerWallet>();
        _vida = GetComponentInParent<PlayerHealth>();
        _levelController = FindAnyObjectByType<LevelController>();

        if (DatosPartida.instance && DatosPartida.instance.hayDatos)
            Cargar();
    }

    void Update()
    {
        // MUERTE: conserva mejoras, pierde las monedas
        // y recupera toda la vida al reiniciar
        if (!_muerto && _vida && _vida.CurrentHealth <= 0)
        {
            _muerto = true;

            Guardar(0, -1f);

            if (_levelController)
                _levelController.TriggerReloadLevel();
        }
    }

    // Lo llama BarcoSalida antes de cargar el siguiente nivel
    public void GuardarAlSalir()
    {
        if (_muerto || !_vida || _vida.CurrentHealth <= 0)
            return;

        // VIDA: conserva la vida restante al cambiar de nivel
        Guardar(_cartera.Coins, _vida.CurrentHealth);
    }

    // Guarda las monedas, mejoras y vida
    void Guardar(int monedas, float vida)
    {
        if (DatosPartida.instance && _mejoras)
        {
            DatosPartida.instance.Guardar(
                _mejoras,
                monedas,
                vida
            );
        }
    }

    // Recupera las mejoras y las monedas guardadas
    void Cargar()
    {
        DatosPartida datos = DatosPartida.instance;

        for (int i = _mejoras.DamageLevel;
             i < datos.nivelDanio; i++)
            _mejoras.UpgradeDamage();

        for (int i = _mejoras.FireRateLevel;
             i < datos.nivelCadencia; i++)
            _mejoras.UpgradeFireRate();

        for (int i = _mejoras.ArmorLevel;
             i < datos.nivelArmadura; i++)
            _mejoras.UpgradeArmor();

        for (int i = _mejoras.AmmoLevel;
             i < datos.nivelMunicion; i++)
            _mejoras.UpgradeAmmo();

        _cartera.SpendCoins(_cartera.Coins);
        _cartera.AddCoins(datos.monedas);
    }
}