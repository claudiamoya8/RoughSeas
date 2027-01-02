# Decisions

Log of what we decide, with dates. Whoever implements a decision logs it here in their PR. Newest first; if a decision changes an earlier one, the newest wins.

## 2027-01-02

- **Where the pirate appears** (task T21): always in the top right corner, heading west. We measured 180 points along the edge. In this one there is almost never a ship nearby after 30 s, the pirate has the whole width of the map ahead and no island hides it. It is also the horizon that Bruno talks about.
- **The pirate waits for its place to be clear** (task T21): if there is a ship closer than 4 units, it does not appear until it moves away. That is a little more than the range of its cannon, so the player always sees it before it can sink anything.
- **One pirate for each difficulty** (task T21): `SpawnConfig` has two fields, `easyPirate` and `hardPirate`, instead of a list, so the inspector says which one is which. Until T20 creates `PirateShip_Easy` and `PirateShip_Hard`, both are `PirateShip`, which has no brain and stays where it appears.

## 2027-01-01

- **T21 in two parts:** the main menu and `GameSession` go first, because they only need the match. `PirateSpawner` goes in a second PR, once the pirate exists (T18). Until then, Easy and Hard play the same.
- **First scene of the build** (task T21): the game opens in `MainMenu`. This changes the entry of 30 December.
- **Sea behind the menu** (task T21): `MainMenu` repeats the map, the water, the camera and the light of `Game`, so when a match starts only the menu disappears. The map and the materials are shared, but if the camera or the light change in `Game`, they have to change here too.
- **`GameSession`** (task T21) is a plain C# class, not a component. It needs nothing from a scene, and this way there are never two of them after going back to the menu.
- **`TextButton`** (task T21): every button with text is a copy of this prefab, also the ones `MatchUI` already had. T29 will only have to change their look and add their sound there.
- **High scores in the menu** (task T21): their button comes with them, in T27, so there is never a button that does nothing.
- **Animations:** Rodrigo makes the ones of the ships and the pirate (T28) and Claudia the ones of the map and the menus (T29). The assignment would like the characters to be animated, and no task had it.
- **Merging:** whoever reviews a PR approves it and merges it. Before, whoever opened it did.
- **When the intro is shown** (task T35): before the first match, once each time the game is opened. Nothing is saved on the computer, so whoever opens the game always gets to know the story, and *Skip* closes it with one click. In the editor, it appears on every Play.
- **One box for the whole story** (task T35): the intro, the closing lines and the pirate's arrival use `DialogueView`, at the bottom of the screen. Its buttons only appear in the intro. The other dialogues go away by themselves, so the box never gets in the way of the mouse during a match.
- **Closing line** (task T35): `GameOverState` asks `StoryDirector` for it, as `IntroState` does with the intro. In the first design, `StoryDirector` listened to `OnMatchEnded`, but then it and `GameManager` would know each other.
- **Pirate's arrival** (task T35): its dialogue goes in the second PR of T21, with `PirateSpawner`, because until then nothing can announce the pirate.
- **New sentence in the intro** (task T35): Bruno also says "Keep them off the rocks and away from each other". Until now, the player only found out how a ship sinks after losing one. His longest line is now two, so none of them takes more than two rows.

## 2026-12-31

