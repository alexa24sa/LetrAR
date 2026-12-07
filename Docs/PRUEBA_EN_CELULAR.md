# Probar LetrAR en el celular y demostrarlo en clase

> **Importante:** la app ya compila (`LetrAR.apk`), pero **todavía no se ha probado en un teléfono real**. Haz esta prueba completa **antes** de la exposición, para tener tiempo de corregir algo.

## 1. Qué necesitas

| Material | Detalle |
|---|---|
| Teléfono Android | Android 10 o superior, de 64 bits (casi todos los teléfonos desde 2019). No necesita internet. |
| Archivo `LetrAR.apk` | Está en la PC en `C:\LetrAR\Compilados\LetrAR.apk` (62.5 MB). No está en GitHub porque lleva dentro la clave de Vuforia. Para generarlo de nuevo: menú **LetrAR → Compilar APK**. |
| Las cartillas impresas | Las 25 hojas de [`Cartillas_Imprimibles/`](../Cartillas_Imprimibles): 100 cartillas en total. Para la demostración bastan las hojas 1 a 5. |
| Algo con texto grande | Para "Lee tu mundo": una caja de cereal, una botella con etiqueta o una palabra escrita grande con plumón en una hoja. Para el modo lector: imprime [`Cartillas_Imprimibles/Letrero_Ruta57.png`](../Cartillas_Imprimibles/Letrero_Ruta57.png) (letrero de camión "RUTA 57 INDIOS VERDES", hoja horizontal). |
| Cable USB (opcional) | Para pasar el APK de la PC al teléfono. |

## 2. Imprimir las cartillas

1. Abre cada imagen `Hoja_1.png` … `Hoja_25.png` (o solo las que vayas a usar).
2. Imprime en **tamaño real / escala 100 %** (no elijas "ajustar a la página"). Las hojas son A4; en papel carta también salen bien a 100 %, solo se recorta un poco el margen blanco.
3. Comprueba con una regla: **cada cartilla debe medir 9 cm de ancho**. La app calcula la distancia con esa medida.
4. Recorta por la línea gris. Si puedes, pégalas sobre cartulina para que queden planas. Mejor en papel mate (el brillo estorba a la cámara).

Qué cartillas trae cada hoja:

| Hoja | Cartillas |
|---|---|
| Hoja 1 | A, E, I, O |
| Hoja 2 | U, MA, ME, MI |
| Hoja 3 | PA, PE, SA, SO |
| Hoja 4 | LA, LU, TA, MA (2ª copia) |
| Hoja 5 | PA (2ª copia), MO, MU, PI |
| Hojas 6 a 25 | El resto de las sílabas, en el orden de `Herramientas/silabas.txt` |

Con las primeras 17 cartillas (hojas 1 a 5) se pueden formar estas palabras: MAMÁ, PAPÁ, MASA, SALA, PALA, MALA, TAPA, PATA, LATA, MATA, MESA, PESO, SOPA, LUPA, MAPA, PASA, SOLA, OSO, ASA. Alcanzan de sobra para la demostración.

## 3. Instalar la app en el teléfono

### Opción A: con cable USB (la más segura)

1. Conecta el teléfono a la PC con el cable. En el teléfono, en la notificación de USB, elige **Transferencia de archivos**.
2. En la PC abre el teléfono en el Explorador de archivos y copia `C:\LetrAR\Compilados\LetrAR.apk` a la carpeta **Download** (Descargas) del teléfono.
3. En el teléfono abre la app **Archivos** (o "Mis archivos") → **Descargas** → toca `LetrAR.apk`.
4. Si aparece "Por seguridad, tu teléfono no permite instalar apps desconocidas": toca **Configuración** → activa **Permitir de esta fuente** → regresa.
5. Toca **Instalar**. Si Play Protect avisa que la app es desconocida, toca **Instalar de todas formas** (es normal en apps que no vienen de la Play Store).

### Opción B: sin cable

Sube `LetrAR.apk` a tu Google Drive (o mándatelo por correo o Telegram), descárgalo en el teléfono y sigue los pasos 3 a 5 de la opción A. WhatsApp a veces no deja mandar archivos `.apk`.

### Opción C: con adb (para el equipo)

Con la **Depuración USB** activada en el teléfono (Ajustes → Opciones de desarrollador):

```powershell
& "C:\Unity_LetrAR\6000.6.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r "C:\LetrAR\Compilados\LetrAR.apk"
```

## 4. Primera vez que la abres

