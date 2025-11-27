using UnityEngine;

namespace Spawning
{
    public interface ISpawnPositionStrategy
    {
        Vector3 GetSpawnPosition();
    }
}
