using System.Globalization;

namespace MathQuiz;

public enum Level { Easy, Medium, Hard, Mixed }
public enum Op { Add, Subtract, Multiply, Divide, Mixed }
public record Options(Level Level = Level.Hard, Op Op = Op.Mixed, int Count = 5);

public record Question(int A, int B, Level Level, Op Op)
{
    public int Answer => Op switch
    {
        Op.Add => A + B,
        Op.Subtract => A - B,
        Op.Multiply => A * B,
        Op.Divide => A / B,
        _ => throw new InvalidOperationException("A concrete operator is required.")
    };

    public string Expression => $"{A}  {Symbols[(int)Op]}  {B}";
    public static readonly string[] Symbols = ["+", "−", "×", "÷"];

    internal static Question Generate(Options options, Random rng)
    {
        var level = options.Level == Level.Mixed ? (Level)rng.Next(3) : options.Level;
        var op = options.Op == Op.Mixed ? (Op)rng.Next(4) : options.Op;
        var (min, max) = level switch
        {
            Level.Easy => (1, 10),
            Level.Medium => (10, 50),
            Level.Hard => (50, 100),
            _ => throw new ArgumentOutOfRangeException(nameof(options))
        };
        return new(rng.Next(min, max + 1), rng.Next(min, max + 1), level, op);
    }
}

public sealed class Quiz
{
    public Options Settings { get; }
    public IReadOnlyList<Question> Questions { get; }
    private readonly List<int> answers = new();
    public int Index { get; private set; }
    public Question Current => Questions[Index];
    public int Right { get; private set; }
    public int Wrong => answers.Count - Right;
    public bool Completed => Index == Questions.Count;
    public bool Answered => Index < answers.Count;
    public bool Passed => Completed && Right >= Wrong;
    public int Response(int index) => answers[index];
    public bool Correct(int index) => Response(index) == Questions[index].Answer;

    public Quiz(Options settings, Random? rng = null)
    {
        if (settings.Count is < 1 or > 100 || !Enum.IsDefined(settings.Op) || !Enum.IsDefined(settings.Level))
            throw new ArgumentOutOfRangeException(nameof(settings));
        Settings = settings;
        rng ??= Random.Shared;
        Questions = Array.AsReadOnly(Enumerable.Range(0, settings.Count)
            .Select(_ => Question.Generate(settings, rng)).ToArray());
    }

    public bool Submit(string input)
    {
        if (Completed || Answered || !int.TryParse(input, NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out int answer)) return false;
        answers.Add(answer);
        if (answer == Current.Answer) Right++;
        return true;
    }

    public bool Advance()
    {
        if (!Answered) return false;
        Index++;
        return true;
    }
}
