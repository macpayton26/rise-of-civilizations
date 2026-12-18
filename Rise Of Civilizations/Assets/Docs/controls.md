# Rise of Civilizations — Current Control Scheme

**Release:** 3 — Controls Redesign  
**Last Updated:** November 13, 2026  
**Status:** Initial code audit complete; scene verification pending

## Purpose

This document inventories the current controls implemented in *Rise of Civilizations* before redesigning the game's input and interaction systems.

The goal is to identify all existing player inputs, their associated behaviors, the contexts in which they operate, and any inconsistencies or undesirable interactions.

This document describes the **current implementation**, not the intended future control scheme.

## 1. Input Bindings

Source: `Assets/Features/Input/GameControls.inputactions`

| Input | Input Action | Function |
|---|---|---|
| Left mouse button | `MouseClick` | Interact with map |
| Mouse position | `MousePosition` | Track cursor position |
| Right mouse button | `MoveCameraMouse` | Camera panning and centering |
| Mouse scroll wheel | `ScrollZoom` | Camera zoom |
| W / A / S / D | `MoveCameraWASD` | Camera movement |
| - / = | `KeyZoom` | Keyboard zoom |
| G | `Show/HIdeGridBorders` | Toggle grid visibility |
| Escape | `exitEsc` | Exit gameplay scene |

These are configured input bindings. Their assignments to active scene components still require verification.

The project also contains `Assets/Settings/InputSystem_Actions.inputactions`, which provides additional actions and bindings. Its use in the actual game has not been confirmed.

## 2. Unit Selection and Actions

Source: `Assets/Features/Managers/TileSelectionManager.cs`

The game currently supports two interaction modes:

- **Movement Mode:** Default mode; valid movement destinations are highlighted yellow.
- **Attack Mode:** Attackable tiles are highlighted red.

The currently selected unit determines which movement or attack options are available. Both highlight types are not displayed simultaneously.

### 2.1 Movement Mode

| Input | Context | Result |
|---|---|---|
| Single left-click friendly unit | No unit selected | Select unit and display movement range |
| Single left-click friendly unit | Another unit selected | Switch selection to clicked unit |
| Single left-click reachable tile | Unit selected | Attempt movement |
| Single left-click unreachable tile | Unit selected | Deselect unit |
| Single left-click friendly starter building | Movement Mode | Open Unit Catalog |
| Double left-click selected unit | Unit selected | Switch to Attack Mode |
| Double left-click another friendly unit | Unit selected | Select clicked unit; remain in Movement Mode |
| Double left-click tile without a unit | Any selection state | Deselect unit |

### 2.2 Attack Mode

| Input | Context | Result |
|---|---|---|
| Single left-click another unit | Unit selected | Attempt attack |
| Single left-click building | Unit selected | Attempt attack against building |
| Single left-click resource point of interest | Unit selected | Attempt resource capture |
| Single left-click selected unit | Attack Mode | No action |
| Single left-click empty terrain | Attack Mode | Deselect unit |
| Double left-click selected unit | Attack Mode | Switch to Movement Mode |
| Double left-click another friendly unit | Attack Mode | Select clicked unit; reset to Movement Mode |
| Double left-click tile without a unit | Attack Mode | Deselect unit |

**Note:** The selection manager initiates attacks, but attack validity is determined by the combat implementation. An attack attempt does not necessarily succeed.

### 2.3 Double-Click Detection

The current implementation manually detects double-clicks using the following conditions:

- Two clicks must occur on the same grid cell.
- Both clicks must occur within 0.3 seconds.
- Single-click processing is delayed by 0.3 seconds to distinguish single clicks from double-clicks.
- A recognized double-click cancels the pending single-click action.

The game currently implements this logic in `TileSelectionManager`, rather than using the Unity Input System's `MultiTap` interaction.

### 2.4 Selection State

- Selecting a unit enables its active-selection indicator.
- Selecting a different unit clears the previous selection.
- Deselecting clears both movement and attack highlights.
- Deselecting resets the interaction mode to Movement.
- Changing the active player clears the selected unit.
- After movement, the movement range is recalculated if movement points remain.
- If a selected unit runs out of movement points after moving, it is deselected.
- Clicking outside the tilemap does not change the selection.

## 3. Camera Controls

Source: `Assets/Features/Input/Camera/CameraController.cs`

| Input | Result |
|---|---|
| W | Move camera upward |
| A | Move camera left |
| S | Move camera downward |
| D | Move camera right |
| Right-click and drag | Pan camera |
| Double right-click | Smoothly center camera on clicked grid cell |
| Scroll wheel up | Zoom in |
| Scroll wheel down | Zoom out |
| = | Zoom in |
| - | Zoom out |

### Additional Behavior

- Double right-click uses a configurable timing threshold, defaulting to 0.3 seconds.
- Camera centering transitions smoothly rather than instantaneously.
- Manual camera movement interrupts automatic centering.
- Camera movement is constrained to calculated map bounds once initialized.
- Zoom is constrained between configured minimum and maximum values.

## 4. Grid Controls

Source: `Assets/Features/Grid/GridControllers/GridLinesController.cs`

| Input | Result |
|---|---|
| G (configured binding) | Toggle grid-line visibility |

Grid visibility is controlled by changing the grid shader's line thickness.

