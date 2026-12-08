# LetrAR

Aplicación de realidad aumentada para Android que ayuda a jóvenes y adultos a aprender a leer y escribir con palabras de su propio entorno (ODS 4 de la ONU, meta 4.6). Materia: Realidad Virtual, ESCOM.

Equipo: Bautista Coello Alexandra, Flores Cedillo Rubén Antonio, Mánica Quintero Marco Antonio.

> - **Cómo instalarla en el celular, imprimir las cartillas y demostrarla en clase:** [Docs/PRUEBA_EN_CELULAR.md](Docs/PRUEBA_EN_CELULAR.md)
> - **Cómo usar la app paso a paso, con imágenes:** [Docs/GUIA_DE_USO.md](Docs/GUIA_DE_USO.md)
> - **Explicación para la exposición** (problemática, assets, demostración y qué hace cada script): [GUIA_PRESENTACION.md](GUIA_PRESENTACION.md)

## Así se ve

| Inicio | Cartilla en AR | Palabra con 2 cartillas | Lee tu mundo |
|---|---|---|---|
| <img src="Docs/capturas/01_inicio.png" width="190"> | <img src="Docs/capturas/02_cartilla.png" width="190"> | <img src="Docs/capturas/03_palabra.png" width="190"> | <img src="Docs/capturas/05_mundo_silabas.png" width="190"> |

| Reto en Lee tu mundo | Modo lector (camión) | Juego: escucha y toca | Juego: arma la palabra |
|---|---|---|---|
| <img src="Docs/capturas/06_mundo_reto.png" width="190"> | <img src="Docs/capturas/13_lector_leido.png" width="190"> | <img src="Docs/capturas/07_juego.png" width="190"> | <img src="Docs/capturas/10_armar_palabra_avance.png" width="190"> |

Capturas tomadas ejecutando la app en el editor de Unity. La vista de la cámara (mesa con cartillas y letreros) es una escena 3D de prueba porque en la computadora no hay cámara de teléfono; lo que la app dibuja encima es el resultado real del código. Se regeneran con el menú **LetrAR → Tomar capturas para la guía**.

## Contenido

