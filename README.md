![SungDevX — VRChat Toolkit](docs/media/banner.svg)

**Sung Project Cleaner 1.0.0** · Unity Editor · [MIT](LICENSE)

[Download / Descargar .unitypackage](https://github.com/SungDevX/Sung-VRChat-Toolkit/releases/download/v1.0.0/SungProjectCleaner-1.0.0.unitypackage) · [Guía técnica](docs/ProjectCleaner.md) · [Feedback / Comentarios](https://github.com/SungDevX/Sung-VRChat-Toolkit/issues/new/choose)

## Español

Encuentra archivos grandes y duplicados, revisa dependencias y audita la escena activa en Unity. Los análisis son de solo lectura. Para retirar un recurso debes confirmar la operación después de crear una copia verificada.

**Sin Unity** · [Demo interactiva](docs/demo.html). Descarga el HTML con **Download raw file** y ábrelo en tu navegador. Cambia el último dígito de C para comprobar cómo se agrupan los textos. Funciona sin conexión.

### Tu primera prueba sin usar un mundo real

1. Abre un proyecto vacío de Unity. En **Assets > Import Package > Custom Package**, importa los seis scripts del paquete. Espera a que termine la compilación. No necesitas el SDK de VRChat.
2. En la carpeta **Assets**, crea un archivo de texto llamado **A.txt** con el contenido **SUN1**. Duplica el archivo dos veces y llama a las copias **B.txt** y **C.txt**. En C cambia solo el último dígito a **2** y guarda con la misma codificación.
3. Vuelve a Unity. Abre **Tools > Sung Toolkit > Duplicate Scanner** y pulsa **Scan / Escanear**.
4. Busca **A.txt** y **B.txt** en el mismo grupo. **C.txt** debe quedar fuera de ese grupo aunque tenga el mismo tamaño. No hace falta retirar nada.

¿Obtuviste ese resultado? [Cuéntanos cómo fue la prueba](https://github.com/SungDevX/Sung-VRChat-Toolkit/issues/new?template=first-scan.md). El formulario es público. Evita rutas locales, capturas con datos personales y archivos del mundo.

**Antes de usar la limpieza**, guarda una copia externa. Dos archivos idénticos pueden tener GUID o ajustes de importación distintos. Las referencias dinámicas pueden pasar inadvertidas. Consulta la [guía de respaldo y restauración](docs/ProjectCleaner.md).

## English

Find large files and exact duplicates, inspect dependencies and audit the active Unity scene. Scans are read-only. Removing an asset requires a verified backup and individual confirmation.

**Without Unity** · [Interactive demo in Spanish](docs/demo.html). Select **Download raw file** and open the HTML locally. Change C to SUN1 to match all three texts. No internet connection is needed.

### Try it in an empty project

1. Import all six scripts via **Assets > Import Package > Custom Package**. Wait for compilation. No VRChat SDK is required.
2. In **Assets**, create **A.txt** containing **SUN1**. Duplicate it as **B.txt** and **C.txt**. In C, change only the last digit to **2** and preserve the encoding.
3. In Unity, open **Tools > Sung Toolkit > Duplicate Scanner** and click **Scan / Escanear**.
4. A and B should appear together. C should stay out of that group despite having the same size. No removal is needed.

[Share your result](https://github.com/SungDevX/Sung-VRChat-Toolkit/issues/new?template=first-scan.md) or [report a bug](https://github.com/SungDevX/Sung-VRChat-Toolkit/issues/new?template=bug.md). Reports are public. Omit local paths, private assets and personal data.

**Before cleanup**, save an external backup. Identical files can have different GUIDs or import settings. Dynamic references can be missed. Keep the original folder and local SungCleanerBackups directory for restoration.

## Validation / Validación

Unity 2022.3.22f1 on Windows · VRChat SDK Worlds 3.10.5 · Windows x64 and Android editor targets. No physical Quest or VRChat client testing. [Repeat the duplicate test / Repetir la prueba](Tests/README.md).
