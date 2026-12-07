# Guía de uso de LetrAR

Esta guía explica, paso a paso, cómo usar cada función de la app. LetrAR está pensada para personas que todavía no leen: casi no tiene texto, todo se maneja con íconos grandes y una voz que da las instrucciones.

> **Sobre las imágenes:** las capturas se tomaron ejecutando la app en el editor de Unity (`LetrAR → Tomar capturas para la guía`). Como en la computadora no hay cámara de teléfono, lo que "ve la cámara" (la mesa con cartillas, el letrero de la farmacia y el del camión) es una escena 3D de prueba. Todo lo que dibuja la app encima (figuras, sílabas de colores, botones, juego y progreso) es el resultado real del código. En el teléfono, el fondo es la imagen de la cámara.

## Antes de empezar

1. Instala `LetrAR.apk` en un teléfono Android 10 o superior. Los pasos detallados, qué cartillas trae cada hoja y un guion para la demostración están en [PRUEBA_EN_CELULAR.md](PRUEBA_EN_CELULAR.md).
2. Imprime las hojas de `Cartillas_Imprimibles/` **al 100 % de escala** (cada cartilla mide 9 × 12 cm). Recórtalas.
3. Sube el volumen: la app habla todo el tiempo.
4. La primera vez, acepta el permiso de **cámara**.
5. No necesita internet.

## Los botones

| Ícono | Nombre | Qué hace |
|---|---|---|
| Tarjetas azul y amarilla | Cartillas | Abre el módulo 1 (cartillas con realidad aumentada). |
| Cámara roja | Lee tu mundo | Abre el módulo 2 (leer letreros y etiquetas reales). |
| Estrella verde | Juego | Abre el módulo 3 (juegos de sílabas). |
| Letrero morado que habla | Modo lector | Lee en voz alta cualquier letrero, camión o etiqueta, con números (para usarse en la calle). |
| Trofeo | Progreso | Muestra y dice en voz alta lo que llevas aprendido. |
| Bocina azul | Repetir | En el inicio, repite la explicación completa de la app. En las demás pantallas repite lo último que dijo la voz. Está en todas las pantallas. |
| Flecha | Regresar | Vuelve a la pantalla de inicio. |
| Círculo rojo | Capturar | En "Lee tu mundo" y en el modo lector: toma la foto para leer el texto. |
| Palomita verde / "otra vez" | Resultado | Aparecen al responder: bien, o inténtalo otra vez. |

## 1. Pantalla de inicio

<img src="capturas/01_inicio.png" width="260" alt="Pantalla de inicio">

Al abrir la app, la voz explica qué es LetrAR y para qué sirve cada botón. Describe cada botón por su dibujo y su lugar en la pantalla, porque la persona puede no saber leer:

1. *"Hola. Bienvenido a LetrAR. Esta aplicación te ayuda a aprender a leer y a escribir, con la cámara de tu teléfono y con mi voz. No necesitas saber leer para usarla: yo te digo todo."*
2. Los cuatro botones grandes, uno por uno: las **tarjetas** (arriba a la izquierda, sílabas y palabras), la **cámara** (arriba a la derecha, leer lo que te rodea), la **estrella** (abajo a la izquierda, juego) y el **letrero morado** (abajo a la derecha, leer letreros de la calle con números).
3. El **trofeo** (progreso) y la **flecha** (regresar al inicio).
4. *"Si quieres que te explique otra vez para qué sirve cada botón, toca la bocina."*

Al regresar al inicio desde otra pantalla, la voz solo dice: *"Estás en el inicio. Si quieres saber qué hace cada botón, toca la bocina."*

Detrás de los botones se ve lo que está viendo la cámara.

- Toca uno de los cuatro botones grandes: tarjetas (cartillas), cámara (Lee tu mundo), estrella (juego) o letrero que habla (modo lector).
- Toca el **trofeo** (abajo a la izquierda) para ver tu progreso.
- Toca la **bocina** (abajo a la derecha) para volver a escuchar **toda la explicación** de la app.

## 2. Módulo 1: Cartillas

### Una cartilla: aprender una sílaba

<img src="capturas/02_cartilla.png" width="260" alt="Cartilla MA con su figura en 3D">

