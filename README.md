# Warehouse Safety Training Simulation

By: Manish Kumar Beck

This is a take-home assignment submission for the Unity Developer role, demonstrating skills in Unity 3D, modular architecture, and LMS integration.

---

## Quick Links

Live WebGL Build: https://broken-bits.itch.io/warehouse-demo  
Desktop (.exe) Build: https://drive.google.com/drive/folders/1ijC7uCQOCru4ZTSNGyWzaDbFvwgjBbZW?usp=sharing  
Source Code (GitHub): https://github.com/ManishKumarBeck/Warehouse_Safety_Training_Simulation.git

---

## Features

- Two-scene flow: A classroom briefing followed by a warehouse simulation  
- Interactive 3D inspection: Hover to glow, select to inspect, and rotate objects 360 degrees  
- Live UI systems: Real-time progress bar and a 5-minute timer for user engagement  
- Dynamic task management: UI checklist in Scene 1 and timed item collection task in Scene 2  
- Quiz and completion: Four-question quiz with pass/fail logic leading to a completion certificate  
- Avatar guidance: Contextual voice and visual instructions provided by an avatar  
- Mock LMS/SCORM integration: Demonstrates architecture for SCORM/xAPI communication through a C# to JavaScript bridge

---

## Build Instructions

1. Clone this repository  
2. Open the project in Unity Hub using Unity Editor version 6000.0.
3. In the Project window, navigate to `_Project/_Scenes/` and open `Scene_01_Classroom`  
4. Press Play in the editor

---

## Implementation Summaries

### SCORM/xAPI Implementation

LMS integration is implemented via a C# to JavaScript bridge.

**LMSManager.cs (C#):**  
A persistent singleton using `[DllImport("__Internal")]` to call external JavaScript functions.  
Handles C# events such as `OnProgressUpdated` and `OnQuizPassed` to trigger LMS updates.

**MyLMSBridge.jslib (JavaScript):**  
Located in `Assets/Plugins/WebGL`, this file contains the JavaScript functions used by the bridge.

**Mock API:**  
Implements a simplified connection for demonstration.  
Logs all LMS interaction calls to the browser console (e.g., `LMS BRIDGE: Setting progress to 22%`) for verification.

**Functions Implemented:**  
- JS_InitializeLMS()  
- JS_SetProgress(float progress)  
- JS_SetScore(int raw, int min, int max)  
- JS_SetCourseCompleted()

---

## Git Workflow

- Develop Branch: Core integration branch containing all merged work  
- Feature Branches: Modules built in branches such as `feature/Scen1`.
- Pull Requests: Each feature merge simulated via pull requests to the develop branch

---

## Known Issues / Limitations

- LMS integration is a mock demonstration only and does not communicate with a real LMS  
- The scene 2 player controller is basic first person contoller.
- Placeholder visual assets and primitives are used for simplicity  
- Placeholder audio files and Images are used; for the `AvatarGuide` and `SceneAudioManager` scripts 
