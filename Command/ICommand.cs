namespace Patterns.Command
{
    /// <summary>
    /// Command interface for undo/redo system.
    /// Each command encapsulates an action and its reverse.
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Whether this command should be saved to history.
        /// Some commands (like selection) don't need undo.
        /// </summary>
        bool Save { get; }

        /// <summary>
        /// Executes the command action.
        /// </summary>
        void Execute();

        /// <summary>
        /// Reverses the command action (undo).
        /// </summary>
        void Restore();
    }
}
