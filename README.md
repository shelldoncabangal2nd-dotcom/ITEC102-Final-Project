# Development of an Interactive Multi-Mode C# Console Arcade Application with Tournament Scoring

**Course:** ITEC 102 – Fundamentals of Programming  
**Institution:** Laguna State Polytechnic University – College of Computer Studies  

## Project Description
Traditional pen-and-paper grid games such as Tic-Tac-Toe and SOS require manual grid redrawing, hand-tallied scorekeeping, and constant human vigilance to validate moves or prevent disputes. Conversely, basic single-mode digital clones quickly become repetitive and lack tournament structure or built-in guidance.

**ITEC 102: Console Arcade** addresses these limitations by integrating **six distinct two-player grid game modes** into a unified, menu-driven **C# Console Application**. The system automates player name sanitization, multi-round series tracking (Best of 3, 5, and 10), alternating turn order, real-time move and coordinate validation, pattern detection, and an on-demand interactive User Manual.

## Objectives
### General Objective
* To develop a functional, multi-mode C# console arcade application that automates six grid-based two-player games, tournament series progression, input validation, and real-time score tracking using structured programming constructs.

### Specific Objectives
* To design an interactive menu-driven console interface supporting six distinct game variants (**Classic**, **Misère**, **3-Piece Moving**, **Wild**, **SOS**, and **5×5 Point Battle**) alongside an accessible in-game User Manual (`?`, `M`, or `H`).
* To implement input processing and sanitization routines using strings, characters, integers, 1D arrays (`char[9]`), and multi-dimensional arrays (`char[5,5]`, `bool[5,5,4]`, `int[,]`).
* To implement conditional statements (`if-else`, `switch`) and looping structures (`while`, `for`) to manage turn alternation, bonus turns, piece movement limits, and Best-of-N series termination.
* To perform automated pattern evaluations across 1D index mappings and 2D directional vectors to detect wins, reverse losses, S-O-S formations, and 5×5 point-scoring lines.
* To display clean, box-drawn console boards with live side-panel match metrics and verify system stability against invalid inputs, occupied slots, and mid-match exits.

## Group Members
* **Cabangal, Shelldon Reygie B.** – Group Leader
* **Piñana, Alexander Jr. G.** – Member

## Technologies & Programming Concepts Used
* **Language:** C#
* **Platform / Compiler:** Console Application (Visual Studio / .NET / OnlineGDB)
* **Core Concepts:** Variables & Data Types (`string`, `char`, `int`, `bool`), 1D & Multi-Dimensional Arrays (`char[]`, `int[,]`, `char[,]`, `bool[,,]`), `Console.ReadLine()`, `Console.ReadKey(true)`, `Console.Clear()`, `if-else` & `switch` Conditionals, `while` & `for` Loops, String Sanitization, and Modular Static Methods

## Game Modes
1. **Classic 3×3 Tic-Tac-Toe (`[1]`):** Standard 3-in-a-row win condition using `X` and `O`.
2. **Misère 3×3 Tic-Tac-Toe (`[2]`):** Reverse win condition where forming 3-in-a-row results in a loss.
3. **3-Piece Moving Tic-Tac-Toe (`[3]`):** Caps each player at 3 active pieces on the board; on subsequent turns, players must pick up one of their existing pieces and relocate it to a different open slot (with a 30-move draw limit).
4. **Wild 3×3 Tic-Tac-Toe (`[4]`):** Players choose whether to place `X` or `O` on every turn; completing any 3-in-a-row wins the round.
5. **3×3 SOS Game (`[5]`):** Players choose `S` or `O` each turn to spell `S-O-S` horizontally, vertically, or diagonally—earning **+1 point** and a **bonus turn** for every sequence formed.
6. **5×5 3-in-a-Row Point Battle (`[6]`):** Uses alphanumeric coordinates (`A1–E5`) on a 25-cell grid where every newly formed 3-in-a-row awards **+1 point** until all 25 squares are filled.

## System Features
* **Tournament Match Formats:** Supports **Best of 3** (first to 2 wins), **Best of 5** (first to 3 wins), and **Best of 10** (first to 6 wins) with automatic early series clinching.
* **Custom Player Registration & Sanitization:** Accepts custom names for Player 1 and Player 2, stripping unsupported characters, collapsing extra spaces, defaulting blank inputs, and capping names at 10 characters to preserve ASCII box alignment.
* **Dual Input Handling & Validation:** Uses instant single-keystroke input (`Console.ReadKey(true)`) for 3×3 modes (`1–9`, symbol choices `X/O` or `S/O`, piece lifting) and validated coordinate entry (`A1–E5`) for the 5×5 grid.
* **Anytime In-App User Manual:** Pressing `?`, `M`, or `H` from menus or during gameplay opens the full control and rule guide without losing match progress.
* **Live Side-Panel Match Metrics:** Displays real-time board states alongside player tags, round points (SOS / 5×5), remaining moves, and overall series scores.
* **Fair Turn Alternation & Early Stop Control:** Automatically alternates the starting player every round and allows players to press/type `0` at any point to end a match early and tally the current leader on the **Final Tournament Results** screen.

## Repository Structure
```text
ITEC102-Final-Project/
├── README.md
├── Proposal/
│   └── Finalproject-Proposal-Form.pdf
├── src/
│   └── Program.cs
├── flowcharts/
│   └── Flowchart_TicTacToe_ITEC102_Final_Project.pdf
├── pseudocode/
│   └── pseudocode.pdf
├── screenshots/
│   ├── Screenshot1.png
│   ├── Screenshot2.png
│   ├── Screenshot3.png
│   ├── Screenshot4.png
│   ├── Screenshot5.png
│   └── Screenshot6.png
└── documentation/
    └── User-Manual.pdf
```

## Program Screenshots

| 1. Main Menu & Game Modes | 2. Match Format & Registration | 3. 3×3 Board & Match Metrics |
| :---: | :---: | :---: |
| <img src="screenshots/Screenshot1.png" width="230" alt="Main Menu and Game Modes"> | <img src="screenshots/Screenshot2.png" width="230" alt="Match Format and Player Registration"> | <img src="screenshots/Screenshot3.png" width="230" alt="3x3 Board and Match Metrics"> |

| 4. In-App User Manual | 5. 5×5 Point Battle Grid | 6. Final Tournament Results |
| :---: | :---: | :---: |
| <img src="screenshots/Screenshot4.png" width="230" alt="In-App User Manual"> | <img src="screenshots/Screenshot6.png" width="230" alt="5x5 Point Battle Grid"> | <img src="screenshots/Screenshot5.png" width="230" alt="Final Tournament Results"> |

## How to Run the Code
1. Open the source file located at `src/Program.cs`.
2. Copy the code into **OnlineGDB** ([onlinegdb.com](https://onlinegdb.com)) with the language set to **C#**, or open it in **Visual Studio** / **.NET CLI**.
3. Click **Run** (or execute `dotnet run` in your terminal).
4. Select a game mode (`1–6`), choose a tournament format (`Best of 3`, `5`, or `10`), enter player names, and follow the on-screen controls (`1–9` for 3×3 modes, `A1–E5` for 5×5 mode, `?` for Manual, `0` to stop early).
