using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using static MathQuiz.PaintKit;

namespace MathQuiz;

public sealed partial class QuizForm : Form
{
    private readonly Dictionary<string, KeyButton> keys = new();
    private readonly ToolTip tips = new();
    private readonly System.Windows.Forms.Timer animation = new() { Interval = 33 };
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private readonly QuizChime correctCue = new(0.26, 0.103, 523.25, 659.25, 783.99);
    private readonly QuizChime retryCue = new(0.19, 0.145, 440, 349.23);
    private bool sound = true, configuring;
    private Options draft = new();
    private int reviewPage;
    private const int PageSize = 5;
    private float zoom, ox, oy, w, h, pad, top;
    private bool tall;
    private RectangleF arena, padBox, sheet;
    private long flash;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Quiz Game { get; private set; } = new(new Options());
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Entry { get; private set; } = "";

    public QuizForm()
    {
        Text = "Math Quiz";
        BackColor = Page;
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(1100, 750);
        MinimumSize = new Size(460, 555);
        DoubleBuffered = true;
        ResizeRedraw = true;
        StartPosition = FormStartPosition.CenterScreen;

        Add("Sound", Kind.Header, () => { sound = !sound; if (!sound) correctCue.Stop(); RefreshScreen(); });
        Add("Settings", Kind.Header, ToggleSettings);
        foreach (char digit in "1234567890") Add(digit.ToString(), Kind.Digit, () => Input(digit));
        Add("Sign", Kind.Tool, () => Input('-'));
        Add("Erase", Kind.Tool, () => Input('\b'));
        Add("Submit", Kind.Primary, Submit);
        foreach (var level in Enum.GetValues<Level>())
            Add(level.ToString(), Kind.Option, () => { draft = draft with { Level = level }; RefreshScreen(); });
        foreach (var op in Enum.GetValues<Op>())
            Add("Op" + op, Kind.Option, () => { draft = draft with { Op = op }; RefreshScreen(); });
        foreach (int count in new[] { 5, 10, 15 })
            Add("Count" + count, Kind.Option, () => { draft = draft with { Count = count }; RefreshScreen(); });
        Add("Cancel", Kind.Quiet, ToggleSettings);
        Add("Start", Kind.Primary, () => StartQuiz(draft));
        Add("Replay", Kind.Primary, () => StartQuiz(Game.Settings));
        Add("PrevPage", Kind.Quiet, () => { reviewPage--; RefreshScreen(); });
        Add("NextPage", Kind.Quiet, () => { reviewPage++; RefreshScreen(); });
        SizeChanged += (_, _) => RefreshScreen();
        animation.Tick += (_, _) =>
        {
            if (!configuring && !Game.Completed && WindowState != FormWindowState.Minimized)
                Invalidate(Pixels(arena));
        };
        Shown += (_, _) => animation.Start();
        RefreshScreen();
    }

