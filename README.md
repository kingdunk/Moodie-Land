# Moodie Land 

Moodie Land is a choice-driven 2D serious game designed for autism children about recognising emotions, communicating with peers, and expressing personal needs. The playable prototype includes seven scenes, three levels, three collectible badges, My Feelings Board, and anonymous gameplay logs.

**Unity editor:** 6000.6.2f1 · **Rendering:** URP 2D · **Input:** Unity Input System

**Reference resolution:** 1920 × 1080, landscape

<img width="1578" height="884" alt="image" src="https://github.com/user-attachments/assets/6874e56d-721d-488a-ab34-61fca4ba7dc0" />


---

## Target Audience and Impact Goals

The intended players are autistic children aged 7–10 with Level 1 support needs as defined by the DSM-5. The game uses short dialogue, illustrated choice cards, and a recurring prompt–choice–feedback structure. Each encounter presents a concrete event, such as losing a basket or waiting for a turn, so players can reason from what happened. Children advance dialogue at their own pace, can open hints, and face no countdown on their choices. Dialogue speed, music volume, and sound-effect volume are adjustable.

- **Cognitive goal.** Use facial expressions, body language, and context together to infer how someone might feel, while recognising uncertainty and mixed feelings.
- **Behavioural goal.** Rehearse responses children can use in peer play, such as asking for a turn, declining an invitation kindly, offering help, and saying what would make a situation easier.
- **Attitudinal goal.** Help players see that it is okay to feel unsure, ask for support, and set personal boundaries. The option to keep a message private lets players practise deciding what to share.

---

## How to Run

1. Clone the repository and open the project folder in Unity Hub using **Unity 6000.6.2f1**.
2. Open `Assets/Scenes/MainMenu.unity` in the Unity editor.
3. Click **Play** in the toolbar.

The project already lists all seven scenes in build order. To create a standalone build, open **File → Build Profiles**, choose your target platform, and select **Build**.

Press `Esc` to pause or resume. All gameplay controls can be clicked with the mouse, and choices have no time limit.

---

## Game Flow

```text
MainMenu → StoryIntro (arrival by cloud ship) → MoodieHarbor (hub map)
                                               ├── Level 1: Rainbow Forest (Mimi) → Rainbow Badge
                                               ├── Level 2: Blocky Village (Bobo)  → Star Badge
                                               ├── Level 3: Cloudy Cove (Nunu)    → Moon Badge
                                               └── Complete all three levels      → GameEnding (Moodie Explorer Card)
```

### Saving and Restarting

| Control | What it does |
| --- | --- |
| **Begin the journey** | Starts a new playthrough from StoryIntro and clears badges, saved messages, and the flag that tracks whether the harbour introduction has played. A notice appears below the button when a save exists. |
| **Continue** | Returns to Moodie Harbor with existing progress. Once all three levels are complete, players can revisit the ending. |
| **Play Again** on the ending card | Clears progress and starts again from StoryIntro. |
| **Back to Harbor** on the ending card | Keeps progress and returns to the harbour so players can replay any level or revisit the ending. |
| **Exit** on the ending card | Closes the game or stops Play Mode in the editor. |
| **Reset progress** in Settings | Clears saved progress. |

The harbour introduction plays on the first arrival. On later visits, players can select destinations as soon as the map opens.

### Level 1 — Rainbow Forest (Emotion Recognition)

| Task | Situation | Interaction |
| --- | --- | --- |
| Task 1 · What's Happening? | Mimi cannot find the pinecone basket. | Choose from **Worried**, **Sad**, **Happy**, or **Not sure**. Each card has its own response, and the feedback guides players through the situation. |
| Task 2 · Look for the Clues | The pinecone tower falls over. | Choose an emotion, then inspect the **Face**, **Body**, and **Situation** clue cards. Each card highlights a clue and explains what it might suggest. |
| Task 3 · Everyone Has Feelings | Mimi finds the basket. | Choose an emotion in each of three short scenarios and read the corresponding explanation. |