1. Toca **Cartillas** (el botón de tarjetas).
2. Pon una cartilla sobre la mesa y apunta la cámara hacia ella, a unos 20–40 cm.
3. Encima de la cartilla aparece una **figura en 3D** de la palabra de ejemplo y la **sílaba flotando** (por ejemplo, MA con una mano).
4. La voz dice la sílaba y su ejemplo: *"ma… de mano"*.
5. La sílaba queda guardada en tu progreso.

Si mueves la cartilla, la figura la sigue. Si la quitas y la vuelves a poner, la voz la repite (después de unos segundos).

### Dos o más cartillas: formar palabras

<img src="capturas/03_palabra.png" width="260" alt="Cartillas MA y SA forman la palabra MASA">

1. Pon dos cartillas **juntas, una al lado de la otra**, de izquierda a derecha, como se lee.
2. Si forman una palabra, arriba aparece la palabra separada en sílabas (**MA-SA**) y la voz dice *"ma… sa… masa"*.
3. Si la palabra es nueva para ti, la voz dice *"¡Formaste una palabra nueva!"* y se guarda en tu progreso.
4. El orden importa: MA + SA es "masa", pero SA + MA no forma palabra.
5. Puedes usar hasta 4 cartillas al mismo tiempo.

**Palabras que puedes formar:** MAMÁ, PAPÁ, MASA, SALA, PALA, MALA, TAPA, PATA, LATA, MATA, MESA, PESO, SOPA, LUPA, MAPA, PASA, SOLA, OSO, ASA.

Para MAMÁ y PAPÁ usa la cartilla normal y su segunda copia (MA y MA_2, PA y PA_2).

## 3. Módulo 2: Lee tu mundo

### Apuntar y capturar

<img src="capturas/04_mundo_apuntar.png" width="260" alt="Apuntando la cámara a un letrero">

1. Toca **Lee tu mundo** (el botón de la cámara).
2. Apunta la cámara a cualquier texto de tu entorno: un letrero, una caja, una etiqueta, un cartel.
3. Toca el **círculo rojo** de abajo. La voz dice *"Déjame ver."*

### Ver las sílabas

<img src="capturas/05_mundo_silabas.png" width="260" alt="Las palabras del letrero divididas en sílabas de colores">

1. La app reconoce las palabras y las muestra en el centro de la pantalla, en renglones ordenados, con sus **sílabas en colores** (FAR-MA-CIA, A-BIER-TO). Se acomodan igual aunque la foto se haya tomado con el teléfono de lado o el texto venga girado: siempre quedan derechas, sin encimarse y fáciles de tocar. Si hay muchas palabras, se hacen más chicas; la palabra del reto siempre aparece.
2. La voz lee lo que dice el letrero: *"Aquí dice: farmacia, abierto"*.
3. Luego explica cómo se divide la palabra más larga: *"farmacia. Se divide así: far… ma… cia."*
4. Toca cualquier sílaba para escucharla.

### El reto

<img src="capturas/06_mundo_reto.png" width="260" alt="Reto resuelto con la palomita verde">

1. La voz propone un reto: *"Ahora toca la sílaba: ma"*.
2. Toca la sílaba correcta:
   - Si aciertas, aparece la **palomita verde**, la voz dice *"¡Muy bien! ma"* y la sílaba se guarda en tu progreso.
   - Si te equivocas, aparece el ícono de "otra vez" y la voz te dice cuál tocaste y cuál buscas.
3. Para leer otro texto, apunta a otra cosa y vuelve a tocar el círculo rojo.

Si no encuentra letras, la voz dice *"No encontré letras. Acércate un poco y vuelve a tocar el botón rojo."*

## 4. Modo lector: que la app te lea los letreros

Este modo es para usarse **en la calle o en cualquier lugar**: no enseña, solo **lee en voz alta** lo que dice un letrero. Sirve mientras la persona va aprendiendo a leer, por ejemplo para saber a dónde va un camión.

<img src="capturas/12_lector_apuntar.png" width="260" alt="Apuntando la cámara al letrero de un camión"> <img src="capturas/13_lector_leido.png" width="260" alt="El letrero leído, con el número de ruta">

