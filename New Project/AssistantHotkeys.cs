using System.Runtime.InteropServices;
namespace New_Project;
public partial class Form1
{
    private bool stopHotkeyRegistered;
    [DllImport("user32.dll", SetLastError = true)] private static extern bool RegisterHotKey(IntPtr handle, int id, uint modifiers, uint key);
    [DllImport("user32.dll", SetLastError = true)] private static extern bool UnregisterHotKey(IntPtr handle, int id);
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); stopHotkeyRegistered = RegisterHotKey(Handle, 4741, 0x4003, (uint)Keys.S); }
    protected override void OnHandleDestroyed(EventArgs e) { if (stopHotkeyRegistered) UnregisterHotKey(Handle, 4741); stopHotkeyRegistered = false; base.OnHandleDestroyed(e); }
    protected override void WndProc(ref Message m) { if (m.Msg == 0x0312 && m.WParam.ToInt32() == 4741) { cancellation?.Cancel(); return; } base.WndProc(ref m); }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Text += stopHotkeyRegistered ? " — Ctrl+Alt+S to stop" : " — use Stop button"; if (Controls.OfType<TableLayoutPanel>().FirstOrDefault()?.GetControlFromPosition(0, 3) is FlowLayoutPanel buttons) { var voice = new Button { Text = "Voice (Windows dictation)", AutoSize = true }; voice.Click += (_, _) => BeginWindowsDictation(); buttons.Controls.Add(voice); AddLiveVoice(buttons); } }
    [DllImport("user32.dll")] private static extern void keybd_event(byte key, byte scan, uint flags, UIntPtr extra);
    private void BeginWindowsDictation() { taskBox.Focus(); keybd_event  (0x5B, 0, 0, UIntPtr.Zero); try { keybd_event(0x48, 0, 0, UIntPtr.Zero); keybd_event(0x48, 0, 2, UIntPtr.Zero); } finally { keybd_event(0x5B, 0, 2, UIntPtr.Zero); } }
    }
