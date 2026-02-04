using System;
using UniRx;

namespace Patterns.ReactiveExtensions
{
    /// <summary>
    /// Central game state using reactive properties.
    /// UI and systems can subscribe to state changes.
    /// </summary>
    public class GameStateModel : IDisposable
    {
        // Game state properties
        public ReactiveProperty<bool> IsPlaying { get; } = new ReactiveProperty<bool>(false);
        public ReactiveProperty<bool> IsPaused { get; } = new ReactiveProperty<bool>(false);
        public ReactiveProperty<float> SimulationSpeed { get; } = new ReactiveProperty<float>(1f);
        public ReactiveProperty<int> Score { get; } = new ReactiveProperty<int>(0);

        // Entity management
        public ReactiveCollection<Guid> EntityIds { get; } = new ReactiveCollection<Guid>();

        // Observable streams derived from collection
        public IObservable<Guid> OnEntityAdded => EntityIds.ObserveAdd().Select(e => e.Value);
        public IObservable<Guid> OnEntityRemoved => EntityIds.ObserveRemove().Select(e => e.Value);

        /// <summary>
        /// Combined stream that fires on any entity change.
        /// Demonstrates stream merging.
        /// </summary>
        public IObservable<Unit> OnEntitiesChanged =>
            EntityIds.ObserveAdd().AsUnitObservable()
                .Merge(EntityIds.ObserveRemove().AsUnitObservable())
                .Merge(EntityIds.ObserveReset());

        public void Dispose()
        {
            IsPlaying?.Dispose();
            IsPaused?.Dispose();
            SimulationSpeed?.Dispose();
            Score?.Dispose();
        }
    }
}
