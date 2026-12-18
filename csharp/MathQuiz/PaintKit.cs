using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace MathQuiz;

internal static class PaintKit
{
    public static Color Hex(int n) => Color.FromArgb(255, Color.FromArgb(n));
    public static readonly Color Page = Hex(0xF1F1FC), Ink = Hex(0x201E49), Sub = Hex(0x625F83),
        Violet = Hex(0x6241DC), Pale = Hex(0xF1EEFF), Edge = Hex(0xDEDDF0), Paper = Color.White,
        Mint = Hex(0x60F1C0), Pink = Hex(0xFFA0B3), Gold = Hex(0xFFDA6D), Muted = Hex(0xD7D1FF);

    public static void Smooth(this Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
    }
    public static GraphicsPath Round(RectangleF a, float r)
    {
        float d = Math.Min(2 * r, Math.Min(a.Width, a.Height));
        var p = new GraphicsPath();
        p.AddArc(a.Left, a.Top, d, d, 180, 90);
        p.AddArc(a.Right - d, a.Top, d, d, 270, 90);
        p.AddArc(a.Right - d, a.Bottom - d, d, d, 0, 90);
        p.AddArc(a.Left, a.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
    public static void Box(this Graphics g, RectangleF a, float r, Color fill, Color? border = null, float thick = 1)
    {
        using var p = Round(a, r);
        using var b = new SolidBrush(fill);
        g.FillPath(b, p);
        if (border is Color c) { using var pen = new Pen(c, thick); g.DrawPath(pen, p); }
    }
    public static void Oval(this Graphics g, Color c, float x, float y, float rx, float ry)
    {
        using var b = new SolidBrush(c);
        g.FillEllipse(b, x - rx, y - ry, rx * 2, ry * 2);
    }
    public static void Dot(this Graphics g, Color c, float x, float y, float r) => g.Oval(c, x, y, r, r);
    public static void Line(this Graphics g, Color c, float w, params PointF[] points)
    {
        using var p = new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawLines(p, points);
    }
    public static void Shape(this Graphics g, Color color, params PointF[] points)
    {
        using var b = new SolidBrush(color);
        g.FillPolygon(b, points);
    }
    public static void Star(this Graphics g, float x, float y, float r, Color c)
    {
        var a = r * .26f;
        g.Shape(c, new(x, y - r), new(x + a, y - a), new(x + r, y), new(x + a, y + a), new(x, y + r), new(x - a, y + a), new(x - r, y), new(x - a, y - a));
    }
    public static void Label(this Graphics g, string s, float x, float y, float size, Color color, float maxWidth, bool heavy = false)
    {
        using var font = new Font(heavy ? "Segoe UI Black" : "Segoe UI", size,
            heavy ? FontStyle.Regular : FontStyle.Bold, GraphicsUnit.Pixel);
        using var b = new SolidBrush(color);
        using var fmt = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap
        };
        var state = g.Save();
        g.TranslateTransform(x, y);
        float ratio = Math.Min(1, maxWidth / g.MeasureString(s, font).Width);
        g.ScaleTransform(ratio, ratio);
        g.DrawString(s, font, b, 0, 0, fmt);
        g.Restore(state);
    }

    public static void Planet(this Graphics g, float x, float y, float radius, Color body, Color band)
    {
        var state = g.Save();
        g.TranslateTransform(x, y); g.RotateTransform(-23); g.ScaleTransform(radius / 25, radius / 25);
        g.Dot(body, 0, 0, 25);
        using var p = new Pen(band, 5) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawArc(p, -39, -10, 78, 20, -47, 274);
        g.Oval(Color.FromArgb(110, Paper), -6, -12, 8, 3);
        g.Restore(state);
    }

    // The helmet, face and floating paws share a local coordinate system.
    public static void Pilot(this Graphics g, float x, float y, float scale, double time, int mood)
    {
        var state = g.Save();
        g.TranslateTransform(x, y + scale * 5 * (float)Math.Sin(time * 2.1));
        g.ScaleTransform(scale, scale);
        g.RotateTransform(-7 + 2 * (float)Math.Sin(time * 1.7));
        var blue = Hex(0xB6C6FF);
        var rim = Hex(0x3C3393);
        g.Line(blue, 6, new(57, -40), new(74, -88));
        g.Dot(rim, 75, -90, 15); g.Dot(Gold, 75, -90, 11); g.Dot(Paper, 72, -94, 3);
        g.Oval(rim, 0, 58, 62, 27); g.Oval(blue, 0, 55, 59, 25);
        g.Box(new(-27, 61, 54, 22), 10, rim);
        g.Dot(Mint, -12, 72, 4); g.Dot(Gold, 0, 72, 4); g.Dot(Pink, 12, 72, 4);
        foreach (int side in new[] { -1, 1 })
        {
            g.Box(new(side * 84 - 14, -24, 28, 52), 13, blue);
            g.Box(new(side * 91 - 6, -16, 12, 34), 6, Gold);
        }
        g.Oval(blue, 0, -5, 88, 78);
        g.Oval(Paper, 0, -11, 86, 75);
        g.Oval(rim, 0, -6, 76, 65);
        g.Oval(Hex(0x221B5A), 0, -3, 70, 58);
        foreach (int side in new[] { -1, 1 })
        {
            g.Shape(Gold, new(side * 53, -47), new(side * 14, -23), new(side * 56, 0));
            g.Shape(Hex(0xFA9077), new(side * 47, -34), new(side * 29, -21), new(side * 50, -11));
        }
        g.Oval(Gold, 0, 9, 56, 41);
        g.Oval(Hex(0xFFF0C9), 0, 23, 44, 26);
        foreach (int side in new[] { -1, 1 })
        {
            float ex = side * 24;
            if (mood == 1 || time % 4.5 > 4.34)
                g.Line(Ink, 5, new(ex - 7, 8), new(ex, 2), new(ex + 7, 8));
            else
            {
                g.Oval(Ink, ex, 5, 7, 10);
                g.Dot(Paper, ex - 2, 1, 2.8f);
            }
            g.Oval(Hex(0xFF958A), side * 38, 16, 8, 4);
            float py = 56 + side * 6 * (float)Math.Sin(time * 2.2) - (mood == 1 ? 19 : 0);
            g.Oval(blue, side * 74, py + 4, 19, 23); g.Oval(Paper, side * 74, py, 19, 22);
            g.Dot(Pink, side * 74, py + 5, 7);
            for (int j = -1; j <= 1; j++) g.Dot(Pink, side * 74 + j * 7, py - 6 + Math.Abs(j) * 3, 3);
        }
        g.Shape(Ink, new(-6, 11), new(6, 11), new(0, 17));
        using var smile = new Pen(Ink, 3.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        if (mood < 0) g.DrawArc(smile, -7, 22, 14, 9, 200, 140);
        else
        {
            g.DrawArc(smile, -12, 11, 12, 12, 0, 160);
            g.DrawArc(smile, 0, 11, 12, 12, 20, 160);
        }
        using var shine = new Pen(Color.FromArgb(150, Paper), 6) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawArc(shine, -63, -56, 126, 107, 219, 30);
        g.Restore(state);
    }
    public static void Space(this Graphics g, RectangleF area)
    {
        using var path = Round(area, 32);
        using var gradient = new LinearGradientBrush(area, Hex(0x6852EB), Hex(0x241B68), 65f);
        g.FillPath(gradient, path);
        var state = g.Save();
        g.SetClip(path, CombineMode.Intersect);
        g.TranslateTransform(area.X, area.Y);
        float w = area.Width, h = area.Height;
        g.Dot(Color.FromArgb(18, Paper), w * .51f, -h * .13f, h * .72f);
        using var orbit = new Pen(Color.FromArgb(38, Paper), 1.5f);
        g.DrawEllipse(orbit, -w * .25f, -h * .55f, w * 1.45f, h * 1.2f);
        var random = new Random(73);
        for (int i = 0; i < 78; i++)
        {
            float x = random.NextSingle() * w, y = random.NextSingle() * h;
            if (y > h * .5f && x > w * .1f && x < w * .9f) continue;
            g.Dot(Color.FromArgb(random.Next(55, 185), Paper), x, y, random.NextSingle() * 1.7f + .6f);
        }
        g.Planet(w * .15f, h * .32f, Math.Min(29, h * .062f), Pink, Gold);
        g.Planet(w * .85f, h * .19f, Math.Min(18, h * .044f), Mint, Paper);
        g.Star(w * .77f, h * .41f, 12, Gold); g.Star(w * .29f, h * .14f, 10, Mint);
        g.Star(w * .08f, h * .55f, 7, Paper); g.Star(w * .92f, h * .53f, 7, Paper);
        g.Restore(state);
    }
}
