using System;
using UniRx;
using Zenject;

namespace Patterns.Inventory
{
    /// <summary>
    /// Simple observable item model for inventory demo.
    /// </summary>
    public class ObservableItem : IModel, IUpdatable<ItemState>, IStateable<ItemState>
    {
        public Guid Id { get; }
        public ReactiveProperty<string> Name { get; }
        public ReactiveProperty<int> Quantity { get; }
        public ReactiveProperty<float> Weight { get; }

        public ObservableItem(ItemState state)
        {
            Id = state.Id;
            Name = new ReactiveProperty<string>(state.Name);
            Quantity = new ReactiveProperty<int>(state.Quantity);
            Weight = new ReactiveProperty<float>(state.Weight);
        }

        public void Update(ItemState state)
        {
            Name.Value = state.Name;
            Quantity.Value = state.Quantity;
            Weight.Value = state.Weight;
        }

        public ItemState GetState()
        {
            return new ItemState
            {
                Id = Id,
                Name = Name.Value,
                Quantity = Quantity.Value,
                Weight = Weight.Value
            };
        }

        public void Dispose()
        {
            Name?.Dispose();
            Quantity?.Dispose();
            Weight?.Dispose();
        }

        public class Factory : IFactory<ItemState, ObservableItem>
        {
            public ObservableItem Create(ItemState state) => new ObservableItem(state);
        }
    }

    [Serializable]
    public class ItemState
    {
        public Guid Id;
        public string Name;
        public int Quantity;
        public float Weight;
    }
}
