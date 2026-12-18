<div align="center">

# Math Quiz Game

Practice mental arithmetic with a space cat. Pick an operation, solve a round, then review each answer at your own pace.

**[Download for Windows x64](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/download/v2.0.0/Math-Quiz-Game-v2.0.0-win-x64.exe)** · [Release notes](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/tag/v2.0.0) · [Original C++ game](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/tag/v1.0.0)

<img src="docs/images/play.png" width="820" alt="Math Quiz showing a question, the score, and an on-screen number pad beside a cat in a spacesuit.">

</div>

## Choose an edition

| Edition | Source | Windows x64 |
| --- | --- | --- |
| [v2.0.0](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/tag/v2.0.0) · Windows Forms | [C#](csharp/) | [Download the desktop game](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/download/v2.0.0/Math-Quiz-Game-v2.0.0-win-x64.exe) |
| [v1.0.0](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/tag/v1.0.0) · Console | [C++](cpp/) | [Download the original game](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/download/v1.0.0/Math-Quiz-Game-v1.0.0-win-x64.exe) |

The desktop game runs from a single executable with .NET included. The file is unsigned, so Windows may show a warning. Run the console edition in a terminal to keep the final score visible.

## Play a round

1. Start with the original five-question challenge or press **F2** to pick a difficulty, an operation and a round of 5, 10 or 15 questions.
2. Type your answer or use the keypad. Use **±** for negative numbers. For division, keep the whole-number part only. For example, `97 ÷ 50` gives `1`.
3. Press **Enter** to check your answer and again to continue. The speaker button mutes the chimes.
4. Review your answers and play again. You pass when at least half your answers are correct.

| Choose a challenge | Review your answers |
| :---: | :---: |
| ![Difficulty, operation and round length](docs/images/options.png) | ![Score and question-by-question review](docs/images/result.png) |

## From console to desktop

The [original console game](https://github.com/Jafar-AlMufaraji/math-quiz-game/tree/v1.0.0) draws numbers from 50 through 100 and mixes all four operations. The desktop edition keeps those defaults and adds adjustable rounds, keyboard and mouse controls, and a layout that moves the keypad below the question in narrow windows.

<details>
<summary>See the original C++ game</summary>

![Original console session](docs/images/quiz.png)

</details>

## Build from source

**C#** · Open [MathQuiz.slnx](csharp/MathQuiz.slnx) in Visual Studio Community 2026 with the .NET desktop development workload and .NET 11 SDK. Select **MathQuiz** as the startup project and press **F5**. See the [development guide](csharp/README.md) for controls and tests.

**C++** · Open [Math Quiz Game.sln](cpp/Math%20Quiz%20Game.sln) with the Desktop development with C++ workload and the v143 toolset. Select **Release** and **x64**, then press **Ctrl+F5**. [Original build instructions](https://github.com/Jafar-AlMufaraji/math-quiz-game/blob/v1.0.0/README.md#build-from-source).
