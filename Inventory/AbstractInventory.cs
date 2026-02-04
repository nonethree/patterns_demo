using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using Zenject;

namespace Patterns.Inventory
{
    /// <summary>
    /// Generic reactive inventory for managing collections of models.
    /// Demonstrates: generics, reactive collections, factory pattern, observable streams.
    /// </summary>
    /// <typeparam name="TModel">Observable model type</typeparam>
    /// <typeparam name="TState">State/DTO type for serialization</typeparam>
    public abstract class AbstractInventory<TModel, TState> : IEnumerable<TModel>, IInventory<TModel>
        where TModel : class, IModel, IUpdatable<TState>
    {
        private readonly IFactory<TState, TModel> factory;
        private readonly ReactiveCollection<TModel> models = new ReactiveCollection<TModel>();

        // Cached observable stream
        private IObservable<Unit> changedStream;

        public TModel[] Models => models.ToArray();
        public int Count => models.Count;

        protected AbstractInventory(IFactory<TState, TModel> factory)
        {
            this.factory = factory;
        }

        #region IEnumerable Implementation

        public IEnumerator<TModel> GetEnumerator() => models.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        #endregion

        #region Observable Streams

        /// <summary>
        /// Fires when any change occurs (add/remove/reset).
        /// Uses Merge to combine multiple streams.
        /// </summary>
        public IObservable<Unit> OnChangedAsObservable()
        {
            return changedStream ??= models.ObserveAdd().AsUnitObservable()
                .Merge(models.ObserveRemove().AsUnitObservable())
                .Merge(models.ObserveReset());
        }

        /// <summary>
        /// Fires when model is added, provides the model.
        /// </summary>
        public IObservable<TModel> OnAddedAsObservable()
        {
            return models.ObserveAdd().Select(e => e.Value);
        }

        /// <summary>
        /// Fires when model is removed, provides the model.
        /// </summary>
        public IObservable<TModel> OnRemovedAsObservable()
        {
            return models.ObserveRemove().Select(e => e.Value);
        }

        /// <summary>
        /// Creates observable that tracks specific model's presence.
        /// Emits model when added, null when removed.
        /// </summary>
        public IObservable<TModel> ObserveModel(Guid modelId)
        {
            return OnAddedAsObservable()
                .Where(m => m.Id == modelId)
                .Merge(OnRemovedAsObservable()
                    .Where(m => m.Id == modelId)
                    .Select(_ => default(TModel)));
        }

        #endregion

        #region CRUD Operations

        /// <summary>
        /// Creates model from state using injected factory.
        /// </summary>
        public TModel CreateModel(TState state)
        {
            if (state == null) return null;

            var model = factory.Create(state);
            models.Add(model);
            return model;
        }

        /// <summary>
        /// Creates new or updates existing model.
        /// Useful for sync with external state.
        /// </summary>
        public TModel CreateOrUpdate(Guid modelId, TState state)
        {
            var model = GetModelById(modelId);
            if (model == null)
                return CreateModel(state);

            model.Update(state);
            return model;
        }

        /// <summary>
        /// Removes model by ID.
        /// </summary>
        public void RemoveModel(Guid modelId)
        {
            var model = models.FirstOrDefault(m => m.Id == modelId);
            if (model != null)
                models.Remove(model);
        }

        /// <summary>
        /// Gets model by ID or null if not found.
        /// </summary>
        public TModel GetModelById(Guid modelId)
        {
            return models.FirstOrDefault(m => m.Id == modelId);
        }

        public bool ContainsModel(Guid modelId)
        {
            return models.Any(m => m.Id == modelId);
        }

        /// <summary>
        /// Removes all models and disposes them.
        /// </summary>
        public void Clear()
        {
            var copy = models.ToArray();
            foreach (var model in copy)
            {
                models.Remove(model);
                model.Dispose();
            }
        }

        #endregion
    }

    #region Interfaces

    public interface IInventory<TModel>
    {
        TModel GetModelById(Guid modelId);
        bool ContainsModel(Guid modelId);
    }

    public interface IModel : IDisposable
    {
        Guid Id { get; }
    }

    public interface IUpdatable<TState>
    {
        void Update(TState state);
    }

    public interface IStateable<TState>
    {
        TState GetState();
    }

    #endregion
}
