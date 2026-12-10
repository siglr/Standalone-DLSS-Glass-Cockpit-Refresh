from pathlib import Path
import subprocess
from signed_fixture import ROOT, compile_cs

work = ROOT / 'build/private-v11'
work.mkdir(parents=True, exist_ok=True)
runner = work / 'v11_settings_tests.exe'
compile_cs(runner, ROOT / 'tests/v11_settings_tests.cs', ROOT / 'standalone/WsgTheme.cs', ROOT / 'tools/GlassSettingsPanel.cs')
subprocess.run([str(runner)], check=True, timeout=30)
