# Sung Project Cleaner 1.0.0

Importa los seis scripts del paquete [SungProjectCleaner-1.0.0.unitypackage](https://github.com/SungDevX/Sung-VRChat-Toolkit/releases/download/v1.0.0/SungProjectCleaner-1.0.0.unitypackage) desde **Assets > Import Package > Custom Package**. Como alternativa, copia toda la carpeta `Assets/SungToolkit/Editor` en una copia de tu proyecto. Abre **Tools > Sung Toolkit > Project Cleaner**. No requiere el SDK de VRChat. Guarda escenas y recursos antes de empezar y conserva un respaldo externo del proyecto.

## Cambios desde la alfa

El panel enlaza los analizadores existentes y añade **Backup and Restore**. Los análisis siguen siendo de solo lectura. **Audit Active Scene** conserva su menú independiente.

- **Scan project** suma tamaños lógicos de Assets, Packages, ProjectSettings, Library, Temp, Logs y obj. Muestra los 50 archivos mayores. Omite enlaces y cuenta errores de acceso. El total puede variar mientras Unity escribe.
- **Duplicates** compara archivos de Assets por tamaño y SHA-256. Dos archivos idénticos pueden tener distintos GUID y ajustes de importación.
- **Dependencies** calcula dependencias de escenas, prefabs y otras raíces protegidas. Un candidato puede seguir en uso. Comprueba cargas dinámicas, Udon, scripts, paquetes y referencias externas. Los análisis son síncronos y pueden tardar.

## Copia, retirada y restauración

1. Selecciona en Project un archivo guardado dentro de Assets. Se admiten texturas PNG, JPG/JPEG, TGA, PSD, EXR y HDR, materiales MAT y audio WAV, OGG, MP3 y AIFF. No se procesan carpetas ni lotes.
2. **Solo copia** guarda el archivo, su .meta y un registro con ruta, GUID y hashes SHA-256 en `SungCleanerBackups/` en la raíz del proyecto. Excluye esta carpeta del control de versiones al instalar en otro proyecto. Usa solo copias locales de confianza. Los hashes detectan daños accidentales, no autentican el registro.
3. **Copiar y revisar retirada** crea otra copia verificada y pide confirmación individual. Cancelar conserva la copia. Se bloquean rutas protegidas, enlaces, cambios de contenido o metadatos, escenas modificadas y dependencias directas detectadas en Assets o Packages. Unity envía el recurso a la papelera. No hay eliminación automática ni reasignación de referencias. Las copias consumen espacio en disco.
4. **Actualizar copias** muestra la ruta y el identificador con fecha UTC. Confirma **Restaurar** para recuperar el archivo y su .meta en la carpeta original existente. La operación rechaza conflictos de ruta o GUID. Si se interrumpe la escritura, conserva la copia y revisa posibles archivos parciales antes de reintentar. No sobrescribe archivos existentes.

## Validación

Prueba de integración superada en Windows con Unity 2022.3.22f1, en un proyecto desechable sin SDK. Se ejecutaron los tres análisis y la auditoría de escena. Se verificaron el rechazo de rutas ascendentes, Resources, referencias desde materiales, conflictos de destino y copias dañadas, además de la retirada y restauración de un PNG con su GUID en la misma sesión.

Para repetir, crea un proyecto vacío desechable con los módulos de audio y física, instala la herramienta, copia `Tests/CleanerTests.cs` en `Assets/SungToolkit/Editor` y crea un archivo vacío `DisposableCleanerTest` en la raíz. Con el editor cerrado ejecuta:

```
Unity.exe -batchmode -nographics -quit -projectPath "<proyecto>" -executeMethod CleanerTests.Run -logFile "<registro>"
```

Busca `CLEANER PASS` y código de salida 0. La prueba crea recursos sintéticos, usa la papelera y deja copias de prueba. No la ejecutes en proyectos de producción.

## Validación con VRChat

En una copia desechable del mundo instala ambos archivos de Tests en la misma carpeta Editor y crea el marcador anterior. Define la variable de entorno `SUNG_TEST_SCENE` con la ruta de una escena guardada relativa al proyecto. Por defecto se usa `Assets/Scenes/VRCDefaultWorldScene.unity`. Ejecuta el comando anterior con `-executeMethod WorldCheck.Run` y añade `-buildTarget Win64` o `-buildTarget Android`. Comprueba el registro de auditoría antes y durante la prueba y busca `WORLD PASS`. Se comparan los hashes de las dependencias bajo Assets y sus metadatos. Solo se retira un PNG generado para la prueba.

Entorno de referencia en Windows con Unity 2022.3.22f1, VRChat SDK Worlds 3.10.5 y UdonSharp. Aproximadamente 517 MB en Assets y 21 componentes UdonBehaviour en la escena. Duraciones de la prueba completa sin la importación inicial del proyecto.

| Destino del editor | Archivos comprobados con sus .meta | Tiempo |
| --- | ---: | ---: |
| Windows x64 | 305 | 14,9 s |
| Android | 305 | 11,2 s |

Ambas ejecuciones finalizaron con código 0. La escena de prueba tenía un script ausente, detectado también en la auditoría inicial de Android. El archivo de escena coincidió con el original. No se validaron los diálogos interactivos, la cancelación, archivos inaccesibles ni el rendimiento en proyectos de varios GB. Estas pruebas de editor no cubren la ejecución en el cliente de VRChat ni en un visor Quest.

SHA-256 del paquete de Unity

`37a05bd85202749911e667d5910f47a7db536b7d54f1eac50a479da873fbe20c`