1. Busca el ícono de **LetrAR** y ábrelo.
2. Acepta el permiso de **cámara**.
3. Sube el **volumen multimedia**. Debes escuchar: *"Hola. Bienvenido a LetrAR…"*.
4. Si no se escucha la voz: Ajustes → busca **"Texto a voz"** → motor de **Google** → instala la voz **Español (México)** o Español (Estados Unidos). Vuelve a abrir la app.

## 5. Lista de prueba (hazla antes de la exposición)

Marca cada punto en el teléfono:

- [ ] La voz da la bienvenida al abrir y explica cada botón.
- [ ] En el inicio, la bocina repite la explicación completa.
- [ ] **Cartillas:** al apuntar a **MA**, aparece la figura encima y la voz dice "ma… de mano".
- [ ] Prueba también **SA**, **PA** y una vocal.
- [ ] **MA + SA** juntas (MA a la izquierda) → aparece **MA-SA** y la voz dice "masa".
- [ ] **SA + MA** → no forma palabra (no aparece nada arriba).
- [ ] **MA + MA (2ª copia)** → "mamá".
- [ ] **Lee tu mundo:** apuntar a una etiqueta y tocar el círculo rojo → aparecen las sílabas de colores y la voz lee el texto.
- [ ] Tocar la sílaba del reto → palomita verde.
- [ ] **Modo lector:** tocar el letrero morado, apuntar a la hoja "RUTA 57 INDIOS VERDES" y tocar el círculo rojo → la voz lee todo, **con el número** ("ruta cincuenta y siete…"). Tocar una palabra amarilla → la repite.
- [ ] **Juego:** tocar la sílaba que dice la voz; en la tercera ronda, arrastrar las sílabas para armar la palabra.
- [ ] **Trofeo:** dice cuántas sílabas y palabras llevas.
- [ ] Cerrar la app por completo y volver a abrirla → el progreso sigue ahí.

## 6. Guion para la demostración frente al profe (3–4 minutos)

Prepara en la mesa: las cartillas **MA, SA, MA (2ª), ME, SO, PA**, una caja o etiqueta con letras grandes y la hoja "RUTA 57 INDIOS VERDES". Si quieres que se vea en grande, proyecta la pantalla del teléfono (con "Transmitir pantalla" a una TV o con la app *scrcpy* en la PC).

1. **Inicio (20 s):** abre la app. Señala que casi no hay texto: íconos grandes y voz, porque es para quien todavía no lee.
2. **Una cartilla (40 s):** botón de tarjetas → apunta a **MA**. Aparece la figura en 3D y la voz dice "ma… de mano".
3. **Formar palabras (60 s):** pon **MA + SA** → "MA-SA, masa". Invierte el orden (SA + MA) para mostrar que importa leer de izquierda a derecha. Luego **ME + SA** → "mesa" y **MA + MA (2ª)** → "mamá".
4. **Lee tu mundo (60 s):** regresa, toca la cámara, apunta a la etiqueta y toca el círculo rojo. La app lee el texto real, lo divide en sílabas de colores y propone un reto. Toca la sílaba correcta.
5. **Modo lector (30 s):** regresa, toca el letrero morado y apunta a la hoja de la ruta. La voz lee "ruta 57 indios verdes", con el número. Explica que este modo es para usarlo en la calle (camiones, calles, precios) mientras la persona aprende.
6. **Juego (30 s):** toca la estrella. Responde una ronda de "escucha y toca".
7. **Progreso (20 s):** toca el trofeo: la voz dice lo que se aprendió durante la demostración.

## 7. Si algo falla

| Problema | Qué hacer |
|---|---|
| No aparece nada sobre la cartilla | Más luz, sin reflejos, cartilla plana y completa en la pantalla, a 20–40 cm. Revisa que mida 9 cm de ancho. |
| La figura tiembla o se va | Mueve el teléfono más despacio; no tapes la cartilla con la mano. |
| No forma la palabra | Las cartillas deben verse completas las dos al mismo tiempo, una junto a la otra y en orden de lectura. |
| No se escucha nada | Volumen multimedia; voz de Google en español instalada (paso 4). |
| "Lee tu mundo" no encuentra letras | Acércate hasta que las letras se vean grandes y deja el teléfono quieto al tocar el botón. Letras impresas funcionan mejor que manuscritas. |
| La app se cierra al abrir | Revisa que el teléfono sea Android 10+ de 64 bits. Si no, prueba con otro teléfono del equipo. |
| Vuforia no funciona en ese teléfono | "Lee tu mundo" y el juego siguen funcionando (usan la cámara normal); las cartillas en AR necesitan un teléfono compatible. |

**Plan B:** si el día de la exposición algo no funciona en el teléfono, muestra las capturas de la [guía de uso](GUIA_DE_USO.md) y explica el flujo con ellas.
