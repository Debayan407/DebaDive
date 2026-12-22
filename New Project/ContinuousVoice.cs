using System.Speech.Recognition;
namespace New_Project;

public partial class Form1
{
    private SpeechRecognitionEngine? liveSpeech;
    private Button? liveVoiceButton;
    private void AddLiveVoice(FlowLayoutPanel buttons)
    {
        liveVoiceButton = new Button { Text = "Listen (local)", AutoSize = true };
        liveVoiceButton.Click += (_, _) => ToggleLiveVoice();
        buttons.Controls.Add(liveVoiceButton);
        FormClosed += (_, _) => StopLiveVoice();
    }
    private void ToggleLiveVoice()
    {
        if (liveSpeech != null) { StopLiveVoice(); return; }
        var notice = "Listen continuously using Windows speech recognition? Recognized speech replaces the task box and can steer an active run. Control actions still require approval.";
        if (MessageBox.Show(notice, "Start listening", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        try
        {
            var engine = new SpeechRecognitionEngine();
            liveSpeech = engine;
            engine.SetInputToDefaultAudioDevice();
            engine.LoadGrammar(new DictationGrammar());
            engine.SpeechRecognized += (_, e) =>
                        {
                            if (e.Result.Confidence < 0.55f || IsDisposed || !IsHandleCreated) return;
                            var spoken = e.Result.Text;
                            try { BeginInvoke((Action)(() => { if (liveSpeech == engine) taskBox.Text = spoken; })); }
                            catch (InvalidOperationException) { }
                        };
            engine.RecognizeCompleted += (_, e) =>
                        {
                            if (IsDisposed || !IsHandleCreated) return;
                            try { BeginInvoke((Action)(() => { if (liveSpeech == engine) StopLiveVoice(); })); }
                            catch (InvalidOperationException) { }
                        };
            engine.RecognizeAsync(RecognizeMode.Multiple);
            liveVoiceButton!.Text = "Stop listening";
        }
        catch (Exception ex) { StopLiveVoice(); MessageBox.Show("Voice unavailable: " + ex.Message); }
    }
    private void StopLiveVoice()
    {
        var engine = liveSpeech;
        liveSpeech = null;
        if (engine != null) { try { engine.RecognizeAsyncCancel(); } catch (InvalidOperationException) { } engine.Dispose(); }
        if (liveVoiceButton != null) liveVoiceButton.Text = "Listen (local)";
    }
}