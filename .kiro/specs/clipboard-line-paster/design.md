# Design Document: Clipboard Line Paster

## Overview

The Clipboard Line Paster is a C# WPF application that intercepts Ctrl+V globally and pastes multi-line clipboard content one line at a time. The application consists of three main components: a clipboard processor that reads and splits content, a keyboard interceptor that captures Ctrl+V globally, and a UI layer that displays progress and provides Start/Stop controls.

The architecture uses a state machine pattern with two states: Active Mode (intercepting Ctrl+V) and Disabled Mode (normal behavior). A floating window displays the current line number and total lines, and can be dragged to a new position.

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    Main Window (WPF)                    │
│  ┌──────────────────────────────────────────────────┐   │
│  │  Floating Window (Always on Top)                 │   │
│  │  ┌────────────────────────────────────────────┐  │   │
│  │  │ Status Display: "Line X / Y" or "Stopped"  │  │   │
│  │  │ [Start Button] [Stop Button]                │  │   │
│  │  └────────────────────────────────────────────┘  │   │
│  └──────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────┘
         │                    │                    │
         ▼                    ▼                    ▼
┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐
│ Clipboard        │ │ Keyboard         │ │ Feature          │
│ Processor        │ │ Interceptor      │ │ Controller       │
│                  │ │                  │ │                  │
│ - Read content   │ │ - Register       │ │ - Manage state   │
│ - Split lines    │ │   Ctrl+V hook    │ │ - Coordinate    │
│ - Store lines    │ │ - Intercept      │ │   components    │
│                  │ │   keystrokes     │ │ - Persist config │
└──────────────────┘ └──────────────────┘ └──────────────────┘
         │                    │                    │
         └────────────────────┴────────────────────┘
                      │
                      ▼
         ┌──────────────────────────┐
         │ Configuration Manager    │
         │ - Save/load settings     │
         │ - Window position        │
         │ - Feature state          │
         └──────────────────────────┘
```

## Components and Interfaces

### 1. Clipboard Processor

**Responsibility**: Read clipboard content and split into lines

**Key Methods**:
- `ReadClipboard()`: Returns current clipboard content as string
- `SplitLines(content: string)`: Returns List<string> of non-empty lines
- `GetLineCount()`: Returns total number of lines

**Implementation Notes**:
- Use `System.Windows.Forms.Clipboard` for clipboard access
- Split by `\r\n` and `\n` to handle different line endings
- Filter out empty lines and lines with only whitespace
- Handle clipboard access exceptions gracefully

### 2. Keyboard Interceptor

**Responsibility**: Globally intercept Ctrl+V and route to paster

**Key Methods**:
- `RegisterHotkey()`: Register Ctrl+V global hotkey
- `UnregisterHotkey()`: Unregister hotkey on shutdown
- `OnHotkeyPressed()`: Called when Ctrl+V is pressed
- `SetInterceptionEnabled(enabled: bool)`: Enable/disable interception

**Implementation Notes**:
- Use P/Invoke to `RegisterHotKey` and `UnregisterHotKey` from user32.dll
- Use `WndProc` override to receive hotkey messages
- When interception is disabled, allow Ctrl+V to pass through normally
- Handle registration failures with retry logic

### 3. Paster

**Responsibility**: Simulate pasting the current line to the active window

**Key Methods**:
- `PasteCurrentLine()`: Paste current line to active window
- `GetActiveWindow()`: Get handle to currently focused window
- `SimulateKeyPress()`: Simulate keyboard input

**Implementation Notes**:
- Use `GetForegroundWindow()` to get active window
- Use `SendInput()` P/Invoke to simulate keyboard input
- Copy current line to clipboard temporarily
- Simulate Ctrl+V to paste
- Restore original clipboard content after paste

### 4. Line Counter

**Responsibility**: Track current line position and handle cycling

**Key Methods**:
- `Initialize(totalLines: int)`: Set total lines and reset to 1
- `GetCurrentLine()`: Return current line number (1-indexed)
- `GetCurrentLineText()`: Return text of current line
- `Advance()`: Move to next line, cycling at end
- `GetTotalLines()`: Return total number of lines

**Implementation Notes**:
- Maintain current position as 0-indexed internally
- Expose as 1-indexed to UI
- Cycle when reaching end: `(currentIndex + 1) % totalLines`

### 5. Feature Controller

**Responsibility**: Coordinate all components and manage state

**Key Methods**:
- `Start()`: Enter Active Mode, read clipboard, initialize counter
- `Stop()`: Exit Active Mode, restore normal behavior
- `OnCtrlVPressed()`: Handle Ctrl+V press (called by interceptor)
- `IsActive()`: Return current state
- `GetStatus()`: Return status string for UI

**Implementation Notes**:
- Implement state machine: Disabled ↔ Active
- Coordinate clipboard read, line counter init, and UI update on Start
- Coordinate line advance and UI update on each paste
- Handle errors and log them

### 6. Configuration Manager

**Responsibility**: Persist and restore application settings

**Key Methods**:
- `SaveWindowPosition(x: int, y: int)`: Save window location
- `LoadWindowPosition()`: Load saved window location
- `SaveFeatureState(isActive: bool)`: Save feature state
- `LoadFeatureState()`: Load saved feature state

**Implementation Notes**:
- Store settings in `%APPDATA%\ClipboardLinePaster\config.json`
- Use JSON serialization for settings
- Provide default values if config doesn't exist
- Handle corrupted config files gracefully

## Data Models

### LineBuffer

```csharp
public class LineBuffer
{
    public List<string> Lines { get; set; }
    public int CurrentIndex { get; set; }
    
