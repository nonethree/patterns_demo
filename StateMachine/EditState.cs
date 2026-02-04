using UnityEngine;
using UnityEngine.EventSystems;

namespace Patterns.StateMachine
{
    /// <summary>
    /// Edit state - handles entity creation, selection, drag operations.
    /// Demonstrates complex state with multiple interaction modes.
    /// </summary>
    public class EditState : BaseGameState
    {
        private readonly ICommandHistory commandHistory;

        private IInteractable currentDragTarget;
        private Vector2 dragStartPosition;
        private bool isDragging;

        public EditState(
            IWindowController windowController,
            CameraController cameraController,
            ICommandHistory commandHistory)
            : base(windowController, cameraController)
        {
            this.commandHistory = commandHistory;
            ID = GameViewState.Edit;
        }

        public override void Enter()
        {
            Debug.Log("Entered Edit State");
            // Enable edit UI, disable play UI
        }

        public override void Exit()
        {
            // Cleanup - deselect all, hide windows
            WindowController.HideAll();
            currentDragTarget = null;
            isDragging = false;
        }

        public override void Update(float deltaTime)
        {
            // Handle keyboard shortcuts, etc.
        }

        public override void OnPointerClick(PointerEventData eventData, IInteractable target)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            if (target == null)
            {
                // Click on background - create new entity or deselect
                DeselectAll();
                return;
            }

            // Toggle selection
            target.IsSelected = !target.IsSelected;

            if (target.IsSelected)
            {
                // Show properties window for selected object
                WindowController.ShowWindow<PropertiesWindow>();
            }
        }

        public override void OnPointerEnter(PointerEventData eventData, IInteractable target)
        {
            if (target != null && !isDragging)
                target.IsHovered = true;
        }

        public override void OnPointerExit(PointerEventData eventData, IInteractable target)
        {
            if (target != null)
                target.IsHovered = false;
        }

        public override void OnBeginDrag(PointerEventData eventData, IInteractable target)
        {
            if (target == null) return;

            isDragging = true;
            currentDragTarget = target;
            dragStartPosition = ScreenToWorldPosition(eventData);
        }

        public override void OnDrag(PointerEventData eventData, IInteractable target)
        {
            if (!isDragging || currentDragTarget == null) return;

            var currentPosition = ScreenToWorldPosition(eventData);
            // Update visual position during drag
        }

        public override void OnEndDrag(PointerEventData eventData, IInteractable target)
        {
            if (!isDragging) return;

            var endPosition = ScreenToWorldPosition(eventData);

            // Create move command for undo support
            // commandHistory.Add(new MoveCommand(currentDragTarget, dragStartPosition, endPosition));

            isDragging = false;
            currentDragTarget = null;
        }

        private void DeselectAll()
        {
            // Deselect all interactables
            WindowController.HideAll();
        }
    }

    // Placeholder for window type
    public class PropertiesWindow { }
}
