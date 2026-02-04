using System.Collections.Generic;
using UnityEngine;

namespace Patterns.Command
{
    /// <summary>
    /// Manages command history for undo/redo functionality.
    /// Uses DropoutStack to limit memory usage.
    /// </summary>
    public class CommandHistory : ICommandHistory
    {
        private readonly DropoutStack<ICommand> commandHistory;
        private readonly Stack<ICommand> redoStack;

        public CommandHistory(int capacity = 50)
        {
            commandHistory = new DropoutStack<ICommand>(capacity);
            redoStack = new Stack<ICommand>(capacity);
        }

        /// <summary>
        /// Executes command and adds to history if Save is true.
        /// Clears redo stack on new action.
        /// </summary>
        public void Add(ICommand command)
        {
            if (command == null) return;

            if (command.Save)
                redoStack.Clear();

            Execute(command);
            Debug.Log($"Command executed: {command}");
        }

        private void Execute(ICommand command)
        {
            if (command.Save)
                commandHistory.Push(command);

            command.Execute();
        }

        /// <summary>
        /// Undoes last command and moves it to redo stack.
        /// </summary>
        public void Undo()
        {
            var command = commandHistory.Pop();
            if (command == null) return;

            command.Restore();
            redoStack.Push(command);
            Debug.Log($"Undo: {command}");
        }

        /// <summary>
        /// Re-executes last undone command.
        /// </summary>
        public void Redo()
        {
            if (redoStack.Count == 0) return;

            var command = redoStack.Pop();
            Execute(command);
            Debug.Log($"Redo: {command}");
        }

        public bool CanUndo => commandHistory.Count > 0;
        public bool CanRedo => redoStack.Count > 0;
    }

    public interface ICommandHistory
    {
        void Add(ICommand command);
        void Undo();
        void Redo();
        bool CanUndo { get; }
        bool CanRedo { get; }
    }
}
