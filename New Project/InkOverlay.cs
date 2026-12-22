using System.Text.Json;
namespace New_Project;
internal sealed class InkOverlay : Form
{
    private static InkOverlay? instance;
    private readonly List<Action<Graphics>> marks = new();
    protected override bool ShowWithoutActivation => true;
    protected override CreateParams CreateParams
    {
        get { var cp = base.CreateParams; cp.ExStyle |= 0x080000A0; return cp; }
    }
    private InkOverlay()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = Color.Magenta;
        TransparencyKey = Color.Magenta;
        Bounds = Screen.PrimaryScreen!.Bounds;
        DoubleBuffered = true;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        foreach (var mark in marks) mark(e.Graphics);
    }
    internal static void Apply(JsonElement root)
    {
        string action = root.GetProperty("action").GetString() ?? "";
        if (action == "clear_ink")
        {
            if (instance != null && !instance.IsDisposed) { instance.marks.Clear(); instance.Invalidate(); }
            return;
        }
        var overlay = instance;
        if (overlay == null || overlay.IsDisposed) { overlay = new InkOverlay(); instance = overlay; overlay.Show(); }
        if (overlay.marks.Count >= 200) throw new InvalidOperationException("Clear ink before adding more marks.");
        int x = root.GetProperty("x").GetInt32(), y = root.GetProperty("y").GetInt32();
        if (x < 0 || y < 0 || x >= overlay.Width || y >= overlay.Height) throw new InvalidOperationException("Ink coordinates are outside the primary screen.");
        if (action == "annotate")
        {
            string label = root.GetProperty("text").GetString() ?? "";
            if (label.Length == 0 || label.Length > 500) throw new InvalidOperationException("Invalid annotation.");
            overlay.marks.Add(g => { using var font = new Font("Segoe UI", 16); var size = g.MeasureString(label, font); g.FillRectangle(Brushes.Black, x, y, size.Width + 8, size.Height + 8); g.DrawString(label, font, Brushes.White, x + 4, y + 4); });
        }
        else if (action == "draw")
        {
            int x2 = root.GetProperty("x2").GetInt32(), y2 = root.GetProperty("y2").GetInt32();
            if (x2 < 0 || y2 < 0 || x2 >= overlay.Width || y2 >= overlay.Height) throw new InvalidOperationException("Ink coordinates are outside the primary screen.");
            overlay.marks.Add(g => { using var pen = new Pen(Color.Cyan, 4); g.DrawLine(pen, x, y, x2, y2); });
        }
        else throw new InvalidOperationException("Unknown ink action.");
        overlay.Invalidate();
    }
}
