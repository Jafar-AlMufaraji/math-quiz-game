using static MathQuiz.PaintKit;

namespace MathQuiz;

internal enum Kind { Digit, Tool, Primary, Option, Header, Quiet }

internal sealed class KeyButton : Button
{
    internal Kind Style;
    internal bool Selected;
    internal float Zoom = 1;
    private bool hover, pressed;
    internal KeyButton(string key, Kind style)
    {
        Name = key;
        Style = style;
        SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
        BackColor = style == Kind.Header ? Page : Paper;
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); pressed = true; Invalidate(); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; base.OnMouseUp(e); Invalidate(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); pressed = false; Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.Smooth();
        g.ScaleTransform(Zoom, Zoom);
        float w = Width / Zoom, h = Height / Zoom;
        if (h < 10 || w < 10) return;
        bool hot = Enabled && (hover || (Focused && ShowFocusCues));
        bool primary = Style == Kind.Primary;
        bool active = Selected && Style == Kind.Option;
        Color fill = primary ? (Enabled ? hot ? Hex(0x5032C6) : Violet : Hex(0x9986E0)) :
            active || hot ? Hex(0xEAE5FF) : Style == Kind.Tool ? Pale : Style == Kind.Digit ? Hex(0xF7F7FD) : Paper;
        Color fg = primary ? Paper : !Enabled ? Hex(0xACABC4) : active || hot || Style == Kind.Tool ? Violet : Ink;
        var rect = new RectangleF(1.5f, 1.5f, w - 3, h - 5);
        float radius = Math.Min(h * .32f, 16);
        if (!pressed) g.Box(new(rect.X, rect.Y + 2, rect.Width, rect.Height), radius, primary ? Hex(0x5033AF) : Edge);
        else g.TranslateTransform(0, 2);
        g.Box(rect, radius, fill, Focused && ShowFocusCues ? Hex(0xE9971C) : hot || active ? Violet : primary ? fill : Edge, hot || active || Focused && ShowFocusCues ? 2 : 1);
        float x = w / 2, y = h / 2 - 1;
        switch (Name)
        {
            case "Erase":
                g.Line(fg, 2.3f, new(x - 14, y), new(x - 6, y - 10), new(x + 13, y - 10), new(x + 13, y + 10), new(x - 6, y + 10), new(x - 14, y));
                g.Line(fg, 2, new(x, y - 4), new(x + 7, y + 4));
                g.Line(fg, 2, new(x, y + 4), new(x + 7, y - 4));
                return;
            case "Settings":
                for (int i = -1; i <= 1; i++)
                {
                    float cy = y + i * 8, cx = x + (i == 0 ? 5 : -5);
                    g.Line(fg, 2, new(x - 11, cy), new(x + 11, cy));
                    g.Dot(fg, cx, cy, 3.6f);
                    g.Dot(fill, cx, cy, 1.6f);
                }
                return;
            case "Sound":
                g.Shape(fg, new(x - 12, y - 4), new(x - 7, y - 4), new(x, y - 10), new(x, y + 10), new(x - 7, y + 4), new(x - 12, y + 4));
                if (Selected)
                {
                    using var p = new Pen(fg, 2.3f);
                    g.DrawArc(p, x - 5, y - 6, 12, 12, -55, 110);
                    g.DrawArc(p, x - 10, y - 11, 22, 22, -50, 100);
                }
                else
                {
                    g.Line(fg, 2, new(x + 4, y - 4), new(x + 11, y + 4));
                    g.Line(fg, 2, new(x + 4, y + 4), new(x + 11, y - 4));
                }
                return;
        }
        float size = Style is Kind.Digit or Kind.Tool ? Math.Min(29, h * .56f) : primary ? 21 : Style == Kind.Header ? 16 : 18;
        g.Label(Text, x, y - 1, size, fg, w - 12);
    }
}
