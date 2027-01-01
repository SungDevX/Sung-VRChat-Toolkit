# Sung Project Cleaner — 0.1.0 Alpha

Experimental Unity Editor storage scanner. No VRChat SDK dependency. Not yet tested in Unity.

## Installation / Instalación
Copy `Assets/SungToolkit/Editor/ProjectCleanerWindow.cs` into the same path in a disposable Unity project. Wait for compilation. Open **Tools > Sung Toolkit > Project Cleaner** and click Scan project.

Copia el script en la misma ruta de un proyecto de prueba. Espera la compilación y abre Tools > Sung Toolkit > Project Cleaner.

## Scope / Alcance
Reports logical file sizes in Assets, Packages, ProjectSettings, Library, Temp, Logs and obj, plus the 50 largest files. Skips reparse points and reports inaccessible entries. Other folders are not included. Sizes are not estimates of reclaimable space. Results can change while Unity writes files. The scan is synchronous and may briefly block the editor.

Solo lectura: no borra, mueve ni modifica archivos. No identifica recursos inutilizados ni duplicados todavía. No garantiza compatibilidad con Quest.

## Manual validation (pending)
- Compile in a supported VRChat Unity version using a disposable project.
- Compare totals with known test files in Assets.
- Check empty folders, inaccessible files and cancellation on a large project.
- Confirm scene and asset contents remain unchanged.
- Record Unity version, OS, elapsed time and any errors before declaring support.

## Roadmap
Duplicate detection by content hash; dependency analysis with explicit uncertainty; backup and restore; reviewed cleanup. No automatic deletion.
