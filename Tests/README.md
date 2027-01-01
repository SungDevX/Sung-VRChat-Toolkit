# FirstScan

Use a disposable empty Unity project. Import the release package **before** copying the test. Wait for compilation, then copy [FirstScan.cs](FirstScan.cs) to `Assets/Editor/FirstScan.cs`. Create an empty file named `DisposableCleanerTest` beside the Assets folder and close the editor.

En un proyecto vacío desechable, importa el paquete **antes** de copiar la prueba. Espera a que compile y copia [FirstScan.cs](FirstScan.cs) a `Assets/Editor/FirstScan.cs`. Crea un archivo vacío llamado `DisposableCleanerTest` junto a la carpeta Assets y cierra el editor.

```text
Unity.exe -batchmode -nographics -quit -projectPath "<project>" -executeMethod FirstScan.Run -logFile "<log>"
```

Expect exit code 0 and `FIRST SCAN PASS`. The test leaves three small text files in a unique folder under Assets. It checks the scanner directly, without simulating clicks or invoking cleanup.

Busca el código de salida 0 y `FIRST SCAN PASS`. La prueba deja tres archivos de texto en una carpeta nueva dentro de Assets. Comprueba el detector directamente, sin simular clics ni ejecutar la limpieza.
