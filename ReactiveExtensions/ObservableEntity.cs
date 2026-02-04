using System;
using UniRx;
using Zenject;

namespace Patterns.ReactiveExtensions
{
    /// <summary>
    /// Observable model demonstrating UniRx reactive properties.
    /// Changes to properties automatically notify subscribers.
    /// </summary>
    public class ObservableEntity : IDisposable
    {
        public Guid Id { get; }

        // Reactive properties - subscribers notified on change
        public ReactiveProperty<string> Name { get; }
        public ReactiveProperty<int> Health { get; }
        public ReactiveProperty<bool> IsActive { get; }
        public ReactiveProperty<float> Speed { get; }

        // Reactive collection - notifies on add/remove/reset
        public ReactiveCollection<ObservableItem> Items { get; }

        private readonly CompositeDisposable disposables = new CompositeDisposable();

        private ObservableEntity(EntityState state, IObservable<Guid> onEntityRemoved)
        {
            Id = state.Id;
            Name = new ReactiveProperty<string>(state.Name);
            Health = new ReactiveProperty<int>(state.Health);
            IsActive = new ReactiveProperty<bool>(state.IsActive);
            Speed = new ReactiveProperty<float>(state.Speed);
            Items = new ReactiveCollection<ObservableItem>();

            // Subscribe to external removal signal
            onEntityRemoved
                .Where(id => id == Id)
                .Subscribe(_ => IsActive.Value = false)
                .AddTo(disposables);
        }

        /// <summary>
        /// Updates all properties from state object.
        /// SetValueAndForceNotify ensures notification even if value unchanged.
        /// </summary>
        public void Update(EntityState state)
        {
            Name.SetValueAndForceNotify(state.Name);
            Health.Value = state.Health;
            IsActive.Value = state.IsActive;
            Speed.Value = state.Speed;
        }

        /// <summary>
        /// Converts current state back to serializable object.
        /// </summary>
        public EntityState GetState()
        {
            return new EntityState
            {
                Id = Id,
                Name = Name.Value,
                Health = Health.Value,
                IsActive = IsActive.Value,
                Speed = Speed.Value
            };
        }

        public void Dispose()
        {
            Name?.Dispose();
            Health?.Dispose();
            IsActive?.Dispose();
            Speed?.Dispose();
            disposables.Dispose();
        }

        /// <summary>
        /// Factory with DI - resolves dependencies from container.
        /// </summary>
        public class Factory : IFactory<EntityState, ObservableEntity>
        {
            private readonly IObservable<Guid> onEntityRemoved;

            public Factory(DiContainer container)
            {
                // Get removal stream from game model
                var gameModel = container.Resolve<GameStateModel>();
                onEntityRemoved = gameModel.OnEntityRemoved;
            }

            public ObservableEntity Create(EntityState state)
            {
                return new ObservableEntity(state, onEntityRemoved);
            }
        }
    }

    /// <summary>
    /// Plain state object for serialization/network transfer.
    /// </summary>
    [Serializable]
    public class EntityState
    {
        public Guid Id;
        public string Name;
        public int Health;
        public bool IsActive;
        public float Speed;
    }
}
