# Project 2 — Sliding 8-Puzzle

![Sliding Puzzle Screenshot](../../assets/screenshots/sliding-puzzle.png)

## Overview

**Sliding 8-Puzzle** is a C# Windows Forms implementation of the classic `3×3` sliding tile puzzle. The player rearranges numbered tiles (`1–8`) by sliding orthogonally adjacent tiles into the empty slot (`0`) in as few moves as possible.

> Original coursework specification: [Assignment-2-Sliding-Puzzle.pdf](../../docs/Assignment-2-Sliding-Puzzle.pdf)

## Features

- **Randomized `3×3` Board Setup (`NewGame` / `tdarr`):** Shuffles numbers `0–8` across a `3×3` 2D integer matrix (`int[3, 3]`) and renders the initial board state.
- **Orthogonal Move Validation:** Clicking any tile checks its vertical and horizontal neighbors in the `3×3` matrix; valid moves swap the tile with the empty space and increment the live **`Move#`** counter.
- **Dual Winning Positions (`solved`):** Supports both classic winning layouts:

  ```text
  Row-Major Goal          Spiral Goal
    1   2   3              1   2   3
    4   5   6      OR      8       4
    7   8                  7   6   5
  ```

- **Menu Bar & Keyboard Shortcuts:**
  - **`Game` (`Alt+G` / `Ctrl+H`):**
    - `New Game` (`Ctrl+A`) — Resets move count and deals a fresh board (also triggered via the **New Game** button).
    - `Level` (`Ctrl+B`) → `Beginner` (`Ctrl+1`) / `Advance` (`Ctrl+2`) — Toggles checked difficulty state.
    - `Exit` (`Ctrl+C`) — Closes the application.
  - **`Color` (`Alt+C` / `Ctrl+F2`):**
    - `Red` (`Ctrl+3`), `Green` (`Ctrl+4`), `Blue` (`Ctrl+5`), or `Other` (`Ctrl+6`) to open the Windows `ColorDialog` picker.
  - **`About` (`Alt+A` / `Ctrl+F3`):** Displays author information.

## Running the Project

Open [`VisualProgramming.sln`](../../VisualProgramming.sln) at the repository root in Visual Studio 2022, set **`SlidingPuzzle`** as the startup project, and press **`F5`**.