### Level 2 — Blocky Village (Social Communication)

| Task | Situation | Interaction |
| --- | --- | --- |
| Task 1 · Would You Like to Play? | Bobo invites the player to build with blocks. | Choose **Accept**, **Watch first**, **Maybe later**, or **No thank you**. Each choice gets a different response. |
| Task 2 · Let's Take Turns! | Both players want the blue block. | Try one of four ways to respond. **I want it now!** prompts another attempt at negotiating. After the conversation, select the block and place it in the open slot in the castle. |
| Task 3 · Can I Help You? | The castle falls over. | Offer help, give Bobo time to try on his own, suggest a break, or offer to wait nearby. All four branches lead to task completion. |

### Level 3 — Cloudy Cove (Self-Expression)

My Feelings Board has five steps: **Emotion → Intensity → Reason → Need → My Little Message**. Players can select more than one reason or need.

At the first step, players can choose **I don't want to say** to skip the question or **Let's talk about Nunu instead** to complete the level by discussing Nunu's feelings.

Once the message is ready, players can select **Show my message to Nunu**, **Keep my message private**, or **Change my message**. `MyMessage.Compose()` omits lines for skipped steps.

---

## Project Structure

```text
Assets/
├── Art/                        # Imported artwork and procedurally generated sprites
│   ├── Backgrounds/            # Background art for the seven scenes
│   ├── Characters/             # Full-body sprites, portraits, and expression variants
│   ├── Emotions/               # Emotion icons
│   ├── Icons/                  # Symbols for communication, reasons, and needs
│   ├── Badges/                 # Rainbow, Star, and Moon badges
│   ├── Props/                  # Trees, baskets, blocks, portals, and clue cards
│   └── UI/                     # Nine-sliced panels, buttons, cards, and glows
├── Prefabs/UI/CardView.prefab   # Reusable choice-card prefab
├── Scenes/                     # Seven game scenes
└── Scripts/
    ├── Core/                   # GameManager, ProgressManager, AudioManager, DataLogger, UIFx, SceneFader
    ├── UI/                     # Dialogue, cards, hints, pause, settings, badges, toasts, and messages
    ├── Characters/             # CharacterView expressions and feedback animations
    ├── Levels/                 # Level, harbour, menu, intro, and ending controllers, plus SceneBase
    └── Data/                   # CardLibrary icon lookup
```

### Example Scene Hierarchy — Rainbow Forest

```text
Main Camera
GameRoot              # GameManager, ProgressManager, AudioManager, DataLogger
Canvas                # CanvasScaler reference resolution of 1920×1080
├── Background
├── Stage
│   ├── Characters    (Char_pip, Char_mimi)
│   └── Props         (MushroomHouse / PineconeTower / BasketFound / Clue_* / SituationCard)
├── HUD_Group         (BackButton, PauseButton, LevelTitle, TaskLabel, Dot0–2)
├── DialoguePanel     (PortraitFrame/Portrait, NameText, BodyText, ContinueHint)
├── ChoicePanel       (Title, Grid, Confirm/Skip/Extra Button, with cards instantiated at runtime)
├── HintGroup         (HintButton, HintBubble)
├── Toast / TaskBanner
├── BadgeOverlay / PauseOverlay / SettingsOverlay
└── Level01Controller  # Level flow and dialogue
```

---

## Customising the Game