- **Pirate ship** (task T18): its top speed is 1.8, so it catches the slow and the normal merchant ships, but not the fast ones. At full speed it needs almost twice as much room to turn as any merchant ship, so that a ship can escape by changing course at the last moment. It never stops: its slowest speed is 0.5.
- **Bounce** (task T18): an obstacle pushes the pirate away for half a second, and during that time it does not obey its brain. It is pushed towards the way out, not simply backwards, because its stern can also hit something while it turns. `Ship` has a new method for this, `GetDrift()`, which is not in the class diagram.
- **Look of the pirate** (task T18): for now it is the sailing boat of the *Watercraft Kit*, larger and painted black. T28 keeps its final model.
- **Cannonballs** (task T19): rocks, islands, piers and the reef stop them, so a ship can hide behind a rock. The cannon does not look at what is in between, so firing at a hidden ship wastes the shot. They fly 0.2 units above the water, because the coasts and the reef are low.
- **Cannonballs that hit nothing** (task T19) fall into the sea after a second, 6 units away. That is enough to reach a fast ship that sails away from the pirate, and they do not cross the whole map and sink a ship that was far from the cannon.
- **Aiming** (task T19): the cannon moves its target forward by the time the cannonball needs to reach the place where the target is now. In our tests, that hits every ship that keeps its course. If the ship starts to turn at the moment of the shot, only the fast ones can dodge it: about half of the shots from 3 units away, and none from less than 2. These numbers will be tuned in T20, with the pirate playing on its own.

## 2026-12-30

- **First scene of the build** (task T14): until there is a main menu (T21), the game opens directly in `Game`. `MainMenu` is still empty, so it is turned off in the build list.

## 2026-12-29

- **Screens of the match** (task T13): the HUD, the pause screen and the end screen are one prefab, `MatchUI`. The match can also be started again from the pause screen.
- **Main menu buttons** (task T13): the pause and end screens already have them, but they are hidden until there is a menu to go back to (T21).
- **Size of the screens** (task T13): they grow with the height of the window, as the map does, so the HUD never covers a ship.
- **TextMesh Pro** (task T13): its font, shaders and settings are in `Assets/ThirdParty/TextMesh Pro`, as they come with Unity.
- **First ship** (task T11): it leaves 3 s after the match starts, so the player does not wait 8 s in front of an empty sea. The number is `firstShipDelay`, in `SpawnConfig`.
- **Blocked ports** (task T11): the port of each ship is chosen only among the ones that are clear. If they are all blocked, the ship waits until one is clear.
- **End of the match** (task T12): the sea stops as soon as the match is won or lost, so nothing else can happen behind the end screen.
- **Last delivery and last sinking at the same time** (task T12): the first one to happen decides the match, and the scoreboard ignores everything after it. When two ships crash with two already sunk, the match ends with 3 sunk, not 4.
- **Map** (task T06): the islands, the rocks and the reef are a single prefab, `Map`, so the `Training` scene can repeat it. The water and the camera are in the `Game` scene. For now everything is made of basic shapes.
- **Map sizes:** the sea measures 32 × 19 units. The three straits are about 1.3 units wide: any ship has at least 0.3 units free on each side, and two ships side by side would touch or almost touch. A ship that leaves a port in a straight line has at least 5 s of free sea, whatever its type.
- **Colour of an island:** it is chosen only in `Island`, which paints itself and passes the colour on to its ports with `Port.SetColor`. That way an island and its ports always match.
- **Camera:** at (0, 30, −15.5), looking down 64°, with a field of view of 40°. The whole reef is visible on 16:9 and 16:10 screens.
- **Merchant ships have no flag** (task T07): each one is painted in the colour of its destination island, because a flag is hard to see from the camera.
- **Ship models** (task T07): a cargo ship, a sailing boat and a speedboat from Kenney's *Watercraft Kit* (CC0), in `Assets/ThirdParty/Kenney/WatercraftKit`. The ships use them from the start, so T28 no longer includes them.
- **`Sandbox_Rodrigo`** (task T07) repeats the map, the water and the camera of `Game`, so the ships can be tested on the real map without touching that scene. It also has the `ShipFactory` and the `SpawnScheduler`: *Begin*, in the menu of the `SpawnScheduler`, makes ships leave the ports.
- **Following a route** (task T08): the ship follows the line while the player is still drawing it, not from the moment the button is released. That way it does not sail away from the start of the line.
- **Drawing with the time stopped** (task T08): when `Time.timeScale` is 0, on the pause and end screens, the mouse does not draw. If the match is paused halfway through a line, the route stays as it is.
- **`RouteDrawer`** (task T08) is a prefab with everything set except the camera, which each scene gives it. It selects the closest ship within 1 unit of the cursor, so there is no need to click exactly on it.
- **Start of a route** (task T09): a route starts at the point where the mouse is pressed, not at the ship, which keeps sailing in the meantime. Before, pressing a little behind a ship and dragging forward made it turn around to reach the first point. This changes the entry of 28 December.
- **`CollisionWarning`** (task T10) closes the dependency left open on 28 December. The warning time is a field of this component, in the `MerchantShip` prefab, and leaves `MatchConfig`. The component works on its own, so `MerchantShip` does not have the `warning` field of the class diagram.
- **The warning is a red ring** around the ship (task T10), because painting the ship red would not be noticed on the red ones.
- **A merchant ship that sinks leaves an explosion** (task T10). `SinkEffect`, a component of the `MerchantShip` prefab, listens to `OnSunk` and creates the `Explosion` prefab. It is made with Unity's particles, without downloaded assets, and it ignores `Time.timeScale`, so it does not stay frozen when the match ends with that ship. T28 keeps the effects of the pirate and the cannonballs.
- **Look of the map** (task T29): the islands have a beach, grass, a village, trees and a lighthouse. The roofs, the lighthouse, the cargo, the buoys and the arrival port take the colour of the island. The edge of the map is a reef with sandbanks, palm trees, rocks and coral, and the sea gets darker outside it. The rocks, the piers, the containers, the buoys and the rowing boats come from Kenney's *Watercraft Kit*, like the ships; the rest are simple shapes made for the game, because the kit has nothing similar. This replaces the basic shapes of T06 and changes the entry of 18 November about art.
- **Rocks** (task T29): each rock collides with its own outline instead of a box, so a ship does not sink by touching an empty corner. The straits keep their width.
- **Sea** (task T29): it has its own shader, `Rough Seas/Water`, with small waves and the shadows of the islands and the ships.