1. En el inicio, toca el **letrero morado que habla**. La voz dice: *"Apunta la cámara a un letrero, a un camión o a una etiqueta, y toca el botón rojo. Yo te digo lo que dice."*
2. Apunta al letrero (el frente de un camión, una calle, un precio, una etiqueta) y toca el **círculo rojo**.
3. La voz lee **todo el texto en orden**, renglón por renglón y de izquierda a derecha, **incluidos los números**: *"Aquí dice: ruta 57 indios verdes"*.
4. Cada palabra queda marcada en amarillo. **Toca una palabra** para que la repita.
5. Toca la **bocina** para volver a escuchar todo el letrero.

Diferencias con "Lee tu mundo":

| | Lee tu mundo (cámara roja) | Modo lector (letrero morado) |
|---|---|---|
| Para qué es | Aprender a leer | Saber qué dice un letrero |
| Números | Los ignora | Los lee (rutas, precios, horarios) |
| Sílabas de colores | Sí | No: marca palabras completas |
| Reto "toca la sílaba" | Sí | No |
| Guarda progreso | Sí | No |

Consejos para la calle: espera a que el camión esté parado o acercándose despacio, acércate lo más que puedas y mantén el teléfono quieto al tocar el botón. Los letreros luminosos (LED) y de noche se leen peor.

## 5. Módulo 3: Juego

El juego alterna dos retos: dos rondas de **escucha y toca** y luego una de **arma la palabra**.

### Escucha y toca

<img src="capturas/07_juego.png" width="260" alt="Tres sílabas para elegir"> <img src="capturas/08_juego_bien.png" width="260" alt="Respuesta correcta">

1. Toca **Juego** (la estrella verde).
2. La voz dice una sílaba: *"Toca: so"*.
3. Toca la sílaba que escuchaste entre las tres opciones.
4. Si aciertas, aparece la palomita y pasa a la siguiente ronda. Cada 3 aciertos seguidos la voz te felicita.
5. Si te equivocas, la voz te dice cuál tocaste y repite la sílaba que buscas.
6. ¿No escuchaste bien? Toca la **bocina** para repetir.

El juego prefiere las sílabas que ya aprendiste en las cartillas, para reforzarlas.

### Arma la palabra

<img src="capturas/09_armar_palabra.png" width="260" alt="Espacios vacíos y sílabas revueltas"> <img src="capturas/10_armar_palabra_avance.png" width="260" alt="Primera sílaba colocada">

1. La voz dice una palabra: *"Arma la palabra: tapa. Arrastra las sílabas hacia arriba."*
2. Abajo están las sílabas revueltas; arriba, los espacios vacíos.
3. **Arrastra** cada sílaba con el dedo al espacio que le toca, en orden. Al soltarla, la voz la dice.
4. Cuando completas la palabra:
   - Si está bien, la voz dice *"¡Muy bien! ta… pa… tapa."* y la palabra se guarda.
   - Si está mal, te dice lo que armaste y te pide intentarlo otra vez. Puedes volver a arrastrar las sílabas.

## 6. Progreso

<img src="capturas/11_progreso.png" width="260" alt="Sílabas aprendidas">

1. Toca el **trofeo** en la pantalla de inicio.
2. En la pantalla aparecen todas las sílabas que has aprendido.
3. La voz dice tu avance: *"Has aprendido 8 sílabas y 2 palabras. Tienes … medallas."* (con tus números)
4. Las **medallas** se ganan al ir juntando sílabas. Cuando ganas una, la voz dice *"¡Muy bien! Ganaste una medalla."*
5. El progreso se guarda en el teléfono: si cierras la app, no se pierde.

## Consejos

- Usa buena luz y evita reflejos sobre las cartillas.
- Deja las cartillas planas sobre la mesa; no las tapes con la mano.
- En "Lee tu mundo", acércate hasta que el texto se vea grande en la pantalla y mantén el teléfono quieto al tocar el botón rojo.
- Si el teléfono no es compatible con Vuforia, "Lee tu mundo" sigue funcionando con la cámara normal (sin realidad aumentada).

## Cómo volver a generar estas capturas

En Unity, menú **LetrAR → Tomar capturas para la guía**. Entra a Play, recorre todas las pantallas y guarda las imágenes en `Docs/capturas/`. El script está en `Assets/LetrAR/Scripts/Editor/CapturasGuia.cs`.
