using System.Text.Json;
namespace New_Project;
public partial class Form1 {
    public static void ControlSelfTest() {
        var f = new Form { Text = "Offline control test", Width = 520, Height = 300, StartPosition = FormStartPosition.CenterScreen };
        var b = new Button { Text = "Click target", Left = 25, Top = 25, Width = 130, Height = 40 };
        var box = new TextBox { Left = 25, Top = 85, Width = 250 };
        var result = new Label { Left = 25, Top = 130, Width = 440, Height = 100, Text = "Running local test..." };
        int clicks = 0;
        b.Click += (_, _) => clicks++;
        f.Controls.AddRange(new Control[] { b, box, result });
        f.Shown += async (_, _) => await VerifyControls(f, b, box, result, () => clicks);
        Application.Run(f);

    }
    private static async Task ActForTest(object action) { using var doc = JsonDocument.Parse(JsonSerializer.Serialize(action)); await PerformAsync(doc.RootElement, CancellationToken.None); }
    private static async Task VerifyControls(Form f, Button b, TextBox box, Label result, Func<int> clicks) {
        try {
        await Task.Delay(750);
        f.Activate();
        var bounds = Screen.PrimaryScreen!.Bounds;
        var p = b.PointToScreen(new Point(b.Width / 2, b.Height / 2));
        await ActForTest(new { action = "move", x = p.X - bounds.Left, y = p.Y - bounds.Top });
        bool moved = Cursor.Position == p;
        await ActForTest(new { action = "click", x = p.X - bounds.Left, y = p.Y - bounds.Top });
        await Task.Delay(200);
        bool clicked = clicks() == 1;
        var q = box.PointToScreen(new Point(box.Width / 2, box.Height / 2));
        await ActForTest(new { action = "click", x = q.X - bounds.Left, y = q.Y - bounds.Top });
        await Task.Delay(200);
        await ActForTest(new { action = "type", text = "Sandbox 123" });
        await Task.Delay(200);
        bool typed = box.Text == "Sandbox 123";
        await ActForTest(new { action = "key", name = "BACKSPACE" });
        await Task.Delay(200);
        bool keyed = box.Text == "Sandbox 12";
        result.Text = $"Move: {moved}; Click: {clicked}; Type: {typed}; Key: {keyed}";
        } catch (Exception ex) { result.Text = "FAIL: " + ex.Message; }
        }
        }
    