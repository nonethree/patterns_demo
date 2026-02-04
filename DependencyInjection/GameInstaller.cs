using UnityEngine;
using Zenject;

namespace Patterns.DependencyInjection
{
    /// <summary>
    /// Main installer demonstrating Zenject DI configuration.
    /// Shows various binding techniques: instances, factories, memory pools, signals.
    /// </summary>
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private UIConfig uiConfig;

        public override void InstallBindings()
        {
            // Bind ScriptableObject configs as instances
            Container.BindInterfacesAndSelfTo<GameConfig>().FromInstance(gameConfig);
            Container.BindInterfacesAndSelfTo<UIConfig>().FromInstance(uiConfig);

            InstallFactories();
            InstallInventories();
            InstallControllers();
            InstallServices();
            InstallSignals();

            // Bind singleton models
            Container.BindInterfacesAndSelfTo<GameStateModel>().AsSingle().NonLazy();
        }

        private void InstallFactories()
        {
            // Factory binding: State -> Observable Model
            Container.BindIFactory<EntityState, ObservableEntity>()
                .FromFactory<ObservableEntity.Factory>();

            // Factory binding: Observable Model -> View
            Container.BindIFactory<ObservableEntity, EntityView>()
                .FromFactory<EntityView.Factory>();

            // State factory for State Machine
            Container.BindIFactory<GameViewState, BaseGameState>()
                .FromFactory<BaseGameState.Factory>();

            // Memory pool for frequently spawned UI elements
            Container.BindMemoryPool<ItemPanel, ItemPanel.Pool>()
                .WithInitialSize(10)
                .FromComponentInNewPrefabResource("Prefabs/UI/ItemPanel");
        }

        private void InstallInventories()
        {
            // Reactive inventories as singletons
            Container.BindInterfacesAndSelfTo<EntityInventory>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<ItemInventory>().AsSingle().NonLazy();
        }

        private void InstallControllers()
        {
            Container.BindInterfacesAndSelfTo<CommandHistory>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<GameViewController>().AsSingle().NonLazy();
        }

        private void InstallServices()
        {
            Container.BindInterfacesAndSelfTo<CommandHistoryService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<GameStateService>().AsSingle().NonLazy();
        }

        private void InstallSignals()
        {
            SignalBusInstaller.Install(Container);

            // Declare all game signals
            Container.DeclareSignal<PlaySignal>();
            Container.DeclareSignal<PauseSignal>();
            Container.DeclareSignal<StopSignal>();
            Container.DeclareSignal<UndoSignal>();
            Container.DeclareSignal<RedoSignal>();
            Container.DeclareSignal<ChangeStateSignal>();
        }
    }
}
