# DebaDive

**A Windows desktop AI assistant for screen-aware conversations, user-approved desktop automation, voice interaction, and on-screen annotation.**

DebaDive combines a native Windows desktop application with vision-capable AI models. Instead of relying exclusively on text prompts, it can interpret a screenshot of your selected display, answer questions about what is visible, and propose mouse, keyboard or drawing actions for your review.

The project is maintained by **Debayan Chakraborty**.

## Contents

- [Features](#features)
- [Getting started](#getting-started)
- [Using DebaDive](#using-debadive)
- [Keyboard shortcuts](#keyboard-shortcuts)
- [Architecture and technology](#architecture-and-technology)
- [Build from source](#build-from-source)
- [Testing and validation](#testing-and-validation)
- [Privacy and responsible use](#privacy-and-responsible-use)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)
- [License](#license)

## Features

| Feature | Description |
| --- | --- |
| Screen-aware AI | Understands screenshots of a selected monitor and answers questions about visible content. |
| AI provider selection | Supports OpenAI and Google Gemini APIs with a user-supplied API key and configurable model. |
| Desktop automation | Proposes pointer movement, clicking, dragging, scrolling, typing and supported keyboard commands. |
| Human approval | Requests manual approval before performing each proposed desktop action. |
| Manual takeover | Stops active automation when physical mouse or keyboard input is detected during monitored phases. |
| Voice conversations | Supports turn-based speech recognition, conversational context and spoken responses. |
| Local dictation | Converts speech into task text using installed Windows speech recognition, without calling the AI provider. |
| Microphone selection | Select an input device, refresh the device list, monitor input levels and test recording and playback. |
| Screen annotation | Draw freehand paths, lines and labels, select colors, erase individual marks and clear overlays. |
| Multi-monitor support | Select one display per session, including monitors positioned around the primary display. |
| Custom settings | Configure instructions, mouse movement speed, global hotkeys and spoken replies. |
| Offline drawing | Use manual annotation tools without an internet connection or API key. |

## Getting started

### Requirements

- A 64-bit Windows desktop environment for the standalone release.
- Internet access, a valid API key and a compatible vision-enabled model supporting JSON output for AI-assisted features.
- A microphone, audio output device and installed Windows speech language/voice for voice functionality.
- The .NET 10 SDK and Windows desktop development tools if building the recommended standalone version from source.

The source also contains a legacy .NET 6 target for compatibility. The standalone executable bundles the .NET 10 runtime. Drawing and local dictation do not require an AI-provider account.

### Option A — Run a packaged build

If a packaged Windows build is available under the repository's [Releases](../../releases):

1. Obtain the appropriate ZIP archive.
2. Extract its contents into a folder.
3. Run **DebaDive.exe**.
4. Try **Draw** before configuring an AI provider.

The microphone-selector build is unsigned. Windows may show a security warning. If you are unsure about the executable, inspect the source and build it yourself. Compare a published checksum if one is provided.

### Option B — Build the application

Follow the [Build from source](#build-from-source) instructions below. This is also the recommended approach for contributors.

## Using DebaDive

### 1. Configure an AI provider

1. Choose **OpenAI** or **Gemini** in the provider menu.
2. Enter a compatible vision-enabled model name that supports JSON responses.
3. Enter your own API key for that provider.
4. Select the display that DebaDive should work with.
5. Review **Settings** and adjust preferences if necessary.

The model field is editable. Available models, quotas and pricing depend on your provider and account. The application does not include free API access, and provider usage charges may apply.

API keys are not saved by DebaDive. Switching providers clears the key.

### 2. Start a text-based task

Enter a natural-language request and click **Start**. Review the data-sharing notice before consenting to send a screenshot and task data to the selected AI provider.

For an initial test, try:

> Explain what is visible on this screen without clicking or typing.

Other example tasks:

- Explain the error message displayed in my test application.
- Identify the visible settings menu.
- Draw an annotation around the relevant area of this screen.
- Type a sample sentence into my disposable test document, after approval.

When DebaDive proposes an action, inspect the target, coordinates and text before approving it. You can decline the action, stop the session or edit the task during review to request a new proposal.

### 3. Use voice chat and dictation

**Dictate locally** appends recognized speech to the task field. It does not make AI-provider requests.

To start **Voice chat**:

1. Select your microphone from the input menu.
2. Click **Test mic (4s)**, speak and listen to the local playback.
3. Select the appropriate installed speech recognition language.
4. Configure your AI provider and choose a display.
5. Start **Voice chat** and review the consent prompt.
6. Speak a question and wait for the response.

Voice chat takes turns listening and speaking. Each accepted utterance starts a new turn with a fresh screenshot. The last six exchanges are retained in memory as conversational context.

Say **“stop listening”**, use **Stop**, or press the stop shortcut to end the session. Use **Skip speech** to interrupt playback.

If speech is not recognized after 60 seconds, listening pauses and offers retry, text input or an option to end the chat. Windows voice typing (**Win+H**) is a separate Windows service and can also be used as an input alternative.

### 4. Draw and annotate the desktop

1. Select the monitor you want to annotate.
2. Click **Draw**.
3. Draw on the frozen view of the display or choose **Label** to insert text.
4. Use **Eraser** to remove the topmost mark beneath the pointer.
5. Click **Done** to leave temporary annotations over the live desktop.

The annotation overlay allows clicks to pass through to underlying applications. Use **Move toolbar** if the controls obscure part of your display. Annotations are temporary and are cleared when the display layout changes.

### 5. Customize settings

Settings support custom instructions, adjustable mouse speed, global shortcuts and optional spoken replies for typed tasks.

Preferences are stored locally in:

```text
%LOCALAPPDATA%\DebaDive\preferences.json
```

Do not put passwords, API keys or other secrets in custom instructions.

## Keyboard shortcuts

| Action | Default shortcut |
| --- | --- |
| Stop the current session | Ctrl + Alt + S |
| Emergency stop | Press Esc twice within 600 ms |
| Start voice chat | Ctrl + Alt + V |
| Open drawing tools | Ctrl + Alt + D |
| Finish manual drawing | Esc or Done |
| Windows voice typing in task input | Win + H |

Global shortcuts can be changed in Settings. If another application already uses a shortcut, select a different combination.

## Architecture and technology

### Technology stack

| Component | Technology |
| --- | --- |
| Language | C# |
| Desktop framework | Windows Forms (WinForms) |
| Runtime | .NET 10 standalone build; legacy .NET 6 target |
| AI integrations | OpenAI and Google Gemini HTTP APIs |
| Audio capture | NAudio.WinMM 2.2.1 |
| Speech processing | System.Speech (Windows speech recognition and synthesis) |
| Desktop input | Windows User32 / SendInput |
| Data format | JSON |
| Preferences | Local JSON file |

### How it works

```mermaid
flowchart TD
    A["User enters task or speaks"] --> B["Select display and consent"]
    B --> C["Capture selected display"]
    C --> D["Send task and screenshot to AI provider"]
    D --> E["Interpret structured JSON response"]
    E --> F{"Action proposed?"}
    F -- No --> G["Show reply or request clarification"]
    F -- Yes --> H{"User approves?"}
    H -- No --> I["Stop or revise task"]
    H -- Yes --> J["Validate and execute action"]
    J --> C
    G --> K["End task or continue voice conversation"]
```

For manual drawing and local dictation, the AI-provider request path is not required.

### Source structure

```text
DebaDive/
├── New Project/
│   ├── New Project.csproj      # WinForms project configuration
│   ├── Program.cs              # Application entry point
│   ├── Form1.cs                # UI and session orchestration
│   ├── Form1.Designer.cs        # WinForms initialization
│   ├── Provider.cs             # OpenAI and Gemini API requests
│   ├── AssistantCore.cs        # Shared validation, settings and logic
│   ├── DesktopControl.cs       # Display capture and input execution
│   ├── InputWatch.cs           # Physical input monitoring
│   ├── AssistantHotkeys.cs     # Global shortcuts and settings
│   ├── ContinuousVoice.cs      # Dictation and voice conversation
│   ├── Microphones.cs          # Audio devices and microphone testing
│   ├── InkOverlay.cs           # Drawing, labels and overlay logic
│   └── ControlSelfTest.cs      # Windows input self-test
├── Checks/
│   ├── Checks.csproj           # Offline logic check project
│   └── Program.cs              # Automated checks
└── README.md
```

This structure describes the microphone-selector source revision; generated files and release artifacts are omitted from the tree.

## Build from source

### Prerequisites

Install Git and the .NET 10 SDK on your Windows development machine. Visual Studio with the **.NET desktop development** workload is useful for editing and debugging.

Clone the project:

```powershell
git clone https://github.com/Debayan407/DebaDive.git
cd DebaDive
```

The following commands require the microphone-selector source revision, including the project files and checks shown above.

Restore packages and compile:

```powershell
dotnet restore ".\New Project\New Project.csproj" -p:DebaDiveStandalone=true
dotnet build ".\New Project\New Project.csproj" -c Release -p:DebaDiveStandalone=true
```

Run the application during development:

```powershell
dotnet run --project ".\New Project\New Project.csproj" -p:DebaDiveStandalone=true
```

Publish a self-contained Windows x64 executable:

```powershell
dotnet publish ".\New Project\New Project.csproj" -c Release -r win-x64 --self-contained true -p:DebaDiveStandalone=true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o .\publish
```

The published executable is available at `publish\DebaDive.exe`.

Never commit API keys, sensitive configuration files, screenshots containing private information, or generated `bin/` and `obj/` folders.

## Testing and validation

Run the offline checks:

```powershell
dotnet run --project ".\Checks\Checks.csproj" -c Release -p:DebaDiveStandalone=true
```

The microphone-selector build notes report 48 passing offline checks on .NET 6 and .NET 10. Coverage includes PCM audio buffering, input levels, speech decisions, configuration, hotkeys, pointer movement, coordinates, ink geometry and mocked provider requests.

A Windows-specific desktop input test can also be run from the published executable:

```powershell
.\publish\DebaDive.exe --self-test
```

**Caution:** This test moves the actual mouse, clicks and types inside its own test window. Keep that window in front and leave the controls untouched until the test completes. Expected results are true for Move, Click, Type and Key.

The supplied executable was cross-published on Linux. Live Windows microphone, display and desktop input behavior, along with real AI API requests, have not been fully verified in that build. Treat the application as a development-stage project and test with non-sensitive data before relying on it.

## Privacy and responsible use

DebaDive is built around user review rather than unrestricted desktop automation.

- AI sessions may transmit screenshots of the chosen display, instructions, tasks, recent conversation and approved action history to the selected provider.
- Close windows showing private information before starting an AI session.
- Voice recognition and the microphone test use local audio processing; AI voice-chat turns send recognized text and screenshots to the selected provider.
- Physical input interrupts active automation during monitored phases. Monitoring pauses for normal interaction during action review, listening and speech playback; the dedicated stop controls remain available.
- Each proposed action must be reviewed manually. User-defined instructions cannot grant automatic approval.
- Stop prevents further actions but cannot undo actions already performed or retract a request already sent.
- Desktop automation is limited to ordinary Windows desktop sessions. Do not rely on it for elevated applications or secure desktops.

Use a disposable test application for initial automation and inspect every proposed action. The system may misunderstand visual content or generate incorrect suggestions. Do not depend on it for sensitive, irreversible or high-stakes decisions.

## Troubleshooting

| Problem | What to check |
| --- | --- |
| Microphone not listed | Connect the device, click Refresh and check Windows sound settings. |
| Microphone level stays flat | Confirm the selected recording input and desktop microphone permissions in Windows. |
| Meter moves but no words appear | Verify that a matching Windows speech recognition language is installed. |
| Playback is silent | Verify the default audio output device and volume. |
| API request fails | Check the provider, key, model compatibility, account quota and internet connection. |
| Global shortcut does not work | Check for conflicts and choose another shortcut in Settings. |
| An automation session stops unexpectedly | Check whether physical input or a display configuration change interrupted the run. |
| Executable fails to launch | Use a compatible x64 Windows environment; inspect and build the source if necessary. |

The .NET runtime bundle does not install Windows speech language packs.

## Contributing

Contributions are welcome. Improvements may include accessibility, reliability, test coverage, documentation, provider compatibility and Windows-specific bug fixes.

1. Check existing [issues](../../issues) to avoid duplicate reports.
2. Fork the repository and create a descriptive feature or fix branch.
3. Make focused changes and add or update checks wherever appropriate.
4. Run the offline checks and test affected behaviors on Windows.
5. Submit a pull request explaining the change, its purpose, testing performed and any known limitations.

For bug reports, include your Windows version, relevant app revision, reproduction steps, expected behavior and observed behavior. Remove private information, API keys and sensitive screenshots from all submissions.

Report vulnerabilities involving credentials or private data privately to the maintainer rather than posting exploitable details in a public issue.

## Project status and roadmap

DebaDive is an evolving desktop assistant. Potential future improvements include:

- Broader microphone and speech-language compatibility testing.
- Windows release testing across display layouts and scaling configurations.
- More automated integration and regression checks.
- Accessibility, clearer error reporting and onboarding improvements.
- Improved release packaging and independent verification.

These are prospective improvements, not claims of already implemented functionality or committed delivery dates.

## Maintainer

**Debayan Chakraborty** — project author and primary maintainer.

- GitHub: [Debayan407](https://github.com/Debayan407)
- Repository: [DebaDive](https://github.com/Debayan407/DebaDive)

## License

See the repository's `LICENSE` file for the terms governing DebaDive's original source code. Third-party components, including .NET, System.Speech and NAudio, are subject to their respective licenses and notices. Preserve applicable third-party license and attribution files when redistributing builds.

DebaDive is an independent project and is not affiliated with or endorsed by Microsoft, OpenAI or Google.