1. [Qué hace LetrAR](#qué-hace-letrar)
2. [Cómo funciona](#cómo-funciona)
3. [Requisitos](#requisitos)
4. [Cómo abrir el proyecto](#cómo-abrir-el-proyecto)
5. [Cómo compilar el APK](#cómo-compilar-el-apk)
6. [Cartillas](#cartillas)
7. [Pruebas](#pruebas)
8. [Estructura del proyecto](#estructura-del-proyecto)
9. [Estado](#estado)
10. [Licencias](#licencias)

## Qué hace LetrAR

La interfaz casi no usa texto: botones grandes con íconos y una voz en español de México que explica todo, porque está pensada para personas que todavía no saben leer.

| Función | Qué hace |
|---|---|
| **Módulo 1: Cartillas** | Apuntas la cámara a una cartilla impresa (MA, PA, SA…). Aparece encima una figura en 3D y la voz dice la sílaba con un ejemplo: "ma… de mano". Si pones varias cartillas juntas, de izquierda a derecha, la app arma la palabra: MA + SA → "ma… sa… masa". |
| **Módulo 2: Lee tu mundo** | Apuntas a cualquier texto real (un letrero, una caja, un cartel) y tocas el botón de capturar. La app reconoce las palabras (sin internet), las separa en sílabas y te deja tocar cada sílaba para escucharla. |
| **Modo lector** | Para usarse en la calle: apuntas a un letrero, el frente de un camión o una etiqueta, tocas el botón rojo y la app **lee en voz alta todo el texto, incluidos los números** ("Aquí dice: ruta 57 indios verdes"). No enseña ni pone retos; solo lee. |
| **Módulo 3: Juego** | "Escucha y toca": la voz dice una sílaba y eliges la correcta entre varias. Cada tercera ronda es "Arma la palabra": arrastras las sílabas en orden para formar la palabra que escuchaste. |
| **Progreso** | Cuenta las sílabas y palabras aprendidas y da insignias. El botón del trofeo dice tu avance en voz alta. Se guarda en el teléfono y se conserva al cerrar la app. |
| **Botón de bocina** | En el inicio repite la explicación de toda la app; en las demás pantallas, la última instrucción. |

## Cómo funciona

- **Realidad aumentada con Vuforia.** En lugar de una base de datos descargada del portal de Vuforia (como en la práctica de la carta con la esfera), las cartillas se registran como *Image Targets* desde código al iniciar la app (`ObserverFactory.CreateImageTarget`). Cada cartilla mide 9 cm de ancho y se pueden rastrear hasta 4 al mismo tiempo.
- **Armado de palabras.** `GestorCartillas` ordena las cartillas visibles por su posición en la pantalla (de izquierda a derecha), junta sus sílabas y busca si forman una palabra del catálogo.
- **Figura de frente y panel de la palabra.** La figura de cada tarjeta se para mirando al celular (no acostada sobre la tarjeta) y se balancea un poco. Abajo de la pantalla sale un panel (`PanelPalabra`) con la miniatura de la figura, la palabra partida en sílabas de colores ("**O** SO — O de oso") y una bocina para volver a oírla. Si juntas tarjetas que forman palabra, el panel muestra la palabra ("**MA** **NO** — ¡Formaste mano!").
- **Reconocimiento de texto (OCR).** Usa Google ML Kit Text Recognition, empaquetado dentro del APK, así que funciona sin internet. Se llama desde Unity por medio de un plugin de Android (`Assets/Plugins/Android/LetrAROcr.androidlib`).
- **Corrección del OCR.** `Core/Corrector.cs` compara cada palabra con una lista de 40 000 palabras del español y su frecuencia (`Resources/Lexico/palabras_es.txt`). Arregla letras que el OCR confunde por su forma (GRACLAS → GRACIAS, I/L/1, O/0), la Ñ que se pierde (SENOR → SEÑOR) y palabras pegadas (YLE → Y LE). Si la palabra ya existe o es un nombre que no conoce, la deja igual.
- **Solo lo que importa.** `Core/Filtro.cs` quita el texto mucho más chico que el más grande de la foto (letras del fondo que no son el letrero al que se apunta) y el ruido que el OCR confunde con letras ("wwwe", "lalala", palabras inexistentes de las que ML Kit no está seguro). Los números se conservan: un número de ruta grande se lee aunque esté en una esquina.
- **Modo lector.** Usa el mismo reconocimiento de texto, pero conserva letras **y números**, ordena las palabras en orden de lectura (renglón por renglón, de izquierda a derecha) y las lee todas en voz alta, sin dividirlas en sílabas.
- **Separación en sílabas.** `Silabificador` aplica las reglas del español: grupos consonánticos inseparables (pr, bl, tr…), dígrafos (ch, ll, rr), diptongos y hiatos. Tiene 42 pruebas automáticas.
- **Voz.** Usa el Text-to-Speech de Android en español de México.
- **Progreso.** Se guarda en un archivo dentro del almacenamiento de la app.

## Requisitos

- **Unity 6000.6.0f1** con el módulo **Android Build Support** (incluye OpenJDK, Android SDK y NDK).
- **Vuforia Engine 11.4.4.** El paquete `com.ptc.vuforia.engine-11.4.4.tgz` pesa 132 MB y **no está en el repositorio** (GitHub no acepta archivos de más de 100 MB). Descárgalo de <https://developer.vuforia.com/downloads/SDK> (Vuforia Engine for Unity 11.4.4) y cópialo a la carpeta `Packages/`.
- **Licencia de Vuforia** (Basic, gratuita) en `Assets/Resources/VuforiaConfiguration.asset`. Este archivo tampoco se sube al repositorio porque contiene la clave. Se obtiene en <https://developer.vuforia.com/license-manager> y se pega en Unity en **Window → Vuforia Configuration → App License Key**.
- Teléfono Android ARM64 con Android 10 (API 29) o superior. No necesita internet.

## Cómo abrir el proyecto

### Opción A: desde Unity Hub

1. Abre **Unity Hub** → pestaña **Projects**.
2. Si LetrAR no aparece: **Add → Add project from disk** y elige la carpeta `C:\LetrAR`.
3. Haz clic en **LetrAR**. Se abre con Unity 6000.6.0f1.
4. Ya dentro de Unity, menú **LetrAR → Abrir escena principal**.

**Importante:** el proyecto está configurado para Android. Si el Unity que usa Hub no tiene el módulo de Android, Unity muestra un aviso o cambia el proyecto a Windows y ya no se puede compilar el APK. Para agregar el módulo (una sola vez, frente a la computadora, porque pide permiso de administrador):

1. Unity Hub → **Installs**.
2. En **6000.6.0f1**, el engrane (⚙) → **Add modules**.
3. Marca **Android Build Support** con **OpenJDK** y **Android SDK & NDK Tools**.
4. **Install** y acepta el permiso de administrador y las licencias.

### Opción B: con la copia de Unity que ya tiene Android (en esta PC)

En esta computadora hay una copia del editor con Android ya instalado en `C:\Unity_LetrAR\6000.6.0f1` (se hizo así porque la copia de `Program Files` pedía permiso de administrador y no se pudo aceptar en remoto).

- Doble clic en el acceso directo del escritorio **"LetrAR - Unity con Android"**, o
- desde PowerShell:

```powershell
& "C:\Unity_LetrAR\6000.6.0f1\Editor\Unity.exe" -projectPath "C:\LetrAR"
```

Para que Hub use esa copia: **Installs → Locate** y elige `C:\Unity_LetrAR\6000.6.0f1\Editor\Unity.exe`.

### Opción C: en otra computadora (clonando el repositorio)

1. `git clone` de este repositorio.
2. Copia `com.ptc.vuforia.engine-11.4.4.tgz` a `Packages/` (ver [Requisitos](#requisitos)).
3. Agrega la carpeta en Unity Hub (**Add → Add project from disk**). La primera vez tarda varios minutos porque Unity regenera la carpeta `Library`.
4. Pon tu clave de Vuforia en **Window → Vuforia Configuration**.
5. Menú **LetrAR → Construir escena** para generar la escena y la configuración de Android.

## Cómo compilar el APK

1. Menú **LetrAR → Construir escena**: crea `Assets/LetrAR/Scenes/LetrAR.unity` y configura IL2CPP, ARM64 y API mínima 29.
2. Menú **LetrAR → Compilar APK**: genera `Compilados/LetrAR.apk`.
3. Pasa el APK al teléfono e instálalo: ver [Docs/PRUEBA_EN_CELULAR.md](Docs/PRUEBA_EN_CELULAR.md).

Desde la línea de comandos (con la copia que tiene Android):

```powershell
& "C:\Unity_LetrAR\6000.6.0f1\Editor\Unity.exe" -batchmode -quit -projectPath C:\LetrAR -executeMethod LetrAR.Editor.ConstructorEscena.Construir
```

```powershell
& "C:\Unity_LetrAR\6000.6.0f1\Editor\Unity.exe" -batchmode -quit -projectPath C:\LetrAR -buildTarget Android -executeMethod LetrAR.Editor.Compilador.CompilarApk
```

## Cartillas

- `Herramientas/generar_cartillas.ps1` genera:
  - `Assets/LetrAR/Resources/Cartillas/*.png`: las imágenes que Vuforia usa como Image Targets.
  - `Cartillas_Imprimibles/Hoja_*.png`: 25 hojas tamaño carta/A4 a 300 dpi, 4 cartillas de 9 × 12 cm por hoja. **Imprime al 100 % de escala**: la app supone 9 cm de ancho.
- 100 cartillas: las 5 vocales, las sílabas directas de casi todas las consonantes (M, P, S, L, T, N, D, R, C, B, F, G, J, V, LL, CH, Y, Z, H, K, X) y algunas trabadas (TRI, PRE, PLA, FRE, TRE, GLO, FLO, BRO, PLU, TRO, DRA). Hay una segunda MA y una segunda PA (con otro dibujo) para formar MAMÁ y PAPÁ, porque Vuforia no puede rastrear dos copias de la misma imagen.
- La lista está en `Herramientas/silabas.txt` (una por renglón); el generador la lee de ahí.
- Se pueden armar 62 palabras de izquierda a derecha, por ejemplo MAMÁ, PAPÁ, MASA, CASA, GATO, PATO, LUNA, MANO, VACA, PELOTA, PALOMA, ZAPATO, TOMATE (la lista completa está en `Catalogo.cs`).

## Modelos 3D

- Cada cartilla muestra encima un modelo 3D low poly de [Poly Pizza](https://poly.pizza) (formato `.glb`) en `Assets/LetrAR/Resources/Modelos/`. Por ejemplo, PA muestra un pato y MA una mano.
- Unity los importa con el paquete **glTFast** (`com.unity.cloud.gltfast`, ya está en `Packages/manifest.json`).
- `ContenidoCartilla.Normalizar` centra cada modelo y lo escala para que su lado más grande mida el 75 % del ancho de la cartilla. Así todos se ven del mismo tamaño aunque vengan a escalas distintas. Los animales y vehículos se giran para verse de lado, y lo que viene acostado (rueda, cuchara, dona) se levanta (`ContenidoCartilla.Giro`).
- Las miniaturas del panel (`Resources/Miniaturas/<figura>.png`) se generan con **LetrAR → Miniaturas de las figuras**; **LetrAR → Foto del panel de la palabra** deja una foto de revisión en `Docs/capturas/panel_palabra.png`.
- Autores y licencias (CC-BY 3.0 y CC0) en [`Docs/CREDITOS_MODELOS.md`](Docs/CREDITOS_MODELOS.md).
- Menú **LetrAR → Foto de todas las cartillas con su modelo** genera `Docs/capturas/modelos_1..3.png` para revisar todos los modelos de un vistazo.
- `Herramientas/generar_iconos.ps1` genera los íconos de la interfaz.

## Pruebas

Automáticas (Test Runner, EditMode): silabificador, catálogo, progreso, acomodo de palabras, corrector y filtro del OCR. En Unity: **Window → General → Test Runner → EditMode → Run All**. O desde la línea de comandos:

```powershell
& "C:\Unity_LetrAR\6000.6.0f1\Editor\Unity.exe" -batchmode -projectPath C:\LetrAR -runTests -testPlatform EditMode -testResults C:\LetrAR\Logs\pruebas.xml
```

Manuales (en el teléfono):

1. Al abrir la app, la voz explica qué es LetrAR y para qué sirve cada botón (por su dibujo y lugar), y que la bocina repite la explicación.
2. Botón de cartillas → apunta a cada cartilla: aparece la figura y la voz dice "ma… de mano".
3. MA + SA juntas → aparece "MA-SA" y la voz dice "ma… sa… masa". SA + MA no forma palabra.
4. MA + MA_2 → "mamá".
5. Botón de bocina: en el inicio repite la explicación completa; en las demás pantallas, la instrucción. Botón de trofeo: dice el progreso.
6. Cierra y vuelve a abrir la app → el progreso se conserva.

## Estructura del proyecto

```
Assets/
  LetrAR/
    Scripts/Core/       Lógica sin Unity: Silabificador, Catalogo, Progreso
    Scripts/Runtime/    AppLetrAR (pantallas), GestorCartillas, ContenidoCartilla, PanelPalabra,
                        LeeTuMundo, JuegoSilabas, ArmarPalabra, Voz
    Scripts/Editor/     ConstructorEscena, Compilador, ImportadorTexturas, CapturasGuia
    Tests/EditMode/     Pruebas automáticas
    Resources/          Cartillas e íconos
  Plugins/Android/LetrAROcr.androidlib/   Plugin de OCR (ML Kit, Java)
Herramientas/           Scripts que generan cartillas e íconos
Cartillas_Imprimibles/  Hojas listas para imprimir
Docs/                   GUIA_DE_USO.md (guía con imágenes) y capturas/
GUIA_PRESENTACION.md    Guía para la exposición
```

## Estado

| Parte | Estado |
|---|---|
| Interfaz sin texto (íconos grandes + voz es-MX) | Hecho |
| Módulo 1: cartillas AR (Vuforia) con voz y armado de palabras | Hecho, falta probar en teléfono |
| Módulo 2: Lee tu mundo (OCR sin internet; sin AR usa la cámara normal) | Hecho, falta probar en teléfono |
| Módulo 3: escucha y toca la sílaba + arma la palabra arrastrando | Hecho, falta probar en teléfono |
| Modo lector (lee letreros con números, para la calle) | Hecho, falta probar en teléfono |
| Silabificador del español + pruebas | Hecho (57 pruebas pasan en total) |
| Progreso (sílabas, palabras, insignias) guardado en el teléfono | Hecho |
| APK de Android (68 MB, ARM64) | Compilado (no se sube al repositorio) |
| Trazar la letra con el dedo | Pendiente |
| Modelos 3D de Poly Pizza en las 100 cartillas | Hecho |

## Licencias

- Vuforia Engine: licencia de PTC (clave Basic para desarrollo).
- Google ML Kit Text Recognition: términos de Google ML Kit.
- Íconos y cartillas: generados por el equipo con los scripts de `Herramientas/`.
- Modelos 3D: [Poly Pizza](https://poly.pizza), CC-BY 3.0 y CC0; autores en [`Docs/CREDITOS_MODELOS.md`](Docs/CREDITOS_MODELOS.md).
- Lista de palabras del corrector: [FrequencyWords](https://github.com/hermitdave/FrequencyWords) de Hermit Dave (frecuencias de subtítulos de OpenSubtitles), licencia CC-BY-SA 4.0. Se usan las primeras 40 000 palabras del español.