    protected override void OnLoad(EventArgs e)
    {
        if (StartPosition == FormStartPosition.CenterScreen)
        {
            var work = Screen.FromControl(this).WorkingArea;
            float scale = Math.Min(DeviceDpi / 96f, Math.Min((work.Width - 50) / 1100f, (work.Height - 80) / 750f));
            ClientSize = new Size((int)(1100 * scale), (int)(750 * scale));
            Location = new Point(work.Left + (work.Width - Width) / 2, work.Top + (work.Height - Height) / 2);
        }
        base.OnLoad(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { animation.Dispose(); tips.Dispose(); correctCue.Dispose(); retryCue.Dispose(); }
        base.Dispose(disposing);
    }

    private void Add(string name, Kind style, Action action)
    {
        var key = new KeyButton(name, style) { TabIndex = keys.Count, Visible = false };
        key.Click += (_, _) => action();
        keys.Add(name, key);
        Controls.Add(key);
    }
    private void ToggleSettings()
    {
        if (!configuring) draft = Game.Settings;
        configuring = !configuring;
        RefreshScreen();
    }
    private void StartQuiz(Options settings)
    {
        Game = new Quiz(settings);
        Entry = "";
        reviewPage = 0;
        configuring = false;
        RefreshScreen();
    }
    private void Input(char c)
    {
        if (configuring || Game.Completed || Game.Answered) return;
        if (c == '-') Entry = Entry.StartsWith('-') ? Entry[1..] : "-" + Entry;
        else if (c == '\b') { if (Entry.Length > 0) Entry = Entry[..^1]; }
        else if (c == '\x7f') Entry = "";
        else if (char.IsAsciiDigit(c) && Entry.TrimStart('-').Length < 5) Entry += c;
        RefreshScreen();
    }
    private void Submit()
    {
        if (configuring || Game.Completed) return;
        if (Game.Answered)
        {
            Game.Advance();
            Entry = "";
        }
        else
        {
            if (!Game.Submit(Entry)) return;
            flash = clock.ElapsedMilliseconds;
            if (sound) (Game.Correct(Game.Index) ? correctCue : retryCue).Play();
        }
        RefreshScreen();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape && configuring) { ToggleSettings(); return true; }
        if (keyData == Keys.F2) { ToggleSettings(); return true; }
        if (!configuring && !Game.Completed)
        {
            if (keyData == Keys.Enter)
            {
                if ((msg.LParam.ToInt64() & (1L << 30)) == 0) Submit();
                return true;
            }
            int k = (int)keyData;
            if (k >= (int)Keys.D0 && k <= (int)Keys.D9) { Input((char)k); return true; }
            if (k >= (int)Keys.NumPad0 && k <= (int)Keys.NumPad9) { Input((char)('0' + k - (int)Keys.NumPad0)); return true; }
            if (keyData is Keys.Subtract or Keys.OemMinus) { Input('-'); return true; }
            if (keyData == Keys.Back) { Input('\b'); return true; }
            if (keyData == Keys.Delete) { Input('\x7f'); return true; }
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private Rectangle Pixels(RectangleF r) => Rectangle.Round(new RectangleF(ox + r.X * zoom, oy + r.Y * zoom, r.Width * zoom, r.Height * zoom));
    private string Difficulty(Level level) => level switch
    {
        Level.Easy => "Easy",
        Level.Medium => "Medium",
        Level.Hard => "Hard",
        _ => "Mixed"
    };
    private string Operation(Op op) => op switch
    {
        Op.Add => "Addition",
        Op.Subtract => "Subtraction",
        Op.Multiply => "Multiplication",
        Op.Divide => "Division",
        _ => "Mixed operations"
    };
    private string EnterLabel => Game.Answered ? Game.Index + 1 == Game.Settings.Count ? "See results" :
        "Next question" : "Check answer";

    private void RefreshScreen()
    {
        if (ClientSize.Width < 1 || ClientSize.Height < 1 || IsDisposed) return;
        float ratio = ClientSize.Width / (float)ClientSize.Height;
        tall = ratio < 1.12f;
        h = tall ? 940 : 750;
        w = tall ? Math.Clamp(h * ratio, 520, 760) : Math.Clamp(h * ratio, 925, 1280);
        zoom = Math.Min(ClientSize.Width / w, ClientSize.Height / h);
        ox = (ClientSize.Width - w * zoom) / 2;
        oy = (ClientSize.Height - h * zoom) / 2;
        pad = tall ? 22 : 42;
        top = tall ? 148 : 166;
        float span = w - 2 * pad, areaHeight = h - top - pad;
        float keyWidth = tall ? span : span * .4f;
        float gap = tall ? 16 : 24;
        float sceneW = tall ? span : span - gap - keyWidth;
        arena = new(pad, top, sceneW, tall ? 307 : areaHeight);
        padBox = new(tall ? pad : w - pad - keyWidth, tall ? arena.Bottom + gap : top, keyWidth, tall ? h - pad - arena.Bottom - gap : areaHeight);
        float sw = Math.Min(span, 814);
        sheet = new((w - sw) / 2, (h + 88 - 612) / 2, sw, 612);
        SuspendLayout();
        var shown = new HashSet<string>();
        void Place(string name, RectangleF bounds, string caption, bool enabled = true, bool selected = false, string? help = null)
        {
            var b = keys[name];
            shown.Add(name);
            b.Bounds = Pixels(bounds);
            b.Zoom = zoom;
            b.Text = caption;
            b.AccessibleName = help ?? caption;
            b.Enabled = enabled;
            b.Selected = selected;
            b.Visible = true;
            if (help != null && tips.GetToolTip(b) != help) tips.SetToolTip(b, help);
            b.Invalidate();
        }

        Place("Sound", new(w - pad - 105, 24, 48, 46), "", true, sound, sound ? "Mute" : "Unmute");
        Place("Settings", new(w - pad - 48, 24, 48, 46), "", true, false, "Quiz settings" + " (F2)");

        float left = sheet.X + 28, inner = sheet.Width - 56;
        if (configuring)
        {
            RectangleF OptionAt(int index, int count, int row)
            {
                float step = (inner + 8) / count;
                return new(left + step * index, sheet.Y + 141 + row * 133, step - 8, 59);
            }
            foreach (var level in Enum.GetValues<Level>())
                Place(level.ToString(), OptionAt((int)level, 4, 0), Difficulty(level), true, level == draft.Level);
            foreach (var op in Enum.GetValues<Op>())
                Place("Op" + op, OptionAt((int)op, 5, 1), op == Op.Mixed ? "Mixed" : Question.Symbols[(int)op], true, op == draft.Op, Operation(op));
            for (int i = 0; i < 3; i++)
            {
                int count = (i + 1) * 5;
                Place("Count" + count, OptionAt(i, 3, 2), count.ToString(), true, count == draft.Count);
            }
            Place("Cancel", new(left, sheet.Bottom - 90, inner * .32f, 62), "Cancel");
            Place("Start", new(left + inner * .32f + 10, sheet.Bottom - 90, inner * .68f - 10, 62), "Start new quiz");
        }
        else if (Game.Completed)
        {
            bool pages = Game.Settings.Count > 5;
            float nav = pages ? inner * .22f : 0;
            if (pages)
            {
                Place("PrevPage", new(left, sheet.Bottom - 84, nav, 58), "Previous", reviewPage > 0);
                Place("NextPage", new(sheet.Right - 28 - nav, sheet.Bottom - 84, nav, 58), "Next", (reviewPage + 1) * PageSize < Game.Settings.Count);
            }
            Place("Replay", new(left + nav + 8, sheet.Bottom - 84, inner - 2 * nav - 16, 58), "Play again");
        }
        else
        {
            float x = padBox.X + 22, width = padBox.Width - 44;
            float start = padBox.Y + (tall ? 99 : 123), bottom = padBox.Bottom - 22;
            float submitHeight = tall ? 56 : 64;
            float stepY = (bottom - submitHeight - start - 6) / 4, stepX = (width + 9) / 3;
            string[] labels = ["7", "8", "9", "4", "5", "6", "1", "2", "3", "Sign", "0", "Erase"];
            for (int i = 0; i < labels.Length; i++)
            {
                string key = labels[i];
                Place(key, new(x + i % 3 * stepX, start + i / 3 * stepY, stepX - 9, stepY - 7),
                    key == "Sign" ? "±" : key, !Game.Answered, false,
                    key == "Sign" ? "Toggle sign" : key == "Erase" ? "Backspace" : null);
            }
            Place("Submit", new(x, bottom - submitHeight, width, submitHeight), EnterLabel, Game.Answered || Entry.Length > 0 && Entry != "-");
        }
        foreach (var pair in keys) if (!shown.Contains(pair.Key)) pair.Value.Visible = false;
        ResumeLayout(false);
        AccessibleDescription = configuring ? "Quiz settings" : Game.Completed ? Summary :
            $"{Game.Index + 1}/{Game.Settings.Count}  {Game.Current.Expression} = {Entry}  {Hint}";
        AccessibilityNotifyClients(AccessibleEvents.DescriptionChange, -1);
        Invalidate();
    }
}
