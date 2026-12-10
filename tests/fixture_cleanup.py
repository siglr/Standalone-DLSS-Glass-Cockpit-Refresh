"""Remove successful disposable fixtures, retaining failures for diagnosis."""
from pathlib import Path
import shutil
import stat

def linked(path):
    return path.is_symlink() or bool(getattr(path.lstat(), "st_file_attributes", 0) & stat.FILE_ATTRIBUTE_REPARSE_POINT)

def cleanup_fixture(path):
    build = (Path(__file__).resolve().parents[1] / "build").resolve(strict=True)
    target = Path(path).resolve(strict=True)
    if target.parent != build or not target.name.startswith(("installer-tests-", "window-tests-", "standalone-tests-", "update-tests-", "app-update-tests-")):
        raise ValueError(f"Refusing cleanup outside disposable build fixtures: {target}")
    if linked(Path(path)):
        raise ValueError(f"Refusing linked fixture: {path}")
    if any(linked(item) for item in target.rglob("*")):
        raise ValueError(f"Refusing fixture containing links: {target}")
    shutil.rmtree(target)
