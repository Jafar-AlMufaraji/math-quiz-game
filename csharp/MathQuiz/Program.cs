namespace MathQuiz;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new QuizForm();
        using var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if (icon != null) form.Icon = icon;
        Application.Run(form);
    }
}
