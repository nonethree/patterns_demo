using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace Patterns.StateMachine
{
    /// <summary>
    /// Abstract base state with common functionality.
    /// Concrete states implement specific behavior.
    /// </summary>
    public abstract class BaseGameState : IViewState
    {
        // Injected dependencies available to all states
        protected readonly IWindowController WindowController;
        protected readonly CameraController CameraController;

        public GameViewState ID { get; protected set; }

        protected BaseGameState(
            IWindowController windowController,
            CameraController cameraController)
        {
            WindowController = windowController;
            CameraController = cameraController;
        }

        // Abstract methods each state must implement
        public abstract void Enter();
        public abstract void Exit();
        public abstract void Update(float deltaTime);
        public abstract void OnPointerClick(PointerEventData eventData, IInteractable target);
        public abstract void OnPointerEnter(PointerEventData eventData, IInteractable target);
        public abstract void OnPointerExit(PointerEventData eventData, IInteractable target);
        public abstract void OnBeginDrag(PointerEventData eventData, IInteractable target);
        public abstract void OnDrag(PointerEventData eventData, IInteractable target);
        public abstract void OnEndDrag(PointerEventData eventData, IInteractable target);

        // Utility methods for derived states
        protected Vector2 ScreenToWorldPosition(PointerEventData eventData)
        {
            return CameraController.Camera.ScreenToWorldPoint(eventData.position);
        }

        /// <summary>
        /// Factory creates appropriate state based on enum.
        /// Uses DiContainer to resolve dependencies.
        /// </summary>
        public class Factory : IFactory<GameViewState, BaseGameState>
        {
            private readonly DiContainer container;

            public Factory(DiContainer container)
            {
                this.container = container;
            }

            public BaseGameState Create(GameViewState stateType)
            {
                var windowController = container.Resolve<IWindowController>();
                var cameraController = container.Resolve<CameraController>();

                return stateType switch
                {
                    GameViewState.Edit => new EditState(windowController, cameraController,
                        container.Resolve<ICommandHistory>()),
                    GameViewState.Play => new PlayState(windowController, cameraController),
                    GameViewState.Pause => new PauseState(windowController, cameraController),
                    _ => throw new ArgumentException($"Unknown state: {stateType}")
                };
            }
        }
    }

    // Placeholder interfaces for compilation
    public interface IWindowController
    {
        void ShowWindow<T>();
        void HideAll();
    }

    public interface ICommandHistory
    {
        void Add(Command.ICommand command);
    }

    public class CameraController : MonoBehaviour
    {
        public Camera Camera => GetComponent<Camera>();
    }
}
