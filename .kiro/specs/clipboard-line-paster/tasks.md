# Implementation Plan: Clipboard Line Paster

## Overview

This implementation plan breaks down the Clipboard Line Paster into discrete coding tasks. The approach builds from core components (clipboard processor, line counter) through keyboard interception and UI, then integrates everything together. Each task includes property-based tests to verify correctness properties.

## Tasks

- [ ] 1. Set up project structure and core data models
  - Create WPF project with .NET 8.0 target
  - Define `LineBuffer` class with line storage and cycling logic
  - Define `ApplicationConfig` class for settings persistence
  - Set up logging infrastructure
  - _Requirements: 1.2, 1.3_

- [ ] 2. Implement Clipboard Processor component
  - [ ] 2.1 Create ClipboardProcessor class with ReadClipboard() and SplitLines() methods
    - Read from System.Windows.Forms.Clipboard
    - Handle \r\n and \n line endings
    - Filter empty and whitespace-only lines
    - _Requirements: 1.1, 1.2_
  
  - [ ]* 2.2 Write property test for line splitting round trip
    - **Property 1: Line Splitting Preserves Content**
    - **Validates: Requirements 1.2**
    - Generate random multi-line strings, split and rejoin, verify equivalence

- [ ] 3. Implement Line Counter component
  - [ ] 3.1 Implement LineBuffer class with cycling logic
    - Initialize with line list
    - Implement GetCurrentLine(), Advance(), GetCurrentLineNumber()
    - Verify cycling: advancing N times returns to line 1
    - _Requirements: 1.3, 2.4, 2.5_
  
  - [ ]* 3.2 Write property test for line counter cycling
    - **Property 2: Line Counter Cycles Correctly**
    - **Validates: Requirements 2.5**
    - Generate random line counts, advance N times, verify return to line 1

- [ ] 4. Implement Keyboard Interceptor component
  - [ ] 4.1 Create KeyboardInterceptor class with P/Invoke hotkey registration
    - Register Ctrl+V global hotkey using RegisterHotKey API
    - Override WndProc to receive hotkey messages
    - Implement UnregisterHotkey() for cleanup
    - Handle registration failures with logging
    - _Requirements: 2.1, 2.2, 5.2_
  
  - [ ]* 4.2 Write property test for active mode interception
    - **Property 4: Active Mode Intercepts Ctrl+V**
    - **Validates: Requirements 2.1, 2.2**
    - Verify Ctrl+V is intercepted and not passed to system in Active Mode
  
  - [ ]* 4.3 Write property test for disabled mode pass-through
    - **Property 5: Disabled Mode Allows Ctrl+V**
    - **Validates: Requirements 4.3**
    - Verify Ctrl+V passes through to system in Disabled Mode

- [ ] 5. Implement Paster component
  - [ ] 5.1 Create Paster class with SimulateKeyPress() and PasteCurrentLine() methods
    - Get foreground window using GetForegroundWindow()
    - Copy current line to clipboard temporarily
    - Use SendInput() to simulate Ctrl+V
    - Restore original clipboard content
    - Handle window lookup failures with logging
    - _Requirements: 2.3, 6.3_

- [ ] 6. Implement Feature Controller component
  - [ ] 6.1 Create FeatureController class with state machine
    - Implement Start() method: read clipboard, initialize counter, enter Active Mode
    - Implement Stop() method: exit Active Mode
    - Implement OnCtrlVPressed() method: paste line, advance counter
    - Implement IsActive() and GetStatus() methods
    - _Requirements: 1.1, 1.5, 2.1, 4.1, 4.2_
  
  - [ ]* 6.2 Write property test for state transition consistency
    - **Property 7: State Transition Consistency**
    - **Validates: Requirements 4.1, 4.2, 4.5**
    - Generate random state transitions, verify feature state matches UI display

- [ ] 7. Implement Configuration Manager component
  - [ ] 7.1 Create ConfigurationManager class with JSON persistence
    - Implement SaveWindowPosition() and LoadWindowPosition()
    - Implement SaveFeatureState() and LoadFeatureState()
    - Store config in %APPDATA%\ClipboardLinePaster\config.json
    - Handle missing or corrupted config files gracefully
    - _Requirements: 3.6, 5.3, 7.1_
  
  - [ ]* 7.2 Write property test for window position persistence
    - **Property 6: Window Position Persistence**
    - **Validates: Requirements 3.6**
    - Generate random positions, save and load, verify positions match

