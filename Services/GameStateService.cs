using System;
using Patterns.DependencyInjection;
using Patterns.ReactiveExtensions;
using Zenject;

namespace Patterns.Services
{
    /// <summary>
    /// Service that connects signals to game state model.
    /// Demonstrates service pattern with Zenject lifecycle.
    /// </summary>
    public class GameStateService : IInitializable, IDisposable
    {
        private readonly SignalBus signalBus;
        private readonly GameStateModel stateModel;

        public GameStateService(SignalBus signalBus, GameStateModel stateModel)
        {
            this.signalBus = signalBus;
            this.stateModel = stateModel;
        }

        /// <summary>
        /// Called by Zenject after construction.
        /// Subscribe to signals here.
        /// </summary>
        public void Initialize()
        {
            signalBus.Subscribe<PlaySignal>(_ => HandlePlay());
            signalBus.Subscribe<PauseSignal>(_ => HandlePause());
            signalBus.Subscribe<StopSignal>(_ => HandleStop());
        }

        private void HandlePlay()
        {
            stateModel.IsPlaying.Value = true;
            stateModel.IsPaused.Value = false;
        }

        private void HandlePause()
        {
            stateModel.IsPaused.Value = true;
        }

        private void HandleStop()
        {
            stateModel.IsPlaying.Value = false;
            stateModel.IsPaused.Value = false;
        }

        /// <summary>
        /// Called by Zenject on cleanup.
        /// Unsubscribe to prevent memory leaks.
        /// </summary>
        public void Dispose()
        {
            signalBus.TryUnsubscribe<PlaySignal>(_ => HandlePlay());
            signalBus.TryUnsubscribe<PauseSignal>(_ => HandlePause());
            signalBus.TryUnsubscribe<StopSignal>(_ => HandleStop());
        }
    }
}
