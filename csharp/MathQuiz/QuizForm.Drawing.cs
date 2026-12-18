using static MathQuiz.PaintKit;

namespace MathQuiz;

public sealed partial class QuizForm
{
    private string Summary => $"{(Game.Passed ? "You passed!" : "Keep practicing")}   {Game.Right} / {Game.Settings.Count}";
    private string Hint
    {
        get
        {
            if (Game.Answered)
            {
                if (Game.Correct(Game.Index)) return "Correct!";
                return $"Correct answer   {Game.Current.Answer}";
            }
            return Game.Current.Op switch
            {
                Op.Divide => "Enter the whole-number part only",
                Op.Subtract => "Use ± to change the sign",
                _ => "Type your answer and press Enter"
            };
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (zoom <= 0) return;
        var g = e.Graphics;
        g.Smooth();
        g.TranslateTransform(ox, oy);
        g.ScaleTransform(zoom, zoom);
        g.Planet(pad + 26, 46, 20, Violet, Hex(0xFFAA39));
        g.Star(pad + 48, 24, 6, Violet);
        g.Label("Math Quiz", pad + 145, 43, 33, Ink, 171, true);
        if (configuring || Game.Completed)
        {
            Card(g, sheet);
            if (configuring) DrawSettings(g);
            else DrawResults(g);
            return;
        }
        Progress(g);
        DrawScene(g);
        DrawInput(g);
    }

    private static void Card(Graphics g, RectangleF rect)
    {
        g.Box(new(rect.X, rect.Y + 6, rect.Width, rect.Height), 30, Hex(0xE1E1F4));
        g.Box(rect, 30, Paper, Edge);
    }

    private void Progress(Graphics g)
    {
        float y = tall ? 111 : 122;
        float start = pad, end = w - pad;
        float titleWidth = tall ? 135 : 178;
        g.Label($"Question {Game.Index + 1} of {Game.Settings.Count}",
            start + titleWidth / 2, y - 1, tall ? 18 : 21, Ink, titleWidth);
        float chip = tall ? 60 : 81;
        float x = end - 2 * chip - 10;
        for (int i = 0; i < 2; i++)
        {
            bool correct = i == 0;
            Color color = correct ? Hex(0x08745D) : Hex(0xB43155);
            float left = x + i * (chip + 10);
            g.Box(new(left, y - 19, chip, 38), 18, correct ? Hex(0xD3F7EA) : Hex(0xFFE1E9));
            float cx = left + chip * .31f;
            if (correct) g.Line(color, 2.8f, new(cx - 6, y), new(cx - 1, y + 5), new(cx + 7, y - 5));
            else
            {
                g.Line(color, 2.6f, new(cx - 4, y - 4), new(cx + 4, y + 4));
                g.Line(color, 2.6f, new(cx + 4, y - 4), new(cx - 4, y + 4));
            }
            g.Label((correct ? Game.Right : Game.Wrong).ToString(), left + chip * .7f, y - 1, 18, color, chip * .45f);
        }
        float from = start + titleWidth + 16;
        float to = x - 16;
        int count = Game.Settings.Count;
        float step = (to - from) / count;
        for (int i = 0; i < count; i++)
        {
            bool done = i < Game.Right + Game.Wrong;
            Color c = done ? Game.Correct(i) ? Hex(0x0DA782) : Hex(0xE64E75) :
                i == Game.Index ? Violet : Hex(0xD7D5EB);
            g.Box(new(from + i * step, y - 5, step - Math.Min(6, step * .24f), 10), 5, c);
        }
    }

    private void DrawScene(Graphics g)
    {
        var a = arena;
        float x = a.X + a.Width / 2;
        g.Box(new(a.X, a.Y + 6, a.Width, a.Height), 32, Hex(0xDAD7F7));
        g.Space(a);
        int mood = !Game.Answered ? 0 : Game.Correct(Game.Index) ? 1 : -1;
        double t = clock.Elapsed.TotalSeconds;
        float seconds = (clock.ElapsedMilliseconds - flash) / 1000f;
        g.Pilot(x, a.Y + a.Height * .295f, a.Height / 485, t, mood);
        if (mood > 0 && seconds < 1.2f)
        {
            for (int i = 0; i < 20; i++)
            {
                float f = seconds / 1.2f;
                float distance = (.12f + .34f * f) * a.Width;
                float dx = (i % 2 == 0 ? 1 : -1) * distance * (.72f + .07f * (i % 5));
                float dy = a.Height * (.32f - .25f * MathF.Sin(f * MathF.PI) + f * f * .41f + (i % 7 - 3) * .045f);
                g.Star(x + dx, a.Y + Math.Max(15, dy), 9 * (1 - f), i % 3 == 0 ? Mint : i % 3 == 1 ? Gold : Pink);
            }
        }
        string level = Difficulty(Game.Current.Level);
        string mode = Operation(Game.Current.Op);
        g.Label($"{level}   •   {mode}", x, a.Y + a.Height * .54f,
            tall ? 16 : 21, Muted, a.Width - 48);
        string expression = Game.Current.Expression + "  =  ?";
        g.Label(expression, x, a.Y + a.Height * .693f, tall ? 49 : 72, Paper, a.Width - 48, true);
        float badgeHeight = tall ? 40 : 54;
        float badgeWidth = Math.Min(a.Width - 40, Math.Max(200, Hint.Length * 10.5f + 52));
        float by = a.Y + a.Height * .885f;
        var badge = new RectangleF(x - badgeWidth / 2, by - badgeHeight / 2, badgeWidth, badgeHeight);
        g.Box(badge, badgeHeight / 2, mood == 0 ? Color.FromArgb(34, Paper) : mood > 0 ? Mint : Pink);
        g.Label(Hint, x, by - 1, tall ? 16 : 19, mood == 0 ? Paper : Ink, badgeWidth - 20);
    }

    private void DrawInput(Graphics g)
    {
        var r = padBox;
        Card(g, r);
        var field = new RectangleF(r.X + 22, r.Y + 18, r.Width - 44, tall ? 68 : 89);
        Color border = Game.Answered ? (Game.Correct(Game.Index) ? Hex(0x0DA782) : Hex(0xE64E75)) : Hex(0xA797F0);
        g.Box(field, 17, Hex(0xF8F7FF), border, 2);
        float center = field.X + field.Width / 2;
        string caption = "Your answer";
        float labelWidth = tall ? 112 : field.Width - 20;
        g.Label(caption, tall ? field.Left + 67 : center, field.Y + (tall ? 33 : 19), 15, Sub, labelWidth);
        float x = tall ? center + 46 : center, y = field.Y + (tall ? 32 : 56);
        float max = field.Width - (tall ? 138 : 26);
        g.Label(Entry.Length == 0 ? "…" : Entry, x, y, tall ? 32 : 38, Entry.Length == 0 ? Sub : Ink, max, true);
    }

    private void DrawSettings(Graphics g)
    {
        float center = w / 2;
        g.Label("Quiz settings", center, sheet.Y + 40, 32, Ink, sheet.Width - 60, true);
        g.Label("Starting a new quiz resets your progress",
            center, sheet.Y + 78, 16, Sub, sheet.Width - 48);
        string[] rows = ["Difficulty", "Operation", "Questions"];
        for (int i = 0; i < 3; i++)
        {
            float y = sheet.Y + 116 + i * 133;
            g.Label(rows[i], sheet.Left + 109, y, 19, Violet, 165);
            g.Line(Edge, 1.4f, new(sheet.Left + 205, y), new(sheet.Right - 30, y));
        }
    }

    private void DrawResults(Graphics g)
    {
        float x = w / 2, y = sheet.Y;
        int n = Game.Settings.Count;
        g.Label(Summary, x, y + 40, 31, Game.Passed ? Hex(0x08745D) : Violet, sheet.Width - 45, true);
        string breakdown = $"{Game.Right} correct    •    {Game.Wrong} wrong";
        g.Label(breakdown, x, y + 85, 19, Sub, sheet.Width - 40);
        float left = sheet.X + 24, width = sheet.Width - 48;
        float Col(float fraction) => left + width * fraction;
        g.Label("Problem", Col(.24f), y + 144, 17, Sub, width * .38f);
        g.Label("Your answer", Col(.57f), y + 144, 17, Sub, width * .28f);
        g.Label("Correct", Col(.84f), y + 144, 17, Sub, width * .26f);
        for (int i = 0; i < PageSize; i++)
        {
            int index = reviewPage * PageSize + i;
            if (index >= n) break;
            bool ok = Game.Correct(index);
            var q = Game.Questions[index];
            float row = y + 198 + 61 * i;
            g.Box(new(left, row - 27, width, 54), 14, ok ? Hex(0xE1F9F2) : Hex(0xFFE8ED));
            g.Label(q.Expression, Col(.24f), row, 21, Ink, width * .36f);
            g.Label(Game.Response(index).ToString(), Col(.57f), row, 21, ok ? Hex(0x08745D) : Hex(0xB43155), width * .23f);
            g.Label(q.Answer.ToString(), Col(.84f), row, 21, Ink, width * .23f);
        }
        if (n > PageSize) g.Label($"{reviewPage + 1} / {(n + PageSize - 1) / PageSize}", x, y + 495, 16, Sub, 100);
    }
}
