using Zenject;
using UnityEngine;

public class GameplayEntity : MonoBehaviour
{
    [Inject] private GameplayEntityManager _entityManager;

    private void OnEnable()
    {
        _entityManager.Register(this);
    }

    private void OnDisable()
    {
        _entityManager.Unregister(this);
    }
}