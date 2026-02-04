using UnityEngine;
using UnityEngine.EventSystems;

namespace Patterns.StateMachine
{
    /// <summary>
    /// Play state - simulation is running, limited interaction.
    /// </summary>
    public class PlayState : BaseGameState
    {
        public PlayState(
            IWindowController windowController,
            CameraController cameraController)
            : base(windowController, cameraController)
        {
            ID = GameViewState.Play;
        }

        public override void Enter()
        {
            Debug.Log("Entered Play State");
            // Enable simulation UI, start simulation loop
        }

        public override void Exit()
        {
            // Cleanup play-specific state
        }

        public override void Update(float deltaTime)
        {
            // Simulation update happens here or in separate system
        }

        // In play mode, interactions are limited
        public override void OnPointerClick(PointerEventData eventData, IInteractable target)
        {
            // Only allow inspection, not modification
            if (target != null)
                WindowController.ShowWindow<InspectorWindow>();
        }

        public override void OnPointerEnter(PointerEventData eventData, IInteractable target)
        {
            if (target != null)
                target.IsHovered = true;
        }

        public override void OnPointerExit(PointerEventData eventData, IInteractable target)
        {
            if (target != null)
                target.IsHovered = false;
        }

        // No drag operations in play mode
        public override void OnBeginDrag(PointerEventData eventData, IInteractable target) { }
        public override void OnDrag(PointerEventData eventData, IInteractable target) { }
        public override void OnEndDrag(PointerEventData eventData, IInteractable target) { }
    }

    /// <summary>
    /// Pause state - simulation paused, can inspect but not modify.
    /// </summary>
    public class PauseState : BaseGameState
    {
        public PauseState(
            IWindowController windowController,
            CameraController cameraController)
            : base(windowController, cameraController)
        {
            ID = GameViewState.Pause;
        }

        public override void Enter()
        {
            Debug.Log("Entered Pause State");
        }

        public override void Exit() { }

        public override void Update(float deltaTime)
        {
            // No simulation update while paused
        }

        public override void OnPointerClick(PointerEventData eventData, IInteractable target)
        {
            if (target != null)
                WindowController.ShowWindow<InspectorWindow>();
        }

        public override void OnPointerEnter(PointerEventData eventData, IInteractable target)
        {
            if (target != null) target.IsHovered = true;
        }

        public override void OnPointerExit(PointerEventData eventData, IInteractable target)
        {
            if (target != null) target.IsHovered = false;
        }

        public override void OnBeginDrag(PointerEventData eventData, IInteractable target) { }
        public override void OnDrag(PointerEventData eventData, IInteractable target) { }
        public override void OnEndDrag(PointerEventData eventData, IInteractable target) { }
    }

    public class InspectorWindow { }
}
