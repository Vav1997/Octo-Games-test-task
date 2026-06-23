using System.Collections.Generic;

public class GameplayEntityManager
{
    private readonly HashSet<GameplayEntity> _activeEntities = new();

    public IReadOnlyCollection<GameplayEntity> ActiveEntities => _activeEntities;

    public void Register(GameplayEntity entity)
    {
        _activeEntities.Add(entity);
    }

    public void Unregister(GameplayEntity entity)
    {
        _activeEntities.Remove(entity);
    }
}