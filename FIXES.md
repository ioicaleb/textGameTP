# TPGame Fix List

Each item describes the problem, where to look, and how to see it happen. Solutions are intentionally left out.

Line numbers are as of commit `fa48185` and will drift as you edit.

## Crashes / progression blockers

- [x] **Using the computer doesn't actually give you the hints.** [Computer.cs:21](TPGame/TPGame/Interactables/Computer.cs#L21)
  *To see it:* `move office` → `use computer` → `hint`. It still tells you to use the computer.
- [ ] **The hint command can crash the game.** [Hints.cs:139](TPGame/TPGame/Dictionaries/Hints.cs#L139)
  *To see it:* collect every item except one (in a certain order) before flipping the backyard switch, then type `hint`. What does `VerifyRoom` return for a room that hasn't been added yet?
- [ ] **Using a sink after turning on the water main crashes if you don't have the water bottle.** [Sink.cs:37](TPGame/TPGame/Interactables/Sink.cs#L37)
  *Compare it with:* Toilet.cs and WaterBowl.cs, which handle this case.
- [ ] **The knife won't attack the King if you have 10 or more sticks.** [Knife.cs:26](TPGame/TPGame/Items/Knife.cs#L26)
  *To see it:* farm extra sticks in the pantry after making the ladder, then use the knife in the Hidden Room.

## Logic bugs

- [ ] **Hints point at the wrong item.** [Hints.cs:38](TPGame/TPGame/Dictionaries/Hints.cs#L38). Which missing item does the loop end up keeping? And is `itemOrder` ever used to choose it?
- [ ] **A debug-looking "Get {missing}" line shows up in hints**, and the two `else if` branches after it can never run. [Hints.cs:43](TPGame/TPGame/Dictionaries/Hints.cs#L43)
- [ ] **The King and mints hints never appear.** Once the Hidden Room exists, the first check in the `default` case always wins. [Hints.cs](TPGame/TPGame/Dictionaries/Hints.cs)
- [ ] **Ladders can be duplicated.** Each use of the knife adds another ladder, and taking a ladder doesn't check whether you already have one, so your sticks can go negative. [Knife.cs:28](TPGame/TPGame/Items/Knife.cs#L28), [StuffCommand.cs:118](TPGame/TPGame/Commands/StuffCommand.cs#L118)
- [ ] **The water bottle and tool belt can't be used in the basement**, including during the Rook fight. [Basement.cs:13](TPGame/TPGame/Rooms/Basement.cs#L13). Does `=` add to a list or replace it?
- [ ] **Room descriptions don't change after things happen.** [Kitchen.cs:14](TPGame/TPGame/Rooms/Kitchen.cs#L14), [Toilet.cs](TPGame/TPGame/Interactables/Toilet.cs), [WaterMain.cs](TPGame/TPGame/Interactables/WaterMain.cs). When does that string actually get built?
- [ ] **The game-over screen disappears immediately.** It says "Press Enter" but never waits for it. [CommandHandler.cs:78](TPGame/TPGame/Handlers/CommandHandler.cs#L78)
- [ ] **The sugar crash is only checked when an enemy dies**, so sugar can go past 100 during a fight. [CharacterCommand.cs:33](TPGame/TPGame/Commands/CharacterCommand.cs#L33)
- [ ] **Encounter rates may not be what you intended.** The Bathroom and Backyard can never have an encounter, and the Pantry's 0.95 works out to about 68%. [Room.cs:25](TPGame/TPGame/Models/Room.cs#L25). Work out the actual chance for a few values.
- [ ] **Commands with no target say "You don't have a ."** `Target` is never null, so the `??=` prompts never run. [InputAction.cs:11](TPGame/TPGame/Models/InputAction.cs#L11)

## Code quality

- [ ] Replace the repeated name strings ("Garage", "water bottle" and so on) with constants.
- [ ] Replace the `Name == "X" && ((X)room).Locked` checks with virtual members on `Room`.
- [ ] Remove the bed and sink name fix-up that's copied three times in [StuffCommand.cs](TPGame/TPGame/Commands/StuffCommand.cs).
- [ ] Have `ResetAll()` and the initial setup in [Collections.cs](TPGame/TPGame/Dictionaries/Collections.cs) share one method. Right now nothing calls `ResetAll()`.
- [ ] Use `Random.Shared` instead of `new Random()` (there are 5 places).
- [ ] Gather the global static state into one `GameState` object. You need this before a browser version.

## Tests & project

- [ ] Get the old tests back from history (commit `fce9983^`, folder `Text Adventure Game/TextAdventureGame/TextGameTests/`) and look at what they covered.
- [ ] Create a `TPGame.Tests` project, and remove the unused MSTest packages and the `IMap.cs` line from [TPGame.csproj](TPGame/TPGame/TPGame.csproj).
- [ ] Write a failing test for each bug above before you fix it.
- [ ] Turn `PlayGameForMe` ([Cheat.cs](TPGame/TPGame/Models/Cheat.cs)) into an automated test that plays the whole game.

## Portfolio

- [ ] Write a README with a play link, a GIF of gameplay, and short notes on the architecture.
- [ ] Publish a GitHub Release with the new .NET 10 build.
- [ ] Separate input and output from the console (`IGameIO`), then make a browser version for itch.io.
