using UnityEngine;
using Zenject;

namespace Patterns.Factory
{
    /// <summary>
    /// Factory for creating views from observable models.
    /// Demonstrates factory pattern with Zenject integration.
    /// </summary>
    public class EntityView : MonoBehaviour
    {
        public System.Guid EntityId { get; private set; }

        public void Initialize(ReactiveExtensions.ObservableEntity entity)
        {
            EntityId = entity.Id;

            // Subscribe to model changes
            entity.Name.Subscribe(name => UpdateNameDisplay(name));
            entity.Health.Subscribe(health => UpdateHealthDisplay(health));
        }

        private void UpdateNameDisplay(string name)
        {
            // Update UI
        }

        private void UpdateHealthDisplay(int health)
        {
            // Update UI
        }

        /// <summary>
        /// Factory creates view prefab and initializes with model.
        /// </summary>
        public class Factory : IFactory<ReactiveExtensions.ObservableEntity, EntityView>
        {
            private readonly DiContainer container;
            private readonly GameObject prefab;

            public Factory(DiContainer container)
            {
                this.container = container;
                prefab = Resources.Load<GameObject>("Prefabs/EntityView");
            }

            public EntityView Create(ReactiveExtensions.ObservableEntity entity)
            {
                var view = container.InstantiatePrefabForComponent<EntityView>(prefab);
                view.Initialize(entity);
                return view;
            }
        }
    }
}
