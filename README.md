Mini Windows OS (C# WinForms)
I built this project to challenge myself beyond basic single-form apps. Instead of making separate standalone tools, I wanted to build a small desktop environment in **C# (.NET Windows Forms)** where multiple apps run inside one main shell, share a virtual file system, and communicate with each other—all without relying on third-party UI libraries.
What's Inside

- **Desktop Shell:** The main workspace that hosts all the apps inside a single window (`TopLevel = false`), complete with a Start Menu and cross-app launching.
- **File Explorer & System Save Dialog:** A virtual folder system powered by custom `#//#` metadata files. Double-clicking a text file opens it directly in Word, double-clicking an image opens it in Paint, and apps share a reusable Save dialog (`frmSave`) that filters file extensions using bitwise flags.
- **Word Processor:** A paginated text editor built on top of a single continuous `RichTextBox`. Instead of splitting text across multiple boxes (which breaks selection and Undo/Redo), it detects page overflow and overlays background gap panels to create real visual page breaks, alongside bitwise font styling (Bold, Italic, Underline).
- **Chrome Browser:** A multi-tab browser powered by `WebView2` with smart URL-vs-search detection.
- **Clock & Calculator:**
    - **Alarm:** Uses binary search insertion to keep alarms sorted and sets a single timer to wake up at the exact millisecond of the next alarm rather than polling every second, plus bitwise weekday flags.
    - **Stopwatch & Timer:** Built with `System.Diagnostics.Stopwatch` for accurate lap timing and a countdown timer with progress tracking.
    - **Calculator:** Full keyboard-supported calculator (`KeyPreview`).
- **Paint Studio:** Freehand drawing canvas with live shape previews (Line, Rectangle, Ellipse),  color dialog, brush sizing, and image saving/loading.

Screenshots
<img width="1280" height="970" alt="WordApp" src="https://github.com/user-attachments/assets/9fc11cf8-3779-4a1d-bac9-54dccb440082" />
<img width="1280" height="923" alt="Browser App" src="https://github.com/user-attachments/assets/ece2ecee-227d-4e55-a2af-01977d85c2e0" />
<img width="1280" height="1024" alt="Clock (Alarms)" src="https://github.com/user-attachments/assets/0a940e0c-d0d7-4797-bb1c-2d6346afa63f" />


- **Language:** C#
- **Framework:** .NET Windows Forms (WinForms)
- **Browser Engine:** Microsoft Edge WebView2
- **Key Concepts Used:** Event-driven programming, bitwise flags & masks, binary search priority lists, GDI+ drawing, and custom file-system metadata parsing.

Running the Project Locally

1. Clone or download this repository.
2. Open `Mini OS Project.slnx  in Visual Studio Visual Studio 2022 (17.13+) or Visual Studio 2026`.
3. Make sure the `Microsoft.Web.WebView2` NuGet package is restored.
4. Make sure the `Storage` folder is set to **Copy if newer** in its file properties so the virtual File Explorer loads properly.
5. Press **F5** to build and run.
