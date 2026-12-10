using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;

internal static class V11SettingsTest
{
    static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
    }

    [STAThread]
    static void Main()
    {
        string path = Path.Combine(Path.GetTempPath(), "glass-v11-" + Guid.NewGuid() + ".ini");
        try {
            File.WriteAllText(path, "[hotkeys]\r\nfuture_key=KeepMe\r\n[experimental]\r\npainted_screens=0\r\n");
            var original = File.ReadAllText(path);
            using (var panel = new GlassSettingsPanel(() => path)) {
                var type = panel.GetType();
                var fields = BindingFlags.NonPublic | BindingFlags.Instance;
                var save = type.GetMethod("SaveActionShortcut", fields);
                var read = type.GetMethod("ReadActionShortcut", fields);
                var switches = (Dictionary<string, CheckBox>)type.GetField("switches", fields).GetValue(panel);
                var painted = switches["painted_screens"];
                Check(!GlassSettingsPanel.SupportsVersion("1.0.4") && GlassSettingsPanel.SupportsVersion("1.1.0") &&
                    GlassSettingsPanel.SupportsVersion("2.0.0") && !GlassSettingsPanel.SupportsVersion(null), "Version gating");
                panel.RefreshValues(true);
                save.Invoke(panel, new object[] { "fix_on_off", "Ctrl+5" });
                Check(File.ReadAllText(path) == original, "Old engines must not write new keys");
                panel.SupportsV11 = true;
                panel.RefreshValues(true);
                Check(!painted.Checked && File.ReadAllText(path) == original, "Read saved settings without writes");
                Check((string)read.Invoke(panel, new object[] { "fix_on_off" }) == "Ctrl+Shift+F9", "Default shortcut");
                painted.Checked = true;
                Check(File.ReadAllText(path).Contains("painted_screens=1"), "Painted screens writes its setting");
                save.Invoke(panel, new object[] { "fix_on_off", "Ctrl+5" });
                save.Invoke(panel, new object[] { "green_tint", "None" });
                Check((string)read.Invoke(panel, new object[] { "fix_on_off" }) == "Ctrl+5" &&
                    (string)read.Invoke(panel, new object[] { "green_tint" }) == "None", "Shortcut round-trip and disable");
                try {
                    save.Invoke(panel, new object[] { "green_tint", "Ctrl+5" });
                    throw new Exception("Duplicate shortcut accepted");
                } catch (TargetInvocationException e) {
                    Check(e.InnerException is ArgumentException, "Duplicate shortcut rejection");
                }
                panel.RefreshValues(false, true);
                save.Invoke(panel, new object[] { "fix_on_off", "Pause" });
                Check((string)read.Invoke(panel, new object[] { "fix_on_off" }) == "Ctrl+5", "Read-only write protection");
                Check(File.ReadAllText(path).Contains("future_key=KeepMe"), "Preserve unknown keys");
                Console.WriteLine("PASS version gating, read-only, defaults, painted screens, shortcuts, conflict and unknown settings preservation");
            }
        } finally { File.Delete(path); }
    }
}