## 2026-12-28

- **Story:** the game tells a short story. A storm has cut the islands off, the player is Nora, the new harbour pilot, and the pirate is Captain Morrow, who had that job before her. The texts are in [The game](01-game.md#story) and the classes in the [technical design](02-technical-design.md). It is task T35, in version 0.2.
- **Schedule:** the dates in `Docs/03-plan.md` are now the latest ones for each version, not the planned ones. Each task starts as soon as the tasks it depends on are merged. The priority order now includes the story.
- **Training deadline:** the night of 7 January. If the model does not play better than the state machine by then, we deliver the state machine.
- **Unity:** 6000.6.7f1 instead of 6000.6.8f1. It is the version used in class, and the teacher allows it.
- **Pipeline package:** the project does not include `com.unity.pipeline`. Whoever uses it adds it on their own computer and removes it before committing. This changes the entry of 11 November.
- **ML-Agents works with our Unity version** (task T04). In a separate project, we trained a small boat to reach a target. Its inputs and outputs have the same format as the pirate's: 20 observations, a ray sensor and three discrete branches. After 120,000 steps, the trained boat reached its target in 1,649 of 1,654 attempts inside Unity. Steering at random, it did so in 30 of 532. The task was much simpler than the pirate's: only 3 observations had real values and the sea was empty. It shows that the tools work, not that the pirate will learn.
  - **Unity:** `com.unity.ml-agents` 4.2.0, which brings `com.unity.ai.inference` 2.6.1.
  - **Python:** 3.10.12, with `mlagents` 1.1.0, `torch` 2.8.0 and `setuptools` 80.9.0. Newer versions fail: `torch` from 2.9 breaks the model export, and `setuptools` from 82 breaks `mlagents`. These commands, run at the repository root, install the right ones:

    ```powershell
    uv venv --python 3.10.12 Training\.venv
    uv pip install --python Training\.venv --exclude-newer 2025-09-01 torch==2.8.0 mlagents==1.1.0
    ```

  - **Adding the package (T24):** Unity adds two symbols to `ProjectSettings.asset`, `SENTIS_ANALYTICS_ENABLED` and `APP_UI_EDITOR_ONLY`. The first one depends on the analytics setting of each computer, so commit them with the package and discard later changes to that line.
  - **Training (T25):** start the trainer first and press Play when it says it is listening. Do not edit scripts meanwhile, because recompiling cuts the connection. The more boats in the scene, the faster it trains: on a laptop without a dedicated graphics card, a simpler boat ran at about 1,250 steps per second with 36 copies and 3,100 with 144.
- **Issues are optional:** we open one only when it helps. Branches carry the task code (`feature/t08-route-drawing`), and the user story and acceptance criteria go in the PR description.
- **Merged branches stay on GitHub**, so each person's work can still be seen. A merged branch is never used again.
- **`SpawnConfig`** closes the dependency left open on 5 December. It is a ScriptableObject in `Spawning` with the spawn rate, the pirate arrival and the pirate prefab for each difficulty, which leave `MatchConfig`. It adds `intervalDropPeriod`, because no field said how often the interval drops.
- **Task T05** also creates the skeletons of `Port`, `PortKind` and `Hazard`, which are Claudia's once it is merged. It no longer includes `ShipFactory` or `MatchConfig`: Claudia programs them in T11 and T12.
- **`IslandPalette`** (`Common`) is a new ScriptableObject with the material for each island colour. Ships, routes and islands each have their own asset, so no other class needs to know which material goes with each island.
- **`Ships` physics layer** (number 6): every ship is in it, the pirate included, so ports and the mouse only look for ships.
- **`Route`** is created with the position of the ship, and its points are added one by one with `AddPoint`. The starting position lets it know when the ship has gone past the first point.
- **Task T11** depends on T05 instead of T07: the contracts are enough to program the factory. Testing it with the real ships needs T07.
- **Class diagram:** it stays as it was delivered. For `SpawnConfig` and the story classes, the reference is `Docs/02-technical-design.md`.
- **Open:** `CollisionWarning` (`Ships`, level 2) reads the warning time from `MatchConfig` (`Core`, level 5), another upward dependency. Rodrigo fixes it in task T10.

## 2026-12-05

- **Deliverable 1:** the date moved from 3 to 5 December. It contains the project description and the [class diagram](deliverable-1/class-diagram.drawio), drawn with draw.io in three pages: *Match and UI*, *Ships and spawning* and *Pirate and AI*.
- **Class diagram notation:**
  - C# events appear as public attributes with the «event» stereotype;
  - Unity base classes (`MonoBehaviour`, `ScriptableObject`) and Unity types such as `Transform` or `Vector3` are left out;
  - static members are underlined and abstract ones are in italics;
  - a class drawn on another page appears as a grey dashed box with only its name;
  - yellow notes point out where each design pattern is.
- **Details settled while drawing the diagram.** The diagram is the reference for signatures; where it differs from `02-technical-design.md`, the diagram wins.
  - `GameManager` creates its states (composition); each `GameState` receives the `GameManager` in its constructor (aggregation).
  - `MerchantShip` composes its `RouteView` and `CollisionWarning` and aggregates its `ShipType`; `Setup(type, destination)` applies them.
  - `IRouteFollower` exposes `GetPosition()`, `GetRouteColor()` and `SetRoute(route)`.
  - `HighScoreEntry` is a struct for each high score; `HighScoreStorage` has `Load()` and `Save(table)`.
  - `MatchStats.BuildResult(won)` builds the `MatchResult` with `ScoreCalculator`.
  - `PirateShip.SetBrain(brain)` receives its `IPirateController`.
  - `Cannonball.OnResolved` tells the `Cannon` whether it hit; the `Cannon` then raises `OnShotResolved`.
  - `StateMachinePirateController.FindNearestTarget()` returns a `Transform`, because the states only need to know where the target is.
  - `PirateAgent.OnEpisodeStarted` lets `TrainingArea` reset the episode without the `AI` module knowing `Training`.
- **Open: an upward dependency to fix before programming `Spawning`.** `SpawnScheduler` and `PirateSpawner` (`Spawning`, level 4) read `MatchConfig` (`Core`, level 5). The likely fix is to move those values to a ScriptableObject in `Spawning`. It is decided in task T05 or T11.
- **Public repository:** we only use assets whose licence allows them to be redistributed (Kenney, CC0). No Unity Asset Store assets.
- **Schedule:** no project work from 6 to 21 December. Work starts again on 22 December with the rest of Phase 0, and the versions overlap until deliverable 2. If time runs short, the priority order in `Docs/03-plan.md` applies.

## 2026-11-18

- **Repository:** [claudiamoya8/RoughSeas](https://github.com/claudiamoya8/RoughSeas), owned by Claudia, with Rodrigo as a collaborator. The documentation goes in through the first PR (task T02) and replaces the initial brief.
- **Name:** the game is called **Rough Seas** (*Mar Revuelto*). `RoughSeas` is used in code and folders:
  - Unity project in `RoughSeas/`;
  - namespace `RoughSeas.<Module>`;
  - deliverable zips `…_RoughSeas_26_27`.
- **Language:** everything in the repository is in English: code, comments, assets, scenes, documentation, commit messages, branch names, issues and pull requests.
- **Folders:**
  - documentation in `Docs/`;
  - course material in `CourseMaterial/`, which is never uploaded;
  - ML-Agents configuration in `Training/`, at the repository root.
- **No UML for now:** deliverable 1 requires it, so it stays in the plan as task T16.
- **Modular design in layers:**
  - dependencies only go downwards; upward communication uses events;
  - modules and classes are described in `Docs/02-technical-design.md`;
  - our own assets go in `Assets/_Project/`.
- **Design patterns:**
  - main ones: **State** (match flow and the pirate's brain) and **Observer** with C# events, as stressed in class;
  - also: Strategy (pirate brain), Factory (ships), Flyweight (type ScriptableObjects), Command (Input Actions), a single Singleton (`GameSession`), Adapter (ML-Agents agent) and Object Pool;
  - we do not use Bridge, Decorator or Facade.
- **Art:** we do not make our own art. First basic shapes; then existing free assets (Kenney, CC0; or free Unity Asset Store assets, keeping the repository private).
- **From simple to complex:** versions 0.1, 0.2, 0.3 and 1.0, split into playable milestones (A to H). Tasks have codes (T01–T34) in `Docs/03-plan.md`.
- **Ownership by module:**
  - Rodrigo: `Routes`, `Ships`, `Pirates` and `AI`;
  - Claudia: `World`, `Spawning`, `Core`, `UI` and `Training`;
  - each of us only changes our own modules and scenes.
- **Restart:** playing again reloads the `Game` scene.
- **Issues:** use the task card from class (user story, acceptance criteria and *Definition of Done*).
- **Open** (the "For now" column in `Docs/01-game.md` applies):
  - whether a crash between merchant ships counts as 2 sunk or 1;
  - whether we write tests;
  - hours per week and exam weeks.

## 2026-11-11

- **Unity:** 6000.6.8f1 with the Universal 3D template (URP).
- **Editor automation:** the official Unity CLI (`unity`) with the Pipeline package (`com.unity.pipeline`, pinned to 1.0.0-pre.1). Usage data collection turned off.
- **Workflow:** issue → branch → PR → approval by the other person → "Squash and merge". No signatures in commits. Changes requested in a review go in a new commit whose message says what changes.
- **Development in versions:** first a simple version with basic shapes, then it gets improved, especially the visuals.
- **Pirate cannon:** it only fires when a merchant ship is very close. It aims on its own at the nearest one within range, predicting where it will be if it keeps going straight. Starting range: 3 units (6 in the initial brief).
- **Levels:** later, a few of them (not endless), for example with more pirates or more islands. We start with one, but the match data lives in ScriptableObjects so adding levels does not require rewriting code.
- **Team:** we both work on Windows.
