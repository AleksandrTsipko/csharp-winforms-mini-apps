# C# & Windows Forms — Interactive Desktop Projects

[![Build](https://github.com/AleksandrTsipko/csharp-winforms-mini-apps/actions/workflows/build.yml/badge.svg)](https://github.com/AleksandrTsipko/csharp-winforms-mini-apps/actions/workflows/build.yml)
![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white)
![Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![UI](https://img.shields.io/badge/UI-Windows%20Forms-0078D6?logo=windows&logoColor=white)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A collection of interactive Windows desktop applications developed in **C#** and **Windows Forms (.NET Framework 4.7.2)** as part of the *COMP-213 Visual Programming* curriculum. Together, these projects demonstrate event-driven GUI programming, custom mouse input handling, timer-based 2D animation, and matrix-backed game logic.

---

## Projects Overview

| Project | Preview | Key Technical Concepts |
| :--- | :---: | :--- |
| **[1. Moving Card](src/MovingCard/)**<br>Interactive drag-and-drop playing cards with animated straight-line path interpolation. | ![Moving Card Preview](assets/screenshots/moving-card.png) | • Custom mouse drag-and-drop (`MouseDown` / `MouseMove` / `MouseUp`)<br>• `Timer`-driven 2D linear path animation<br>• Coordinate delta & step calculation<br>• Embedded image resources (`PictureBox`) |
| **[2. Sliding 8-Puzzle](src/SlidingPuzzle/)**<br>Classic 3×3 sliding tile puzzle game with move tracking, dual win states, and theme customization. | ![Sliding Puzzle Preview](assets/screenshots/sliding-puzzle.png) | • `3×3` 2D array (`int[,]`) board state representation<br>• Orthogonal neighbor validation & tile swapping<br>• Dual goal-state verification (row-major & spiral)<br>• `MenuStrip` keyboard shortcuts & `ColorDialog` theming |

---

## Project Details

### 1. [Moving Card (`src/MovingCard`)](src/MovingCard/)
An interactive desktop canvas featuring two playing cards (**Ace of Spades** and **Ace of Diamonds**) that can be freely repositioned at runtime and animated along any straight-line vector.

- **Runtime Drag-and-Drop:** Both card controls track mouse press offsets and update control coordinates in real time as the cursor moves.
- **Linear Path Animation:** Clicking anywhere on the form calculates the horizontal and vertical displacement (`xdiff`, `ydiff`) between the two cards and animates the moving card across discrete `20 ms` timer ticks until it lands smoothly on the target card's position.
- **Specification:** [docs/Assignment-1-Moving-Card.pdf](docs/Assignment-1-Moving-Card.pdf)

### 2. [Sliding 8-Puzzle (`src/SlidingPuzzle`)](src/SlidingPuzzle/)
A desktop implementation of the classic **8-Puzzle** game on a `3×3` grid.

- **Randomized Board Generation:** Allocates tiles `1–8` and one empty slot (`0`) randomly across a `3×3` integer matrix (`int[3, 3]`) at the start of every game.
- **Adjacency Validation & Move Counter:** Clicking any numbered tile checks whether the empty slot is directly adjacent horizontally or vertically before swapping positions and incrementing the live move counter.
- **Dual Win-Condition Detection:** Evaluates the board after every move against both standard winning configurations (sequential row-major `1–8` and clockwise spiral `1–8`), displaying a victory banner and dialog upon completion.
- **Menu System & Custom Themes:** Includes a `MenuStrip` with keyboard accelerators (`Game`, `Level`, `Color`, `About`, `Exit`), preset background colors (`Red`, `Green`, `Blue`), and full custom color selection via Windows `ColorDialog`.
- **Specification:** [docs/Assignment-2-Sliding-Puzzle.pdf](docs/Assignment-2-Sliding-Puzzle.pdf)

---

## Repository Structure

```text
csharp-winforms-mini-apps/
├── .github/workflows/
│   └── build.yml                         # Automated CI build on Windows (MSBuild)
├── assets/screenshots/
│   ├── moving-card.png                   # Moving Card application screenshot
│   └── sliding-puzzle.png                # Sliding 8-Puzzle application screenshot
├── docs/
│   ├── Assignment-1-Moving-Card.pdf      # Original Assignment 1 specification
│   └── Assignment-2-Sliding-Puzzle.pdf   # Original Assignment 2 specification
├── src/
│   ├── MovingCard/                       # Project 1 — Moving Card (C# WinForms)
│   └── SlidingPuzzle/                    # Project 2 — Sliding 8-Puzzle (C# WinForms)
├── .gitattributes
├── .gitignore
├── LICENSE
├── README.md
└── VisualProgramming.sln                 # Unified Visual Studio Solution
```

---

## Getting Started

### Prerequisites
- **OS:** Windows 10 / 11
- **IDE / Build Tools:** [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload (`.NET Framework 4.7.2`)

### Run in Visual Studio
1. Clone the repository:
   ```powershell
   git clone https://github.com/AleksandrTsipko/csharp-winforms-mini-apps.git
   cd csharp-winforms-mini-apps
   ```
2. Open **`VisualProgramming.sln`** in Visual Studio 2022.
3. In **Solution Explorer**, right-click either **`MovingCard`** or **`SlidingPuzzle`** and select **Set as Startup Project**.
4. Press **`F5`** (or click **Start**) to build and launch the application.

### Build from Command Line (MSBuild)
```powershell
msbuild VisualProgramming.sln /p:Configuration=Release
```
Compiled executables are output to:
- `src\MovingCard\bin\Release\MovingCard.exe`
- `src\SlidingPuzzle\bin\Release\SlidingPuzzle.exe`

---

## Author

**Aleksandr Tsipko** — [@AleksandrTsipko](https://github.com/AleksandrTsipko)

## License

This repository is licensed under the [MIT License](LICENSE).
