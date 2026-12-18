using MathQuiz;
static class WindowTests
{
    public static void Run()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        using var form = new QuizForm { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-9000, -9000) };
        form.Show();
        Application.DoEvents();
        void Check(bool ok, string reason) { if (!ok) throw new Exception(reason); }
        Button Get(string key) => form.Controls.OfType<Button>().Single(b => b.Name == key);
        void Click(string key)
        {
            var b = Get(key);
            Check(b.Visible && b.Enabled, "Unavailable action " + key);
            b.PerformClick();
            Application.DoEvents();
        }
        void Capture(string name, int w, int h)
        {
            form.ClientSize = new(w, h);
            Application.DoEvents();
            var controls = form.Controls.Cast<Control>().Where(c => c.Visible).ToArray();
            foreach (var control in controls)
                Check(!control.Text.Any(ch => ch >= '\u0600' && ch <= '\u06FF'), "Unexpected localized control");
            foreach (var c in controls)
            {
                Check(form.ClientRectangle.Contains(c.Bounds), "Clipped " + c.Name);
                Check(!controls.Any(o => o != c && c.Bounds.IntersectsWith(o.Bounds)), "Overlap " + c.Name);
            }
            if (Environment.GetEnvironmentVariable("QUIZ_PREVIEW") is string path)
            {
                Directory.CreateDirectory(path);
                using var bmp = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bmp, new Rectangle(Point.Empty, form.Size));
                bmp.Save(Path.Combine(path, name + ".png"), System.Drawing.Imaging.ImageFormat.Png);
            }
        }
        Check(!form.Controls.ContainsKey("Language") && Get("Submit").Text == "Check answer", "Expected English-only interface");
        Capture("play", 1100, 750);
        Click("Sound");
        Click("Sign"); Click("7"); Click("4"); Click("Erase");
        Check(form.Entry == "-7", "Numeric pad");
        Check(form.Entry == "-7" && Get("Submit").Text == "Check answer", "English keypad input");
        Capture("tall", 560, 920);
        Click("Settings"); Click("Easy"); Click("OpDivide"); Click("Count10");
        Capture("options", 1024, 720); Click("Cancel");
        Check(form.Entry == "-7", "Cancel lost state");
        Click("Settings"); Click("Easy"); Click("OpDivide"); Click("Count10"); Click("Start");
        Check(form.Game.Settings == new Options(Level.Easy, Op.Divide, 10), "Custom settings");
        Capture("compact", 620, 620);
        Check(!Get("Submit").Enabled, "Empty input");
        for (int i = 0; i < 10; i++)
        {
            int answer = form.Game.Current.Answer + (i < 5 ? 1 : 0);
            foreach (var ch in answer.ToString()) Click(ch.ToString());
            Click("Submit");
            Check(form.Game.Answered && !Get("1").Enabled, "Answer lock");
            if (i == 0) Capture("wrong", 1100, 750);
            if (i == 6) Capture("correct", 540, 920);
            Click("Submit");
        }
        Check(form.Game.Passed && form.Game.Right == 5, "Tie rule");
        Check(form.AccessibleDescription?.Contains("5 / 10") == true, "Incorrect final score");
        Capture("result", 1100, 750);
        Click("NextPage");
        Capture("review", 530, 890);
        Click("Replay");
        Check(form.Game.Right == 0 && form.Game.Index == 0 && form.Game.Settings.Count == 10, "Replay failed");
        Click("Settings"); Capture("settings-small", 520, 620); Click("Cancel");
        Message key = Message.Create(form.Handle, 0x0100, (IntPtr)Keys.NumPad4, (IntPtr)1);
        Check(form.PreProcessMessage(ref key) && form.Entry == "4", "Keyboard");
        Message enter = Message.Create(form.Handle, 0x0100, (IntPtr)Keys.Enter, (IntPtr)1);
        Check(form.PreProcessMessage(ref enter) && form.Game.Answered, "Submit with Enter");
        Message held = Message.Create(form.Handle, 0x0100, (IntPtr)Keys.Enter, (IntPtr)0x40000001);
        Check(form.PreProcessMessage(ref held) && form.Game.Answered, "Key repeat skipped feedback");
        Click("Settings"); Click("Hard"); Click("OpMultiply"); Click("Count15"); Click("Start");
        foreach (var (width, height) in new[] { (460, 555), (600, 540), (640, 570), (870, 620), (1150, 600), (720, 1050), (1600, 900) })
            Capture($"resize-{width}", width, height);
        Console.WriteLine("Passed desktop, portrait, compact, English, input, settings, review and replay.");
    }
}
