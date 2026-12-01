# PHASED
<p align="center">
  <img src="./images/seen.jpg" alt="Getting detected by your past self" height="200" />
  <img src="./images/tutorial.jpg" alt="The first tutorial scene" height="200" />
</p>

Our [CamHack](https://camhack.org/) 2026 project, on the theme "out of sync".

## Inspiration
Interpreting the theme "Out of Sync" as events occurring at different times led us to explore games involving time manipulation. Our initial brainstorm included ideas such as players cooperating while experiencing staggered timelines, and the concept of avoiding encounters with your past self to prevent a time paradox.  

Combining these ideas, we came up with PHASED: a horror puzzle game where you must cooperate with past versions of yourself to escape a building, whilst avoiding being seen by them.

## What it does
PHASED is a first-person horror puzzle game in which the player is trapped inside some building. At the end of each time loop, the player respawns in a different room, leaving behind a ghost that replays their previous movements and actions. These past selves can help the player solve puzzles by activating pressure plates and opening doors, but they are also the player's enemies.

If a past self spots the player, the current loop is reset. As more ghosts accumulate, the player must carefully plan their movements and consider how their actions will affect future loops.  
The ultimate goal is to escape the building by working with your past selves whilst remaining out of sync with them.

## How we built it
We built PHASED using the Godot Engine, with the scripts written in C#.

The core mechanic works by recording snapshots of the player's position and orientation at every physics tick. These snapshots are then replayed by ghosts in subsequent loops, allowing them to accurately reproduce the player's previous actions.

As none of us had prior experience with Godot or game development, we relied primarily on official documentation, tutorials and experimentation. We developed the core mechanics ourselves without AI-generated implementations, only introducing AI assistance towards the end to help with polishing and improvements.