using UnityEngine.EventSystems;

namespace Patterns.StateMachine
{
    /// <summary>
    /// State identifier enum for the view state machine.
    /// </summary>
    public enum GameViewState
    {
        Edit,
        Play,
        Pause
    }

    /// <summary>
    /// Interface for view states that handle UI events.
    /// </summary>
    public interface IViewState
    {
        GameViewState ID { get; }

        void Enter();
        void Exit();
        void Update(float deltaTime);

        // UI event handlers delegated to current state
        void OnPointerClick(PointerEventData eventData, IInteractable target);
        void OnPointerEnter(PointerEventData eventData, IInteractable target);
        void OnPointerExit(PointerEventData eventData, IInteractable target);
        void OnBeginDrag(PointerEventData eventData, IInteractable target);
        void OnDrag(PointerEventData eventData, IInteractable target);
        void OnEndDrag(PointerEventData eventData, IInteractable target);
    }

    /// <summary>
    /// Marker interface for interactable objects.
    /// </summary>
    public interface IInteractable
    {
        bool IsSelected { get; set; }
        bool IsHovered { get; set; }
    }
}
