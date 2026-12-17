using UnityEngine;
using UnityEngine.InputSystem;

public class ShopInteractor : MonoBehaviour
{
    [SerializeField] private Camera _playerCamera;
    [SerializeField] private float _interactionDistance = 3f;

    private PlayerWallet _wallet;
    private ShopItem _currentItem;

    public ShopItem CurrentItem => _currentItem;

    void Start()
    {
        _wallet = GetComponent<PlayerWallet>();
    }

    void Update()
    {
        DetectItem();

        if (_currentItem != null &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            _currentItem.Buy(_wallet);
        }
    }

    void DetectItem()
    {
        _currentItem = null;

        Ray ray = _playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, _interactionDistance,
                            Physics.DefaultRaycastLayers,
                            QueryTriggerInteraction.Ignore))
        {
            _currentItem = hit.collider.GetComponentInParent<ShopItem>();
        }
    }
}
