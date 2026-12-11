<p align="center">
<img width="600" height="600" alt="game screenshot" src="https://github.com/user-attachments/assets/950c1937-f3a5-4240-9751-debce5c72f3f" />
</p>

<h1 align="center">Shotgun Sheep</h1>

Shotgun Sheep is an arcade style highscore game where you use the knockback of your weapon to climb a procedurally generated level.
Unlock new weapons, defeat enemies, and avoid obsticles.

Play at https://cs2103-hosting.vercel.app/

### Controls:

A+D to move, LMouse to shoot.
LStick to move, RStick to aim, X or RT to shoot.


### Requirements:

#### Classes (at least one of each)

  Class inheritance
  - enemies inherit from an abstract enemy class.
  
  Abstract classes
  - enemies inherit from an abstract enemy class.
  
  Interfaces
  - SettingsProvider is an interface for individual settings options
  
  Inner classes
  - Cloud as an inner class of CloudManager
  - StateNode as an inner class of StateMachine
  
  Method overloading
  - an overloaded initialize for weapons if not used by a player
  
  Method overriding
  - overridden onStateTransition in Eyeball enemy for projectile fireing

#### Data structures (at least one of each)

  ArrayList or LinkedList
  - the level generator uses C# List<T> for spawned objects, List being the modern version of ArrayList in C# 
  
  Stack or queue, implemented MANUALLY
  - queue of weapons to spawn next in the level generator
  
  Hash map
  - hashmap of states by name in StateMachine
  
  Graph or binary tree (such a BST or heap), again implemented MANUALLY
  - statemachine uses a graph of StateNodes to transition and manage state

A generic type
- SettingsProvider uses generic types because the return type of the setting may change

An iterator
- Projectile pool uses an iterator for 

An anonymous class or lambda expression
- Lambdas for state transitions between state machine states

A GUI of some nature
- Multiple menus and buttons

An example of event-driven programming
- DamageComponent uses events for taking damage and calls subscribed events

A JUnit testing suite for your non-GUI methods
- FunctionTests contains basic tests for StateMachine, DamageComponent, and util functionality

### Challenges:

  Consistent communication between the group was a struggle.
  Working consistently with a far out deadline.
  Consistent naming conventions across teamates
  Interpreting and modifying others code

### Contributions:

#### Finn Lajoie:

- StateMachine
- Enemy implementation
- Damage system
- Unit tests
- HUD
- CloudManager and paralax
- artwork

#### Steven O'Mahony:

- Level generation
- Reusable weapon using scriptable objects
- Projectile implementation
- Screen wraping implementation

#### Vlad Pashukov:

- GUI:
  - main menu
  - settings
  - respawn screen
- SFX and music implementation
- Player controller
- Multi-scene framework

### AI usage:

- temporary score HUD which was later replaced completly

### Technologies used:

- Unity6
- C#
- Visual Studio Code
- LibreSprite
- Audacity
- GIMP

### External assets:

- Audio assets from pixabay
- Score font m3x6 by Daniel Lissen

### Submission notes
- To make grading easier we only included the C# files in the zip file.
- If you want to play the project use the web build linked at the top.
- If you wish to see all the project files, we have made the github repo public at https://github.com/sirgladshoes/CS2103-Final-Project
