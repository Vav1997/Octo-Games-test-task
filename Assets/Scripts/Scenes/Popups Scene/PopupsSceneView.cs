using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class PopupsSceneView : MonoBehaviour, IInitializeableView, IDeInitializeableView
{
    [SerializeField] private Button _showPopupButton;
    private PopupsSceneController _controller;

    // TODO the initialization should be from a bootstrap class (single entro point)

    private void Awake()
    {
        Initialize();
    }

     public void Initialize(IViewDataContainer dataContainer = null)
    {
        _showPopupButton.onClick.AddListener(ShowPopupButtonListener);
    }

    [Inject]
    public void Inject(PopupsSceneController controller)
    {
        _controller = controller;
    }


    public void ShowPopupButtonListener()
    {
        _controller.ShowPopupButtonHandler();
        //TODO before inactivating the button make sure that the controller successfuly processed it.
        _showPopupButton.transform.gameObject.SetActive(false);
    }

    public void OnDestroy()
    {
        DeInitialize();
    }

    public void DeInitialize()
    {
        _showPopupButton.onClick.RemoveListener(ShowPopupButtonListener);
    }
}
