namespace Patterns.DependencyInjection
{
    /// <summary>
    /// Signal definitions for Zenject SignalBus.
    /// Signals enable decoupled communication between systems.
    /// </summary>

    // Parameterless signals
    public class PlaySignal { }
    public class PauseSignal { }
    public class StopSignal { }
    public class UndoSignal { }
    public class RedoSignal { }

    // Generic signal with typed parameter
    public class Signal<T>
    {
        public T Param { get; }
        public Signal(T param) => Param = param;
    }

    // Specific signals with parameters
    public class ChangeStateSignal : Signal<GameViewState>
    {
        public ChangeStateSignal(GameViewState state) : base(state) { }
    }

    public class EntityCreatedSignal : Signal<System.Guid>
    {
        public EntityCreatedSignal(System.Guid entityId) : base(entityId) { }
    }
}