| What to change | Where to change it |
| --- | --- |
| **Character artwork** | Select `Canvas/Stage/Characters/Char_pip` and replace sprites in `CharacterView.expressions`. The `Image` sprite is the default expression. |
| **Character position or size** | Edit the `RectTransform`. Characters use a bottom-centre anchor, so the Y position is measured from the bottom of the screen. |
| **Character bobbing** | Adjust `CharacterView.idleBob`, `bobAmplitude`, and `bobSpeed`. |
| **Static UI text** | Edit the relevant `Text` component, such as `HUD_Group/LevelTitle` or `ChoicePanel/ConfirmButton/Label`. |
| **Dialogue panel appearance** | Change the nine-sliced sprite on the `DialoguePanel` image and the font sizes on `BodyText` and `NameText`. |
| **Card icons** | Edit the entry that maps a card ID to its sprite in `CardLibrary`. |
| **Badge artwork** | Edit `rainbowBadge`, `starBadge`, and `moonBadge` on `BadgeOverlay`. |
| **Background** | Replace the `Image` sprite on `Canvas/Background`. |
| **Dialogue speed and volume** | Set the default dialogue speed with `DialogueController.charsPerSecond`. Players can adjust volume in Settings, and the game saves those values in `PlayerPrefs`. |
| **Dialogue and branch text** | Edit the `DialogueLine(...)` calls in `Level01Controller`, `Level02Controller`, and `Level03Controller`. Each branch plays its lines in the order listed. |
| **Hints** | Edit the corresponding `SetHint(...)` calls in the level controller. |

Level scripts keep spoken dialogue and branching logic together, for example `Say(new DialogueLine("pip", "Pip", "...", "happy"))`. Static UI text lives on scene components and can be edited in the Inspector.

---

## Game Systems

- **GameManager** handles scene changes and fades. It persists across scenes via `DontDestroyOnLoad` and removes duplicate instances.
- **ProgressManager** stores completed levels, badges, and player messages in `PlayerPrefs`.
- **AudioManager** plays imported background music and synthesises interface feedback sounds at runtime. Cloudy Cove also uses imported rain and thunder clips. Players can adjust music and sound-effect volume in Settings.
- **DataLogger** writes anonymous gameplay logs to `Application.persistentDataPath/MoodieLogs`. On Windows, the project uses `%USERPROFILE%\AppData\LocalLow\Moodie Land Team\Moodie Land\MoodieLogs`.
  - `moodie_sessions.csv` contains `session_id,level_id,task_id,first_choice,final_choice,hint_used,branch_id,response_time,task_completed`.
  - `moodie_events.jsonl` stores one JSON object per event.
  - For My Little Message, the logger records actions such as `Shared` or `Private` and omits the message text. The logs do not collect names or email addresses.
- **UIFx** provides animation helpers for card entrances, badge reveals, subtle text movement, and ship bobbing.

---

## Accessibility

- Buttons are designed to be at least 76 pixels tall, with body text typically sized at 26–32 pixels at the 1920 × 1080 reference resolution.
- Gameplay avoids countdowns, flashing prompts, and required rapid input.
- Players can reopen task hints as often as needed.
- Players can skip emotion, reason, or need prompts in Cloudy Cove and finish the level without discussing their own feelings.
- Players can adjust dialogue speed and independently mute music or sound effects.
- The pause menu lets players resume, restart the current scene, return to the map, or go back to the main menu.

---

## Regenerating Art and Scenes

In Unity, use **Moodie Land → Rebuild Art** or **Moodie Land → Rebuild All Scenes**.

The generator under `Assets/Editor/MoodieArt/` uses the project's `Canvas2D` rasteriser to draw procedural sprites. **Rebuild Art** regenerates procedural assets while preserving the source character artwork under `Assets/Art/Characters/`. `Assets/Editor/MoodieBuild/BuildScenes.cs` generates the seven game scenes.

To rebuild from the Windows Command Prompt:

```bat
Unity.exe -batchmode -quit -projectPath "<project-path>" ^
  -executeMethod MoodieLand.EditorTools.BuildRunner.BuildFromCommandLine
```

> **Rebuild All Scenes** overwrites all seven scene files, including manual Inspector edits. Back up edited scenes before rebuilding them. Use **Rebuild Art** when you only need to regenerate sprites.

---

## Implementation Notes

- Characters use expression sprite swaps and procedural animation. Expressions can be replaced directly, and the prototype has no frame-by-frame walk cycles.
- Scripts drive cards and dialogue at runtime. Card IDs, text, and icons are defined in scripts and `CardLibrary`. A future data-driven workflow could move these definitions into `ScriptableObject` assets.
