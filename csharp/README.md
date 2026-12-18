# Math Quiz for Windows

The C# Windows Forms edition builds on the [original C++ game](../cpp/).

## Play

[Download v2.0.0 for Windows x64](https://github.com/Jafar-AlMufaraji/math-quiz-game/releases/download/v2.0.0/Math-Quiz-Game-v2.0.0-win-x64.exe) and run the executable. It includes .NET and is unsigned.

The default quiz follows the C++ game. It picks five hard questions with operands from 50 through 100, mixes the four operations and accepts integer answers. Division discards the fractional part. For example, 97 ÷ 50 is 1. A tie in correct and incorrect answers counts as a pass.

- Use the number pad on screen or the number keys. Use ± or the minus key to toggle the sign, Backspace to erase one digit, and Delete to clear the entry.
- Press Enter to check the answer. Press Enter again to continue. Results include each problem, your answer and the expected answer.
- Open settings with the sliders button or F2. Choose a level, an operation and 5, 10 or 15 questions. Starting a new quiz resets the current one. Cancel or press Escape to resume.
- Soft chimes mark correct answers and retries. Use the speaker button to mute them.
- Resize the window to move the keypad below the problem. Scores and settings are in memory only.

## Development

On Windows with the .NET 11 SDK, open `csharp/MathQuiz.slnx` and select MathQuiz as the startup project. The UI is drawn in code. No third-party UI packages are needed.

Run from the repository root in PowerShell.

```powershell
dotnet build csharp/MathQuiz.slnx -c Release
dotnet run --project csharp/MathQuiz -c Release
$env:QUIZ_PREVIEW = Join-Path $PWD 'artifacts/csharp-preview'
dotnet run --project csharp/Checks -c Release
```

The checks run with an off-screen WinForms window in a Windows desktop session. Remove the optional QUIZ_PREVIEW environment variable to skip the PNG exports.
