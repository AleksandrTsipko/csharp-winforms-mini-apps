# Project 1 — Moving Card

![Moving Card Screenshot](../../assets/screenshots/moving-card.png)

## Overview

**Moving Card** is an interactive C# Windows Forms application that demonstrates runtime drag-and-drop control manipulation and timer-driven 2D straight-line animation between dynamic coordinates.

> Original coursework specification: [Assignment-1-Moving-Card.pdf](../../docs/Assignment-1-Moving-Card.pdf)

## Features & Controls

- **Drag & Drop Cards:** Click and hold either playing card (**Ace of Spades** or **Ace of Diamonds**) to drag it anywhere on the form and set new starting/ending positions at runtime.
- **Straight-Line Animation:** Click anywhere on the form background to animate the Ace of Spades along a direct linear path (`30` steps at `20 ms` intervals) until it aligns exactly with the Ace of Diamonds.

## Implementation Highlights

- **Mouse Event State Tracking (`Form1.cs`):** Uses `MouseDown`, `MouseMove`, and `MouseUp` event handlers per `PictureBox` to capture cursor-relative click offsets and translate control positions smoothly without snapping.
- **Timer Interpolation (`MoveCard`):** Computes the Euclidean axis deltas (`xdiff`, `ydiff`) between the moving and target cards, divides them into incremental step offsets, and updates the card's `Left` and `Top` properties on each `System.Windows.Forms.Timer` tick before disposing the timer cleanly at the destination.

## Running the Project

Open [`VisualProgramming.sln`](../../VisualProgramming.sln) at the repository root in Visual Studio 2022, set **`MovingCard`** as the startup project, and press **`F5`**.
