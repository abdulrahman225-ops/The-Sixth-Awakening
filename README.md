# The Sixth Awakening (Group 30)

2D dark-fantasy action game made in **Unity 2021.3.10f1**.

## How the game flows

Main Menu → (Start Game) Opening cutscene → Level 1 → Level 2 → Level 3 → Midgame cutscene → Level 4 → Level 5 → Level 6 → Victory

- **Midgame cutscene ("Cracks in the Dream", 12 s)** plays when Level 3's exit is used, then loads Level 4. Kael finds a red thread tied to a blade, hears Mira whisper his name, sees a chain flicker on his wrist, and watches a defeated enemy turn to ash while his cuts heal. Space, Enter or Escape skips it, like the opening. Picking Level 4 on Select Level skips it.

- **Select Level** on the main menu jumps straight to Level 1, 2, 3, 4, 5 or 6.
- There is only one menu, the main menu. Levels load one after another with no menus in between.
- Losing in Levels 1, 2, 3 or 5 opens **GameOver**; losing in Level 6 opens **FinaleGameOver**.
- Kael has 150 HP in every level. Every boss has 300 HP. Mira (Level 6) has 400 HP.

## Level 1 – The Shifting Prison

Laid out by the team on the `level-1-shifting-prison` branch (prison art, platforms, gates, winch and the Iron Gaoler), then rebuilt on the same framework as Levels 2, 3 and 5: the same lab player, HUD, health bars, lives, pause menu, Level Manager, checkpoints and boss script (`IronGaoler : BossController`).

| Step | What happens |
|---|---|
| Cell | Kael wakes in a ruined cell. After 3 seconds the lock gives way and the cell gate opens (`PrisonGateController`). |
| Cell block | Floating stone, a rising platform and a sliding ledge (Lab 5 moving platforms), a spike bed (fall zone), hanging chains that hurt (`ChainHazard`), a trapdoor that swings open under Kael (`Trapdoor`, hinge motor). Climb checkpoint at the top. |
| Arena winch | Standing at the winch shows "Press E". Pulling it opens the arena gate (`PrisonWinch`). Arena checkpoint behind the gate. |
| Iron Gaoler (300 HP) | "Mira is dead. Accept your sentence." Heavy swing (orange floor mark): parry (K) or dodge (Shift). Low sweep (blue floor mark): jump (Space). The two take turns; strike while he recovers. |
| End | He falls and the exit gate opens. "For an instant, Kael sees a chain on his wrist. Then it vanishes." The exit leads to Level 2. |

## Level 5 – The Mirror Arena

Built like Levels 2 and 3, from the labs and the Level 5 storyboard.

| Step | What happens |
|---|---|
| Hall of mirrors | Kael's reflection walks with him inside the mirrors, then stops and watches him. "Every mirror shows me. One of them is lying." |
| Reflective platforms | Phantom platforms flicker, vanish and come back (`PhantomPlatform`), a drifting mirror platform (Lab 5 moving platform), a cracked hinge ledge (Lab 5), orbiting mirror shards (Lab 6 flying enemy). |
| Truth Shards | Three cracked mirrors: jump into them from below or strike them (Lab 5 break). Each holds a Truth Shard that flashes the real throne room (`TruthFlash`). All three open the mirror seal. |
| Shade gallery | A Mirror Shade walks the path Kael walked 1.5 seconds ago (`MirrorShade`, Lab 6 follower). |
| Mirror Knight (300 HP) | Copies Kael's strike (blue floor mark) and jump (white mark) after a short delay, or lunges if Kael waits (red mark). Parry (K) or dodge (Shift), then strike while he recovers. Feints bait him. At half health a throne-room flash interrupts the fight and the echoes get faster. |
| End | He shatters: "I only showed you what you refuse to see." The mirror portal leads to Level 6. |

## Where everything is

Everything for the game is in `Assets/TheSixthAwakening`:

| Folder | What is inside |
| --- | --- |
| `Scenes` | All 12 scenes (the same 12 as in Build Settings) |
| `Scripts/Game` | Main menu, Levels 1, 2, 3 and 5, player, enemies, bosses, level loading |
| `Scripts/Level4` | Level 4 (Corrupted Sanctuary) |
| `Scripts/Level6` | Level 6 (all stages in one level), inventory, cutscenes, HUD |
| `Scripts/Shared` | Health logic and health bar used by all levels |
| `Scripts/Tests` | Automated play-through tests (menu: **The Sixth Awakening > Tests**) |
| `Art` | All images: `backgrounds`, `characters`, `environment`, `ground`, `level4`, `level6`, `ui` |
| `Animations` | Animation clips and controllers, sorted by character / level |
| `Prefabs` | Characters, props and level pieces (`levels2-3` and `level5` hold the lab-level prefabs) |
| `Audio` | Sound effects and music: `level1` (prison gate rumble, winch creak), `level4`, `level6`, and `levels2-3-5` (also used by Level 1) (pickups, checkpoint chime, fire vent hiss and burst, laser, door, truth flash, parry raise, dodge whoosh, level and boss music). Every clip is listed with its event in the report's "Audio Clips" table. |
| `Materials` | Materials and 2D physics materials |
| `Resources` | Assets loaded by code: cutscene videos, inventory icons, the Level 4 trapdoor |
| `Data` | Sprite atlas data for the Level 1 and Level 5 art |

## Running the tests

Use **The Sixth Awakening > Tests** in Unity, then pick a suite (Levels 1, 2, 3 and 5 with the menus and level flow; Level 4; Level 6; Level 6 inventory; Level 6 cutscenes). Each one opens its scene, plays it automatically,
and writes a report to `Documentation/TestResults` (screenshots go to `Documentation/TestResults/Previews`).

## Documents

`Documentation` holds the project description, character roster, and ground and health notes.