    public string GetCurrentLine() => Lines[CurrentIndex];
    public void Advance() => CurrentIndex = (CurrentIndex + 1) % Lines.Count;
    public int GetCurrentLineNumber() => CurrentIndex + 1;
    public int GetTotalLines() => Lines.Count;
}
```

### ApplicationConfig

```csharp
public class ApplicationConfig
{
    public int WindowX { get; set; }
    public int WindowY { get; set; }
    public bool IsFeatureActive { get; set; }
}
```

## Correctness Properties

A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.

### Property 1: Line Splitting Preserves Content

*For any* multi-line clipboard content, splitting by newlines and then joining with newlines should produce equivalent content (round-trip property).

**Validates: Requirements 1.2**

### Property 2: Line Counter Cycles Correctly

*For any* line buffer with N lines, advancing N times should return to line 1 (cycling behavior).

**Validates: Requirements 2.5**

### Property 3: Status Display Format

*For any* active line buffer, the status display should match the format "Line X / Y" where X is between 1 and Y, and Y equals the total lines.

**Validates: Requirements 1.4, 3.3**

### Property 4: Active Mode Intercepts Ctrl+V

*For any* keystroke when in Active Mode, Ctrl+V should be intercepted and not passed to the system.

**Validates: Requirements 2.1, 2.2**

### Property 5: Disabled Mode Allows Ctrl+V

*For any* keystroke when in Disabled Mode, Ctrl+V should pass through to the system normally.

**Validates: Requirements 4.3**

### Property 6: Window Position Persistence

*For any* window position, saving and then loading should restore the same position.

**Validates: Requirements 3.6**

### Property 7: State Transition Consistency

*For any* state transition (Start or Stop), the feature state and UI display should be consistent.

**Validates: Requirements 4.1, 4.2, 4.5**

### Property 8: Empty Clipboard Handling

*For any* empty or whitespace-only clipboard content, the application should handle it gracefully without crashing.

**Validates: Requirements 6.4**

## Error Handling

### Clipboard Access Errors

- **Scenario**: Clipboard is locked or inaccessible
- **Handling**: Log error, show notification to user, remain in current state
- **Recovery**: User can retry by clicking Start again

### Hotkey Registration Failures

- **Scenario**: Ctrl+V hotkey registration fails (e.g., already registered by another app)
- **Handling**: Log error, attempt to re-register after delay
- **Recovery**: If persistent, notify user and disable feature

### Active Window Lookup Failures

- **Scenario**: Cannot determine which window has focus
- **Handling**: Log error, do not attempt paste
- **Recovery**: User can try again, or switch to target window and retry

### Configuration File Corruption

- **Scenario**: Config file is corrupted or unreadable
- **Handling**: Log error, use default values
- **Recovery**: Application continues with defaults, user can reconfigure

## Testing Strategy

### Unit Tests

Unit tests verify specific examples and edge cases:

1. **Line Splitting Tests**
   - Test splitting multi-line content with different line endings (\r\n, \n)
   - Test filtering empty lines
   - Test single-line content (should not activate)
   - Test whitespace-only lines

2. **Line Counter Tests**
   - Test initialization to line 1
   - Test advancement through all lines
   - Test cycling back to line 1
   - Test status string format

3. **State Machine Tests**
   - Test Start button transitions to Active Mode
   - Test Stop button transitions to Disabled Mode
   - Test UI updates on state change

4. **Configuration Tests**
   - Test saving and loading window position
   - Test handling corrupted config files
   - Test default values when config missing

### Property-Based Tests

Property-based tests verify universal properties across many generated inputs:

1. **Property 1: Line Splitting Round Trip**
   - Generate random multi-line strings
   - Split and rejoin
   - Verify content is equivalent

2. **Property 2: Line Counter Cycling**
   - Generate random line counts (2-100)
   - Advance N times
   - Verify position returns to 1

3. **Property 3: Status Display Format**
   - Generate random line positions and totals
   - Verify status matches "Line X / Y" format
   - Verify X is in range [1, Y]

4. **Property 4: Active Mode Interception**
   - Generate random keystroke sequences
   - Verify Ctrl+V is intercepted in Active Mode
   - Verify other keys pass through

5. **Property 5: Disabled Mode Pass-Through**
   - Generate random keystroke sequences
   - Verify Ctrl+V passes through in Disabled Mode
   - Verify system clipboard is used

6. **Property 6: Window Position Persistence**
   - Generate random window positions
   - Save and load
   - Verify positions match

7. **Property 7: State Transition Consistency**
   - Generate random state transitions
   - Verify feature state matches UI display
   - Verify no inconsistent states

8. **Property 8: Empty Content Handling**
   - Generate empty and whitespace-only strings
   - Verify no exceptions thrown
   - Verify graceful degradation

### Test Configuration

- Minimum 100 iterations per property test
- Each property test tagged with: `Feature: clipboard-line-paster, Property N: [description]`
- Unit tests focus on specific examples and edge cases
- Property tests focus on universal correctness across all inputs
