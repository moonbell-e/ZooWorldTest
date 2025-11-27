# ZooWorldTest

This is an animal simulation project created as a Unity Developer's Test Assessment.

## Getting Started

I recommend studying the code from the **EntryPoint** script and moving on through function calls.

**Recommended game resolution:** 1920x1080  
**Unity editor version used:** 2022.3.62f2

## Architectural Solutions

- **Dependency Injection with Zenject** - clean separation of concerns and easy testing through DI container.
- **State Machine Pattern** - animal behavior is controlled through states (Idle, Moving, Eating, Dead) for flexible and maintainable logic.
- **Strategy Pattern for Movement** - different movement strategies (Linear, etc.) can be easily swapped and extended.
- **Object Pooling** - efficient memory management for spawning and despawning animals.
- **Event-Driven Architecture** - decoupled communication between systems through EventBus (AnimalDiedEvent, AnimalEatenEvent).
- **Separation of Data and Presentation** - animal data (ScriptableObjects) separated from visual representation and logic.
- **Config-driven Design** - game parameters stored in ScriptableObject configs (GameConfig, StateConfig, CollisionConfig, UIConfig) for easy balancing.

## Project Structure

- **Animals** - animal controllers, behaviors (movement, collision, states), and visual components.
- **Infrastructure** - core systems (EntryPoint, GameController, Services, Installers).
- **Spawning** - spawn scheduling and positioning strategies.
- **UI** - presenters and views for game statistics and visual feedback.
- **Data** - ScriptableObject configs for animals and game systems.

## Packages Used

- **Zenject** - dependency injection framework
- **DOTween** - animation and tweening
- **TextMeshPro** - advanced text rendering

---

**Please enjoy!**
