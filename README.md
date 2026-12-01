## Inspiration
Interpreting the theme "Out of Sync" as events occurring at different times led us to explore games involving time manipulation. Our initial brainstorm included ideas such as players cooperating while experiencing staggered timelines, and the concept of avoiding encounters with your past self to prevent a time paradox.  
Combining these ideas, we came up with PHASED: a horror puzzle game where you must cooperate with past versions of yourself to escape a building, whilst avoiding being seen by them. We wanted being out of sync to be an essential part of the gameplay.

## What it does
PHASED is a first-person horror puzzle game in which the player is trapped inside some building. At the end of each time loop, the player respawns in a different room, leaving behind a ghost that replays their previous movements and actions. These past selves can help the player solve puzzles by activating pressure plates and opening doors, but they are also the player's enemies.  
If a past self spots the player, the current loop is reset. As more ghosts accumulate, the player must carefully plan their movements and consider how their actions will affect future loops.  
The ultimate goal is to escape the building by working with your past selves whilst remaining out of sync with them.

## How we built it
We built PHASED using the Godot Engine, with the scripts written in C#.  
The core mechanic works by recording snapshots of the player's position and orientation at every physics tick. These snapshots are then replayed by ghosts in subsequent loops, allowing them to accurately reproduce the player's previous actions.
As none of us had prior experience with Godot or game development, we relied primarily on official documentation, tutorials and experimentation. We developed the core mechanics ourselves without AI-generated implementations, only introducing AI assistance towards the end to help with polishing and improvements.
We used Git and GitHub to collaborate, dividing development into core systems, character mechanics and level design.

## Challenges we ran into
One of our biggest challenges was learning a completely unfamiliar game engine whilst working within the time constraints of a hackathon.  
A significant challenge was balancing the difficulty and designing suitable levels. Since the player's own actions determine the behaviour of future enemies, we had to consider how poor decisions in earlier loops could make later loops unnecessarily difficult or even impossible.

## Accomplishments that we're proud of
Developing at least a playable tutorial level with all the fundamental game mechanics working.  
Independently implementing the core recording, replay and puzzle systems without AI-generated code.  
Creating a functional 3D game despite having no previous game development experience.  
Turning an abstract hackathon theme into a mechanic that directly influences how the player approaches the game.  
Collaborating effectively as a team whilst learning a new engine and development workflow.

## What we learned
Throughout the hackathon, we gained practical experience with Godot, C# and 3D game development, including scene architecture, physics processing, collision detection, player controls and game state management.  
We also developed a greater understanding of the importance of level design and difficulty balancing. A mechanic that is relatively straightforward to implement can be surprisingly challenging to turn into an enjoyable and engaging gameplay experience.  
Most importantly, we learned how to break down an ambitious idea into manageable components, develop them independently and bring them together into a working game.  

## What's next for PHASED
More complex puzzles requiring precise timing and cooperation between multiple past selves.
Larger, more detailed maps that encourage exploration and discovery.
Additional environmental interactions that create new ways to cooperate with or avoid past selves.
Improved horror atmosphere through lighting, sound design and animations.
More extensive playtesting to refine the difficulty progression and prevent frustrating situations.