- [ ] 8. Build WPF UI - Floating Window
  - [ ] 8.1 Create MainWindow.xaml with floating window layout
    - Design window with Status Display label and Start/Stop buttons
    - Set window to always-on-top (TopMost = true)
    - Position at top-center of screen initially
    - Make window draggable by title bar
    - _Requirements: 3.1, 3.2, 3.3, 3.4, 4.4_
  
  - [ ] 8.2 Implement MainWindow.xaml.cs code-behind
    - Bind Status Display to FeatureController.GetStatus()
    - Implement Start button click handler
    - Implement Stop button click handler
    - Implement window drag logic
    - _Requirements: 3.1, 3.2, 3.3, 3.4, 4.4_
  
  - [ ]* 8.3 Write property test for status display format
    - **Property 3: Status Display Format**
    - **Validates: Requirements 1.4, 3.3**
    - Generate random line positions and totals, verify status matches "Line X / Y" format

- [ ] 9. Integrate all components
  - [ ] 9.1 Wire FeatureController to KeyboardInterceptor
    - Connect OnCtrlVPressed() callback
    - Connect SetInterceptionEnabled() calls
    - _Requirements: 2.1, 4.1, 4.2_
  
  - [ ] 9.2 Wire FeatureController to Paster
    - Connect PasteCurrentLine() calls
    - Connect error handling
    - _Requirements: 2.3_
  
  - [ ] 9.3 Wire FeatureController to UI
    - Connect status updates to Status Display
    - Connect button clicks to Start/Stop methods
    - _Requirements: 1.4, 3.3, 4.4_
  
  - [ ] 9.4 Wire ConfigurationManager to UI
    - Load window position on startup
    - Save window position on move
    - Load feature state on startup
    - _Requirements: 3.6, 5.3_

- [ ] 10. Implement error handling and edge cases
  - [ ] 10.1 Add error handling for clipboard access failures
    - Wrap clipboard reads in try-catch
    - Log errors and show user notification
    - _Requirements: 6.1_
  
  - [ ] 10.2 Add error handling for hotkey registration failures
    - Implement retry logic with exponential backoff
    - Log errors and disable feature if persistent
    - _Requirements: 6.2_
  
  - [ ] 10.3 Add handling for empty or whitespace-only clipboard content
    - Filter empty lines in ClipboardProcessor
    - Show appropriate status message
    - _Requirements: 6.4_
  
  - [ ]* 10.4 Write property test for empty content handling
    - **Property 8: Empty Clipboard Handling**
    - **Validates: Requirements 6.4**
    - Generate empty and whitespace-only strings, verify no exceptions

- [ ] 11. Checkpoint - Ensure all tests pass
  - Run all unit tests and verify they pass
  - Run all property-based tests with minimum 100 iterations
  - Verify no compilation warnings
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 12. Add application lifecycle management
  - [ ] 12.1 Implement graceful shutdown
    - Unregister global hotkey on close
    - Save window position on close
    - Release all system resources
    - _Requirements: 5.1, 5.2, 5.3, 5.4_
  
  - [ ] 12.2 Add close button to UI
    - Implement close button click handler
    - Trigger graceful shutdown
    - _Requirements: 5.1_

- [ ] 13. Final checkpoint - Ensure all tests pass
  - Run all unit tests and verify they pass
  - Run all property-based tests with minimum 100 iterations
  - Verify application starts and stops cleanly
  - Test manual scenarios: Start, paste multiple lines, Stop
  - Ensure all tests pass, ask the user if questions arise.

## Notes

- Tasks marked with `*` are optional property-based tests and can be skipped for faster MVP
- Each task references specific requirements for traceability
- Checkpoints ensure incremental validation
- Property tests validate universal correctness properties
- Unit tests validate specific examples and edge cases
- All P/Invoke declarations should be in a separate Interop class
- Use dependency injection for component wiring
