<div align="center">

# Math Quiz Game

Five questions, four arithmetic operations, and a score to beat. A C++ console game for practicing mental math.

**[Download for Windows x64](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/download/v1.0.0/Math-Quiz-Game-v1.0.0-win-x64.exe)** · [How to play](#how-to-play) · [Build from source](#build-from-source)

<img src="docs/images/quiz.png" width="820" alt="Two sample questions from a console session, followed by a passing score of three out of five.">

</div>

## How to play

Download the executable and run it from a terminal so the score stays visible after the game ends. In PowerShell, open the download folder and run

```powershell
.\Math-Quiz-Game-v1.0.0-win-x64.exe
```

Type an integer and press **Enter** for each question. Both operands are between **50 and 100**, and the game randomly selects an operation for each question.

| Operation | Example | Answer |
| --- | --- | ---: |
| Addition | `62 + 53` | 115 |
| Subtraction | `52 - 87` | -35 |
| Multiplication | `65 x 80` | 5200 |
| Integer division | `78 / 91` | 0 |

Division discards the fractional part. For example, `99 / 50` gives `1`. A wrong answer reveals the correct result immediately. **Three correct answers out of five** earn a pass.

This original console version expects numeric input. If you enter a letter, the remaining questions may pass by without waiting for input. Restart the program to play again.

## Build from source

Open [Math Quiz Game.sln](cpp/Math%20Quiz%20Game.sln) in Visual Studio with the **Desktop development with C++** workload and the **v143** toolset. Select **Release** and **x64**, then press **Ctrl+F5**.

Alternatively, run these commands from the repository root in an x64 Developer PowerShell for Visual Studio.

```powershell
cl.exe /nologo /EHsc /std:c++17 /O2 /MT /Fe:MathQuiz.exe "cpp\Math Quiz Game.cpp"
.\MathQuiz.exe
```

## About this version

[v1.0.0](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/tag/v1.0.0) preserves the original [C++ source](cpp/Math%20Quiz%20Game.cpp) and Visual Studio project. The question generator defines easy, medium, hard, and mixed levels. The console entry point uses the hard level with mixed operations.

The Windows executable was checked with all six possible scores, from 0/5 through 5/5.
