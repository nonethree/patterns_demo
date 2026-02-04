# Unity Architecture Patterns Demo

A collection of architectural patterns and best practices for Unity projects.

## Tech Stack

- **Zenject** — Dependency Injection
- **UniRx** — Reactive Extensions for Unity
- **C# 9+**

## Project Structure

```
Assets/Scripts/Patterns/
├── DependencyInjection/    # Zenject configuration
├── ReactiveExtensions/     # UniRx reactive models
├── Command/                # Command pattern + Undo/Redo
├── StateMachine/           # State Machine with event routing
├── Inventory/              # Generic Reactive Inventory
├── Factory/                # Factory patterns with DI
└── Services/               # Service layer
```

---

## Patterns Overview

### 1. Dependency Injection (Zenject)

**GameInstaller.cs** — Central DI configuration demonstrating:
- ScriptableObject config binding
- Factory registration with `BindIFactory`
- Memory pools for frequently instantiated objects
- Signal Bus for decoupled event communication

**Signals.cs** — Typed signals with generic base classes for pub/sub messaging.

---

### 2. Reactive Extensions (UniRx)

**ObservableEntity.cs** — Reactive model with:
- `ReactiveProperty<T>` for automatic change notifications
- `ReactiveCollection<T>` for observable lists
- Subscription management with `CompositeDisposable`

**GameStateModel.cs** — Central state container with merged observable streams using `ObserveAdd`, `ObserveRemove`, and `Merge`.

---

### 3. Command Pattern

**ICommand.cs** — Command interface with `Execute()` and `Restore()` for undo support.

**CommandHistory.cs** — History manager with:
- `DropoutStack` (capacity-limited stack)
- Full undo/redo functionality

**EntityCommands.cs** — Concrete commands that save state before modification for rollback.

---

### 4. State Machine

**BaseGameState.cs** — Abstract state with `Enter()`, `Exit()`, and UI event handlers.

**EditState.cs / PlayState.cs** — Concrete states with mode-specific behavior.

**GameViewController.cs** — Controller that:
- Routes pointer events to the current state
- Integrates with Signal Bus for state transitions
- Updates via `Observable.EveryUpdate()`

---

### 5. Generic Inventory

**AbstractInventory.cs** — Reusable reactive container with:
- Generic type constraints (`IModel`, `IUpdatable<TState>`)
- Factory-based model creation
- Observable streams for add/remove/change events
- CRUD operations with ID-based lookup

---

### 6. Factory Pattern

**ViewFactory.cs** — Creates views from models with DI injection.

**WindowFactory.cs** — Runtime window instantiation by type with prefab lookup.

---

### 7. Services

**GameStateService.cs** — Service with Zenject lifecycle (`IInitializable`, `IDisposable`) and Signal Bus subscriptions.

**CommandHistoryService.cs** — Connects undo/redo signals to command history.

---

## Architecture Principles

- **Separation of Concerns** — Model / View / Controller / Service layers
- **Dependency Inversion** — Dependencies via interfaces and DI
- **Single Responsibility** — Each class has one purpose
- **Open/Closed** — Extension through inheritance and composition
- **Reactive Programming** — Data as event streams
