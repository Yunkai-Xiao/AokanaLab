"""Build the public RFQ site with only its intended demo assets."""
from pathlib import Path
from shutil import copyfile
from zipfile import ZIP_DEFLATED, ZipFile

site = Path(__file__).resolve().parent
report = site.parents[1] / "reports" / "RFQ-Intake"
validation = report / "Validation"
buyer = validation / "Buyer package"
dist = site / "dist"
dist.mkdir(exist_ok=True)
(dist / "demo").mkdir(exist_ok=True)
for name in ("index.html", "site.css", "rear-plate.png", "mark.svg"):
    copyfile(site / name, dist / name)
copyfile(report / "Start-Demo.html", dist / "demo" / "index.html")
copyfile(report / "Third-party notices.txt", dist / "notices.txt")
copyfile(buyer / "LICENSE", dist / "drawing-license.txt")
with ZipFile(dist / "frame-blank-case.zip", "w", ZIP_DEFLATED) as archive:
    for name in ("01 - Frame blank inquiry.eml", "02 - Confirmed model units.eml",
                 "MK3-front-plate.dxf", "MK3-rear-plate.dxf", "LICENSE"):
        archive.write(buyer / name, name)
    for name in ("02 - Reviewed intake.xlsx", "03 - Buyer clarification draft.eml"):
        archive.write(validation / name, "Example outputs/" + name)
    archive.write(site / "case-notes.txt", "Start here.txt")