The controller also supports changing grid-line thickness and color programmatically, but these are not currently identified as direct player controls.

**Verification pending:** Confirm that the G binding is connected to `GridLinesController.ToggleGrid()` in the active gameplay scene.

## 5. Unit Catalog Controls

Sources:

- `Assets/Features/UI/UnitCatalog/UnitCatalogUI.cs`
- `Assets/Features/UI/Scene Buttons/ButtonBehavior.cs`

A player can open the unit catalog by clicking a friendly starter building while in Movement Mode.

### Catalog Buttons

| UI Control | Result |
|---|---|
| Add Archer | Attempt to purchase and spawn an Archer |
| Add Swordsman | Attempt to purchase and spawn a Swordsman |
| Add Cavalry | Attempt to purchase and spawn a Cavalry |
| Remove Archer | Attempt to remove an Archer and refund resources |
| Remove Swordsman | Attempt to remove a Swordsman and refund resources |
| Remove Cavalry | Attempt to remove a Cavalry and refund resources |
| Close / Exit | Close the unit catalog |

### Additional Behavior

- The catalog is associated with the selected starter building's owner.
- Unit spawning requires a valid adjacent tile.
- The implementation searches the four cardinal directions for a valid spawning location.
- Purchases depend on available resources and successful unit placement.
- Removing units uses the player's unit-removal logic.
- Unit counts and relevant UI information are refreshed after successful changes.

**Verification pending:** Confirm that all catalog buttons are connected to the expected callbacks in the scene or prefab.

## 6. Player Switching — Temporary Demonstration Control

Source: `Assets/Features/UI/ChangePlayer.cs`

**Status: Demo-only / Temporary**

The team is developing a proper turn-state manager. The current player-switching implementation exists to demonstrate player-specific unit selection and ownership constraints.

| UI Action | Result |
|---|---|
| Cycle to Next Player | Switch to the next registered player |
| Switch to Specific Player | Switch to the specified player ID |

### Additional Behavior

Switching players:

- Updates which player is active.
- Updates the current player ID in `TileSelectionManager`.
- Clears the currently selected unit.
- Updates the player information panel.
- Resets movement points for units owned by the newly active player.

This mechanism is not considered the intended final turn-management interface.

## 7. Scene Navigation and Application Controls

Sources:

- `Assets/Features/Input/Exit/MapGridInputHandler.cs`
- `Assets/Features/UI/Scene Buttons/ButtonBehavior.cs`
- `Assets/Features/UI/Scene Buttons/Button.cs`

| Input / Control | Result |
|---|---|
| Escape during gameplay | Load configured closing scene (default `ClosingScene`) |
| Close Application button | Call `Application.Quit()` |
| Play button handler | Invoke a temporary function that opens an external YouTube URL |

These are implemented handlers. Active scene connections have not yet been verified.

Additional scene navigation, including main-menu and instructional-screen controls, remains to be inventoried.

## 8. Other Relevant Systems

### BuildingManager

`BuildingManager.cs` provides building spawning and upgrading functionality.

No direct player input is defined in this class. Any player-facing controls that invoke these methods remain to be identified.

### PlayerStatusPanel

`PlayerStatusPanel.cs` displays player information, including name, rank, wood, and rocks.

No direct input handling was identified in this class.

## 9. Known Issues and Design Observations

The following are observations for the upcoming redesign, not changes proposed in this document.

| Observation | Description |
|---|---|
| Context-dependent left-click | The same input selects, moves, attacks, captures resources, opens a catalog, or deselects, depending on context |
| Double-click complexity | Single-click actions must be delayed to distinguish double-clicks |
| Inconsistent selection behavior | Clicking units behaves differently between Movement and Attack modes |
| Resource capture placement | Resource capture is currently routed through Attack Mode |
| Temporary turn control | Manual player switching will eventually be replaced by turn-state management |
| Distributed UI input | Player controls are implemented across multiple input, selection, and UI scripts |

These observations should be evaluated after completing the current-controls inventory.

## 10. Remaining Verification

### Scene and Inspector Audit

- [ ] `MapGridScene.unity` — Gameplay inputs and UI callbacks
- [ ] `MainMenu.unity` — Main-menu controls
- [ ] `ClosingScene.unity` — Closing-screen controls
- [ ] `HowToPlay.unity` — Instructional interface controls
- [ ] `WelcomingScene.unity` — Opening-screen interactions, if applicable
- [ ] `LoadingScene.unity` — Loading-screen interactions, if applicable
- [ ] Relevant prefabs — Input components and UI callbacks

### Play Mode Verification

- [ ] Verify keyboard and mouse camera controls
- [ ] Verify all Movement Mode interactions
- [ ] Verify all Attack Mode interactions
- [ ] Verify double-click behavior
- [ ] Verify grid visibility toggle
- [ ] Verify unit catalog actions
- [ ] Verify player-switching demonstration control
- [ ] Verify scene navigation and application controls
- [ ] Record unintended or conflicting input behavior

## 11. Next Phase

After the current controls have been fully inventoried and verified, the team can begin designing the replacement control scheme.

The redesigned controls should be documented separately and evaluated for consistency, discoverability, simplicity, and compatibility with future game mechanics.

---

**Audit boundary:** This document records implemented behavior and identified bindings. It does not assume that every configured action or UI callback is active in the game's current scenes.