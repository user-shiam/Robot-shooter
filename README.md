# Robot Shooter

[Play in your browser](https://user-shiam.github.io/Robot-shooter/)

## My first game — 2017

In 2017, during my bachelor's studies, I built Robot Shooter using **Unity 5**. It was the first game I ever developed.

The original version was a single-level robot shooter. Its robot, environments, enemies and combat still form the foundation of this project.

Years later, I'm revisiting that first game and bringing it to the browser. This version adds endless generated levels, boss encounters, refined animations, and desktop and touch controls while reusing the original artwork and characters.

This repository preserves my first step into game development and shows how that 2017 project is evolving today.

## Playing

Move with A/D or the arrow keys, jump with Space, and shoot with the left mouse button. Press Escape to pause. On a phone, turn the screen to landscape and use the on-screen controls.

Each level covers four generated sections. Enemies get tougher as you progress, and a boss waits near the end of each level. Look for repair pickups, moving bridges and upper routes. Some enemies release smaller creatures when defeated in later levels.

Your best distance and sound preference are saved in your browser. Retry starts a new route from Level 1.

## Build and run

The original game used Unity 5. The current version uses **Unity 6000.6.0f1** with Web Build Support.

Open the inner Robot-shooter project, then open Assets/Endless/Endless.unity. Choose **Robot Shooter → Build WebGL Review** to build into Builds/WebGL. Double-click Open Game.cmd to run the game locally on Windows.

The published build is in the repository's docs folder. GitHub Pages serves it from the webgl branch.

- [Build and hosting instructions](Robot-shooter/Docs/Release/WEBGL_RELEASE.md)
- [Asset sources and licensing notes](Robot-shooter/Docs/Release/ASSET_PROVENANCE.md)

Original project author: [user-shiam](https://github.com/user-shiam).