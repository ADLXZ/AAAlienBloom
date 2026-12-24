"""Optional entry point for AAAlienOrbit 0.7.7. No files in the host are patched."""
import ctypes
import os
from pathlib import Path
import traceback


def integrate(script, hooks):
    changes = [
        ("$timer.Start()\n$head.Show()\ntry{", "$timer.Start()\n$head.Show()\nwarmBloom\ntry{"),
        ("$head.add_MouseLeftButtonDown({", hooks + "\n$head.add_MouseLeftButtonDown({"),
        ("$script:grabbing=$true", "beginShake\n$script:grabbing=$true"),
        ("$head.add_LocationChanged({place})", "$head.add_LocationChanged({place;trackShake})"),
        ("if([math]::Abs($head.Left-$x)", "if($script:bloomShake){$single.Stop();place;return}\nif([math]::Abs($head.Left-$x)"),
    ]
    for key, replacement in changes:
        if script.count(key) != 1:
            raise RuntimeError("Expected AAAlienOrbit 0.7.7 / incompatible main.py")
        script = script.replace(key, replacement)
    return script


if __name__ == "__main__":
    try:
        import main as host
        folder = Path(__file__).resolve().parent / "Bloom"
        os.environ["ORBIT_BLOOM"] = str(folder / "Bloom.exe")
        host.WIDGET = integrate(host.WIDGET, (folder / "Shake.ps1").read_text(encoding="utf-8-sig"))
        root = host.tk.Tk()
        app = host.FloatOrbit(root, Path(os.environ["LOCALAPPDATA"]) / "OrbitPlaylist")
        root.mainloop()
    except Exception:
        ctypes.windll.user32.MessageBoxW(0, traceback.format_exc(), "Orbit Bloom", 16)
