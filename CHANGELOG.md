# Changelog

## 1.0.1 - 2026-08-06

- Restore the last-used receipt template on the next launch
- Skip malformed or unreadable template files instead of crashing at startup
- Validate imported templates before copying them into the application template folder
- Disable Print and Print Preview when no valid printer is available
- Prevent simultaneous app instances from colliding on receipt-number state
- Keep business identity exclusively in JSON templates instead of compiled model defaults
- Replace structural receipt-layout magic numbers with named constants
- Confirm that logo and signature images are disposed after rendering

## 1.0.0 - 2026-08-06

- Native Windows receipt-entry interface with live four-up sheet preview
- Selectable upper-left, upper-right, lower-left, and lower-right print positions
- Reusable JSON receipt templates and local JSON receipt records
- Optional uploaded e-signature
- Installed-printer selection, print preview, and direct printing
- Printer hard-margin compensation and preview-only cutting guides
- Self-contained Windows build and per-user Inno Setup installer
