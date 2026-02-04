using System;
using Patterns.Inventory;
using Patterns.ReactiveExtensions;

namespace Patterns.Command
{
    /// <summary>
    /// Command to create a new entity with full undo support.
    /// </summary>
    public class CreateEntityCommand : ICommand
    {
        public bool Save => true;

        private readonly EntityInventory inventory;
        private readonly GameStateModel gameState;
        private readonly EntityState initialState;
        private Guid entityId;

        public CreateEntityCommand(
            EntityState state,
            EntityInventory inventory,
            GameStateModel gameState)
        {
            this.initialState = state;
            this.inventory = inventory;
            this.gameState = gameState;
            entityId = state.Id;
        }

        public void Execute()
        {
            inventory.CreateModel(initialState);
            gameState.EntityIds.Add(entityId);
        }

        public void Restore()
        {
            gameState.EntityIds.Remove(entityId);
            inventory.RemoveModel(entityId);
        }

        public override string ToString() => $"CreateEntity: {initialState.Name}";
    }

    /// <summary>
    /// Abstract base for commands that modify existing entities.
    /// Saves state before modification for undo.
    /// </summary>
    public abstract class ModifyEntityCommand : ICommand
    {
        public bool Save => true;

        protected readonly Guid EntityId;
        protected readonly EntityInventory Inventory;
        protected EntityState SavedState;

        protected ModifyEntityCommand(Guid entityId, EntityInventory inventory)
        {
            EntityId = entityId;
            Inventory = inventory;
        }

        public abstract void Execute();
        public abstract void Restore();

        protected void SaveCurrentState()
        {
            var entity = Inventory.GetModelById(EntityId);
            if (entity != null)
                SavedState = entity.GetState();
        }
    }

    /// <summary>
    /// Command to rename an entity.
    /// </summary>
    public class RenameEntityCommand : ModifyEntityCommand
    {
        private readonly string newName;

        public RenameEntityCommand(Guid entityId, string newName, EntityInventory inventory)
            : base(entityId, inventory)
        {
            this.newName = newName;
        }

        public override void Execute()
        {
            SaveCurrentState();
            var entity = Inventory.GetModelById(EntityId);
            if (entity != null)
                entity.Name.Value = newName;
        }

        public override void Restore()
        {
            var entity = Inventory.GetModelById(EntityId);
            if (entity != null && SavedState != null)
                entity.Name.Value = SavedState.Name;
        }

        public override string ToString() =>
            $"Rename: {SavedState?.Name} -> {newName}";
    }

    /// <summary>
    /// Command to change entity health.
    /// </summary>
    public class ChangeHealthCommand : ModifyEntityCommand
    {
        private readonly int newHealth;

        public ChangeHealthCommand(Guid entityId, int health, EntityInventory inventory)
            : base(entityId, inventory)
        {
            newHealth = health;
        }

        public override void Execute()
        {
            SaveCurrentState();
            var entity = Inventory.GetModelById(EntityId);
            if (entity != null)
                entity.Health.Value = newHealth;
        }

        public override void Restore()
        {
            var entity = Inventory.GetModelById(EntityId);
            if (entity != null && SavedState != null)
                entity.Health.Value = SavedState.Health;
        }

        public override string ToString() =>
            $"ChangeHealth: {SavedState?.Health} -> {newHealth}";
    }
}
