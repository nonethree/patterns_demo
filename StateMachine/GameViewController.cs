using UniRx;
using UnityEngine.EventSystems;
using Zenject;
using Patterns.DependencyInjection;

namespace Patterns.StateMachine
{
    /// <summary>
    /// Controls view state machine and routes UI events to current state.
    /// Demonstrates state machine + signal bus integration.
    /// </summary>
    public class GameViewController
    {
        private readonly StateMachine<GameViewState> stateMachine;

        public GameViewController(
            SignalBus signalBus,
            IFactory<GameViewState, BaseGameState> stateFactory)
        {
            // Initialize state machine with all possible states
            stateMachine = new StateMachine<GameViewState>(
                new IState<GameViewState>[]
                {
                    stateFactory.Create(GameViewState.Edit),
                    stateFactory.Create(GameViewState.Play),
                    stateFactory.Create(GameViewState.Pause)
                },
                initialState: GameViewState.Edit);

            // Update state machine every frame
            Observable.EveryUpdate()
                .Subscribe(_ => stateMachine.Update(UnityEngine.Time.deltaTime));

            // Listen for state change signals
            signalBus.Subscribe<ChangeStateSignal>(signal =>
                ChangeState(signal.Param));
        }

        private void ChangeState(GameViewState newState)
        {
            stateMachine.ChangeState(newState);
        }

        // Route UI events to current state
        public void OnPointerClick(PointerEventData eventData, IInteractable target)
        {
            if (stateMachine.CurrentState is IViewState viewState)
                viewState.OnPointerClick(eventData, target);
        }

        public void OnPointerEnter(PointerEventData eventData, IInteractable target)
        {
            if (stateMachine.CurrentState is IViewState viewState)
                viewState.OnPointerEnter(eventData, target);
        }

        public void OnPointerExit(PointerEventData eventData, IInteractable target)
        {
            if (stateMachine.CurrentState is IViewState viewState)
                viewState.OnPointerExit(eventData, target);
        }

        public void OnBeginDrag(PointerEventData eventData, IInteractable target)
        {
            if (stateMachine.CurrentState is IViewState viewState)
                viewState.OnBeginDrag(eventData, target);
        }

        public void OnDrag(PointerEventData eventData, IInteractable target)
        {
            if (stateMachine.CurrentState is IViewState viewState)
                viewState.OnDrag(eventData, target);
        }

        public void OnEndDrag(PointerEventData eventData, IInteractable target)
        {
            if (stateMachine.CurrentState is IViewState viewState)
                viewState.OnEndDrag(eventData, target);
        }
    }

    // Minimal state machine interface for demo
    public interface IState<TStateId>
    {
        TStateId ID { get; }
        void Enter();
        void Exit();
        void Update(float deltaTime);
    }

    public class StateMachine<TStateId>
    {
        private readonly IState<TStateId>[] states;
        public IState<TStateId> CurrentState { get; private set; }

        public StateMachine(IState<TStateId>[] states, TStateId initialState)
        {
            this.states = states;
            foreach (var state in states)
            {
                if (state.ID.Equals(initialState))
                {
                    CurrentState = state;
                    CurrentState.Enter();
                    break;
                }
            }
        }

        public void ChangeState(TStateId newStateId)
        {
            CurrentState?.Exit();

            foreach (var state in states)
            {
                if (state.ID.Equals(newStateId))
                {
                    CurrentState = state;
                    CurrentState.Enter();
                    return;
                }
            }
        }

        public void Update(float deltaTime)
        {
            CurrentState?.Update(deltaTime);
        }
    }
}
