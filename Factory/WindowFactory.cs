using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Patterns.Factory
{
    /// <summary>
    /// Factory for creating UI windows by type.
    /// Demonstrates runtime type-based instantiation.
    /// </summary>
    public class WindowFactory
    {
        private readonly DiContainer container;
        private readonly Dictionary<Type, GameObject> prefabCache = new Dictionary<Type, GameObject>();

        public WindowFactory(DiContainer container)
        {
            this.container = container;
        }

        /// <summary>
        /// Creates window of specified type from prefab.
        /// </summary>
        public IWindow CreateWindow<T>() where T : IWindow
        {
            return CreateWindow(typeof(T));
        }

        public IWindow CreateWindow(Type windowType)
        {
            if (!prefabCache.TryGetValue(windowType, out var prefab))
            {
                // Load prefab by type name convention
                var prefabPath = $"Prefabs/UI/{windowType.Name}";
                prefab = Resources.Load<GameObject>(prefabPath);

                if (prefab == null)
                    throw new InvalidOperationException($"Window prefab not found: {prefabPath}");

                prefabCache[windowType] = prefab;
            }

            return container.InstantiatePrefabForComponent<IWindow>(prefab);
        }
    }

    /// <summary>
    /// Interface for all UI windows.
    /// </summary>
    public interface IWindow
    {
        void Show();
        void Hide();
        void Initialize(System.Guid targetId);
    }
}
