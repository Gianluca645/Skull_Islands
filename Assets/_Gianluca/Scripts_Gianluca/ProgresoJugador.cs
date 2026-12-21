
using UnityEngine;
 
//  Al empezar un nivel: recupera las mejoras y las monedas guardadas en DatosPartida.
//  Si el jugador muere: guarda las mejoras con 0 monedas y reinicia el nivel (LevelController).
//  Al salir en el barco guarda las mejoras y las monedas que tenga.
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
 
        if (DatosPartida.instance && DatosPartida.instance.hayDatos) Cargar();
    }
 
    void Update()
    {
        // MUERTE, conserva las mejoras, pierde todas las monedas y reinicia el nivel
        if (!_muerto && _vida && _vida.CurrentHealth <= 0)
        {
            _muerto = true;
            Guardar(0); // Guarda 0 monedas y las mejoras que el jugador ha ido comprando
            if (_levelController) _levelController.TriggerReloadLevel();   // recarga la escena
        }
    }
 
    // Esto la llama BarcoSalida antes de cargar el siguiente nivel
    public void GuardarAlSalir()
    {
        Guardar(_cartera.Coins);
    }
 
    void Guardar(int monedas)
    {
        if (DatosPartida.instance && _mejoras) DatosPartida.instance.Guardar(_mejoras, monedas);
    }
 
    // Vuelve a poner las mejoras y las monedas guardadas
    void Cargar()
    {
        DatosPartida datos = DatosPartida.instance;
 
        // Esto sube cada mejora hasta el nivel guardado
        for (int i = _mejoras.DamageLevel; i < datos.nivelDanio; i++) _mejoras.UpgradeDamage();
        for (int i = _mejoras.FireRateLevel; i < datos.nivelCadencia; i++) _mejoras.UpgradeFireRate();
        for (int i = _mejoras.ArmorLevel; i < datos.nivelArmadura; i++) _mejoras.UpgradeArmor();
        for (int i = _mejoras.AmmoLevel; i < datos.nivelMunicion; i++) _mejoras.UpgradeAmmo();
 
        // Deja las monedas exactamente en las guardadas
        _cartera.SpendCoins(_cartera.Coins);
        _cartera.AddCoins(datos.monedas);
    }
}
 

