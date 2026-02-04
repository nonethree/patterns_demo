using System;
using Patterns.Command;
using Patterns.DependencyInjection;
using Zenject;

namespace Patterns.Services
{
    /// <summary>
    /// Service that connects undo/redo signals to command history.
    /// </summary>
    public class CommandHistoryService : IInitializable, IDisposable
    {
        private readonly SignalBus signalBus;
        private readonly CommandHistory commandHistory;

        public CommandHistoryService(SignalBus signalBus, CommandHistory commandHistory)
        {
            this.signalBus = signalBus;
            this.commandHistory = commandHistory;
        }

        public void Initialize()
        {
            signalBus.Subscribe<UndoSignal>(_ => commandHistory.Undo());
            signalBus.Subscribe<RedoSignal>(_ => commandHistory.Redo());
        }

        public void Dispose()
        {
            signalBus.TryUnsubscribe<UndoSignal>(_ => commandHistory.Undo());
            signalBus.TryUnsubscribe<RedoSignal>(_ => commandHistory.Redo());
        }
    }
}
