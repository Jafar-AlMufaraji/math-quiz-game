using MathQuiz;

internal static class Checks
{
    static void Assert(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    [STAThread]
    static void Main()
    {
        var original = new Quiz(new Options());
        Assert(original.Questions.Count == 5 && original.Settings.Level == Level.Hard &&
               original.Settings.Op == Op.Mixed, "Original defaults");
        foreach (var level in Enum.GetValues<Level>())
            foreach (var op in Enum.GetValues<Op>())
                for (int seed = 0; seed < 32; seed++)
                {
                    var quiz = new Quiz(new Options(level, op, 15), new Random(seed));
                    Assert(quiz.Questions.Count == 15, "Question count");
                    foreach (var q in quiz.Questions)
                    {
                        Assert(q.Level != Level.Mixed && (level == Level.Mixed || level == q.Level), "Level selection");
                        Assert(op == Op.Mixed || q.Op == op, "Operation selection");
                        (int min, int max) = q.Level switch { Level.Easy => (1, 10), Level.Medium => (10, 50), _ => (50, 100) };
                        Assert(q.A >= min && q.B >= min && q.A <= max && q.B <= max, "Operand limits");
                        int wanted = q.Op switch
                        {
                            Op.Add => q.A + q.B,
                            Op.Subtract => q.A - q.B,
                            Op.Multiply => q.A * q.B,
                            Op.Divide => (int)Math.Floor((double)q.A / q.B),
                            _ => throw new Exception("Mixed question")
                        };
                        Assert(q.Answer == wanted, "Arithmetic");
                    }
                }
        foreach (int count in new[] { 5, 10, 15 })
            for (int right = 0; right <= count; right++)
            {
                var qz = new Quiz(new Options(Count: count));
                for (int i = 0; i < count; i++)
                {
                    Assert(!qz.Completed && !qz.Advance(), "Skipped question");
                    Assert(!qz.Submit("-") && !qz.Submit("") && !qz.Submit("2.5") && !qz.Submit("abc"), "Invalid input");
                    var n = qz.Current.Answer;
                    Assert(qz.Submit((i < right ? n : n + 1).ToString()) && !qz.Submit("1"), "Double answer");
                    Assert(qz.Advance(), "Advance");
                }
                Assert(qz.Completed && qz.Right == right && qz.Wrong == count - right &&
                    qz.Passed == (right * 2 >= count) && !qz.Submit("1"), "Final score");
            }
        Console.WriteLine("Passed 9600 questions and all 33 score outcomes.");
        WindowTests.Run();
    }
}
