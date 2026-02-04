using Patterns.ReactiveExtensions;
using Zenject;

namespace Patterns.Inventory
{
    /// <summary>
    /// Concrete inventory for entities.
    /// Shows how AbstractInventory is extended for specific types.
    /// </summary>
    public class EntityInventory : AbstractInventory<ObservableEntity, EntityState>
    {
        public EntityInventory(IFactory<EntityState, ObservableEntity> factory)
            : base(factory)
        {
        }
    }

    /// <summary>
    /// Example of another inventory type for items.
    /// </summary>
    public class ItemInventory : AbstractInventory<ObservableItem, ItemState>
    {
        public ItemInventory(IFactory<ItemState, ObservableItem> factory)
            : base(factory)
        {
        }
    }
}
