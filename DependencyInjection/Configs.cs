using UnityEngine;

namespace Patterns.DependencyInjection
{
    /// <summary>
    /// ScriptableObject configs injected via Zenject.
    /// Allows designers to tweak values without code changes.
    /// </summary>

    [CreateAssetMenu(fileName = "GameConfig", menuName = "Config/Game")]
    public class GameConfig : ScriptableObject
    {
        [Header("Command History")]
        public int CommandHistoryCapacity = 50;

        [Header("Simulation")]
        public float DefaultSimulationSpeed = 1f;
        public int MaxEntities = 100;
    }

    [CreateAssetMenu(fileName = "UIConfig", menuName = "Config/UI")]
    public class UIConfig : ScriptableObject
    {
        [Header("Panels")]
        public int InitialPoolSize = 10;
        public float AnimationDuration = 0.3f;
    }
}
