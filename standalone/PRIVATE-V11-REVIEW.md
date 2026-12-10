# Private v1.0.2.17 review

- New controls for the unchanged official IFreemz v1.1.x engine: Painted screens (default on), toggle fix and toggle green tint hotkeys. Existing settings-window shortcut remains separate, both action shortcuts can be disabled, and duplicate bindings are rejected. Controls are hidden for older engines; no configuration changes merely from opening Settings.
- Existing offline bundle remains unchanged (v1.0.2); normal online installation defaults to latest official release. The v1.1.1 release was discovered through the actual release API, and both asset hashes were verified through the app's existing official download logic.
- Official standalone v1.1.1 was installed, updated and removed in an inert dummy directory. INI and separate OFXR settings preserved. No actual MSFS or headset installation touched.
- Tests: 192 checkbox painting cases; 75 official engine operations and UI self-test; 50 mode operations and add-on UI self-test; signed private development ZIP install/uninstall; dedicated v1.1 settings test. All passed. No manual Windows DPI or actual in-sim rendering/performance validation. No published update or production signing.
- Build: build/official-engine/Standalone-DLSS-Glass-Cockpit-Refresh-test.zip (private signing only; automatic app updates disabled).
