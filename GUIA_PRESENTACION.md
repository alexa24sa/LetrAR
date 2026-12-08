# Guía para la presentación – LetrAR (Realidad Virtual, ESCOM)

Equipo: Bautista Coello Alexandra, Flores Cedillo Rubén Antonio, Mánica Quintero Marco Antonio.

---

## 1. Problemática

- En México, **4.7 % de las personas de 15 años o más no sabe leer ni escribir** (INEGI, Censo 2020): son **más de 4 millones**.
- Afecta más a ciertos grupos: **19.1 % en población indígena** contra 2.8 % en la no indígena; las **mujeres son cerca del 60 %** de las personas analfabetas; los estados más afectados son **Chiapas (14 %), Guerrero (13 %) y Oaxaca (12 %)**.
- Los métodos tradicionales usan cartillas en papel y dependen de que haya un asesor. Muchas personas adultas sienten vergüenza o no tienen tiempo de ir a un centro.
- **Lo que sí tienen es un celular**: hay 98.6 millones de usuarios de celular en México (81.7 % de la población de 6 años o más) y 96.6 % usa smartphone (INEGI, ENDUTIH 2024).
- **El internet rural es menor** (68.5 % contra 86.9 % urbano), por eso **la app funciona sin internet**.
- Atiende el **ODS 4, meta 4.6**: que jóvenes y adultos aprendan a leer y escribir. También toca el 5.b (tecnología para las mujeres) y el 10.2 (inclusión).

**¿Por qué Realidad Aumentada y no Realidad Virtual?** Porque la RV necesita visores que la población objetivo no tiene. La RA funciona con el celular que ya tienen, y además permite aprender con **las palabras de su propio entorno**: el letrero de la farmacia, la etiqueta de la medicina, la ruta del camión.

**Regla de diseño:** la persona usuaria **no sabe leer**, así que ninguna pantalla depende de texto. Todo se maneja con **íconos grandes y voz en español de México**, con un lenguaje para adultos, no infantil.

---

## 2. ¿De dónde sacamos los assets?

| Asset | Origen |
|---|---|
| **Vuforia Engine 11.4.4** | Paquete oficial de PTC para Unity, con licencia Basic (gratuita para desarrollo) que se obtiene en el portal de Vuforia (developer.vuforia.com). |
| **Las 100 cartillas** (vocales, sílabas directas de casi todas las consonantes, algunas trabadas como TRI o PLA, más una segunda MA y una segunda PA) | **Las generamos nosotros** con un script (`Herramientas/generar_cartillas.ps1`). Cada tarjeta lleva la sílaba grande y un **patrón de figuras de colores de alto contraste, diferente en cada una**, para que Vuforia la reconozca. Se imprimen en 25 hojas A4, 4 por hoja, de 9 × 12 cm. La lista de sílabas está en `Herramientas/silabas.txt`. |
| **Íconos de la interfaz** (tarjetas, cámara, estrella, flecha, bocina, trofeo, palomita) | **Los generamos nosotros** con el script `Herramientas/generar_iconos.ps1`. |
| **Modelos 3D sobre las cartillas** (abeja, mano, pato, gato, casa, pelota…) | **Los descargamos de [Poly Pizza](https://poly.pizza)**, un sitio de modelos low poly gratuitos con licencia CC-BY 3.0 o CC0. Son 98 archivos `.glb` en `Resources/Modelos`, importados con el paquete glTFast. Los autores de cada modelo están en `Docs/CREDITOS_MODELOS.md`. |
| **Reconocimiento de texto (OCR)** | **Google ML Kit Text Recognition v2**, versión *bundled*: el modelo va dentro del APK y por eso funciona sin internet. |
| **Corrección del OCR** | Una lista de 40 000 palabras del español con su frecuencia, de **FrequencyWords** (Hermit Dave, CC-BY-SA 4.0). La usamos para corregir lo que el OCR confunde. |
| **Voz** | El motor **TextToSpeech de Android** que ya trae el teléfono, configurado en español de México. |
| **Datos de la problemática** | INEGI: Censo 2020 y ENDUTIH 2024. |

Si el profe pregunta **"¿por qué no bajaron modelos de internet?"**: así no dependemos de licencias de terceros, la app pesa menos y todo es contenido propio.

---

## 3. ¿Qué hace el proyecto?

**LetrAR** es una app de Realidad Aumentada para **Android** con 3 módulos de aprendizaje, un **modo lector** para la calle y un sistema de progreso.

**Pantalla de inicio:** cuatro botones grandes de ícono y una voz que explica qué hace cada uno.

### Módulo 1 – Cartillas AR (Vuforia)
- Apuntas la cámara a una cartilla impresa. **Aparece encima una figura 3D animada** y la voz dice **"ma… de mano"**.
- Si pones **2 a 4 cartillas juntas**, la app las ordena **de izquierda a derecha** y forma la palabra. Por ejemplo **MA + SA → "MASA"**: aparece "MA-SA" flotando y la voz dice "ma… sa… masa".
- Palabras que se pueden formar: mamá, papá, masa, sala, pala, mala, tapa, pata, lata, mata, mesa, peso, sopa, lupa, mapa, pasa, sola, oso y asa.
- Hay **dos copias de MA y dos de PA** porque Vuforia no puede seguir dos veces la misma imagen al mismo tiempo, y se necesitan para formar MAMÁ y PAPÁ.

### Módulo 2 – Lee tu mundo (reconocimiento de texto)
- Apuntas a un texto real (letrero, etiqueta, caja de medicina) y tocas el **botón rojo**.
- La app toma la foto, **reconoce el texto sin internet**, **lo lee en voz alta** y **muestra cada palabra dividida en sílabas de colores** en renglones ordenados sobre la foto: **FAR-MA-CIA**. Las palabras no se colocan donde estaban en la foto, sino en renglones derechos (`Core/Acomodo.cs`). Así funciona aunque la foto se tome con el teléfono de lado: antes, el texto girado daba cajas enormes y encimadas que no se podían tocar.
- Después pone un **reto**: "Toca la sílaba MA". Si aciertas, aparece una palomita; si no, te dice qué sílaba tocaste.
- **Modo sin AR:** si el teléfono no puede iniciar Vuforia, el módulo usa la cámara normal y funciona igual.

### Modo lector – para usarse en la calle
- Botón del **letrero morado que habla**. Apuntas a un letrero, al frente de un camión o a una etiqueta y tocas el botón rojo.
- La app **lee en voz alta todo el texto, incluidos los números**, en orden de lectura: "Aquí dice: ruta 57 indios verdes". No divide en sílabas ni pone retos: solo lee.
- Sirve para que la persona se mueva sola **mientras aprende**: saber a dónde va un camión, qué dice una calle o cuánto cuesta algo.
- A diferencia de "Lee tu mundo", no ignora los números (que son lo más importante en una ruta o un precio) y no guarda progreso.

### Módulo 3 – Práctica y juego
- **Escucha y toca:** la voz dice una sílaba y hay que tocarla entre tres opciones.
- **Arma la palabra** (una de cada tres rondas): la voz dice una palabra y hay que **arrastrar las sílabas** a su lugar, en orden.

### Progreso
- Guarda en el teléfono las **sílabas aprendidas**, las **palabras formadas** y las **medallas** por grupo: vocales, M, P, S, y L-T.
- El botón del trofeo **dice tu avance en voz alta**.

---

## 4. Demostración (guion de 3–4 minutos)

1. **Abre la app.** La voz explica qué es la app y para qué sirve cada botón, señalándolo por su dibujo y lugar. Señala que **no hay texto**, solo íconos y voz, y que la bocina repite la explicación.
2. **Cartillas:**
   1. Toca el ícono de las tarjetas.
   2. Pon la cartilla **A**: aparece la abeja y dice "a… de abeja".
   3. Pon **MA** y luego **SA** al lado: aparece "MA-SA" y dice "masa".
   4. **Invierte el orden** (SA, MA): no forma palabra. Así demuestras que la app respeta el orden.
3. **Lee tu mundo:**
   1. Regresa con la flecha y toca la cámara.
   2. Apunta a un letrero preparado, por ejemplo una hoja que diga **FARMACIA** en letra grande, y toca el botón rojo.
   3. Muestra las sílabas de colores y resuelve el reto.
4. **Modo lector:** regresa, toca el letrero morado y apunta a una hoja que diga **RUTA 57 INDIOS VERDES**. La voz lo lee completo, con el número. Explica que esto es para usarlo en la calle.
5. **Juego:** toca la estrella, resuelve una ronda de "escucha y toca" y una de "arma la palabra".
6. **Progreso:** toca el trofeo; dice cuántas sílabas, palabras y medallas llevas.

**Para que la demo salga bien:**
- Imprime las cartillas **al 100 %**, sin "ajustar a la página".
- Usa buena luz y evita que el papel brille.
- Sube el volumen del teléfono.
- Prepara el letrero en **letra de molde grande**.

---

## 5. ¿Cómo se implementó? ¿Qué hace cada script?

### Tecnología
- **Unity 6** (6000.6.0f1).
- **Vuforia Engine 11.4.4**: la cámara AR y el reconocimiento de imágenes.
- **ML Kit** de Google: OCR.
- **TextToSpeech** de Android: la voz.
- **C#** en Unity y un pequeño **plugin en Java** para ML Kit.

### Vuforia: lo que hicimos en clase y lo que cambiamos en el proyecto

**En la práctica de clase** (escena `AR_Carta_Esfera`):
1. En el **portal de Vuforia** (Target Manager) subimos la imagen de la carta y descargamos la **base de datos** (`Vuforia_AR.unitypackage`, que trae `Vuforia_AR.xml` + `.dat`).
2. En Unity importamos ese paquete. Agregamos una **ARCamera** (la cámara de Vuforia) y un **ImageTarget**, y en el ImageTarget elegimos la base `Vuforia_AR` y el target `dragon-majesty_charizard`.
3. Pusimos una **esfera como hija del ImageTarget**. Cuando Vuforia reconoce la carta, el `DefaultObserverEventHandler` **muestra los objetos hijos**, así que la esfera aparece encima. Cuando se pierde la carta, los oculta.

**En LetrAR** no usamos una base de datos descargada. Los targets **se crean al iniciar la app** a partir de las mismas imágenes que se imprimen:

```csharp
VuforiaBehaviour.Instance.ObserverFactory.CreateImageTarget(imagen, 0.09f, nombre);
```

- `0.09f` es el **ancho real impreso en metros** (9 cm). Vuforia lo usa para calcular a qué distancia está la tarjeta.
- **Ventaja:** si agregamos o cambiamos una cartilla, solo ponemos la imagen en `Resources/Cartillas`; no hay que volver al portal y descargar otra base de datos.
- En la configuración de Vuforia (`VuforiaConfiguration`) subimos a **4 las imágenes que puede seguir al mismo tiempo**, para formar palabras.

### Scripts del proyecto (`Assets/LetrAR/Scripts`)

| Script | Qué hace |
|---|---|
| `Core/Silabificador.cs` | **Divide palabras en sílabas** con las reglas del español. Ejemplo: "farmacia" → far-ma-cia. Tiene **pruebas automáticas** (ver la explicación abajo). |
| `Core/Catalogo.cs` | La lista de cartillas (sílaba, palabra de ejemplo y figura), las palabras que se pueden formar y los grupos de medallas. Su función `Combinar(["MA","SA"])` regresa "masa". |
| `Core/Progreso.cs` | Guarda las sílabas, palabras y medallas en un archivo dentro del teléfono (`Application.persistentDataPath`). Avisa cuando completas un grupo y ganas medalla. |
| `Runtime/AppLetrAR.cs` | **Navegación**: activa el panel de cada pantalla, dice por voz qué hacer y detecta si Vuforia no pudo iniciar (modo sin AR). |
| `Runtime/Voz.cs` | Habla usando el TextToSpeech de Android desde C# con `AndroidJavaObject`, en español de México y un poco más lento para que se entienda bien. |
| `Runtime/GestorCartillas.cs` | **Módulo 1.** Crea los targets de Vuforia. Cuando una tarjeta se detecta (evento `OnTargetStatusChanged`), muestra su figura, dice la sílaba y la registra en el progreso. Cada 0.3 s revisa qué tarjetas se ven, **las ordena por su posición horizontal en la pantalla** (`WorldToViewportPoint(...).x`) y consulta el catálogo para ver si forman una palabra. Solo muestra la figura mientras Vuforia ve la tarjeta de verdad (`TRACKED`); si deja de verla, la quita a los 0.4 s. Antes también la mostraba cuando Vuforia solo la "recordaba" (`EXTENDED_TRACKED`), y al cambiar de tarjeta se quedaban figuras encimadas. |
| `Runtime/ContenidoCartilla.cs` | Carga el modelo 3D de cada cartilla y lo **normaliza** (`Normalizar`): calcula su caja con los renderers, lo centra, lo apoya sobre la cartilla y lo escala para que su lado más grande sea el 70 % del ancho de la tarjeta, porque cada autor usa otra escala. En cada cuadro la gira para que **quede parada mirando al celular** (`LookRotation` con el frente y el "arriba" de la cámara) con un balanceo suave, y pone la sílaba debajo. Animales y vehículos se giran para verse de lado (`Giro`). |
| `Runtime/PanelPalabra.cs` | Panel blanco de abajo, hecho por código con su propio Canvas: miniatura de la figura, la palabra en sílabas de colores (la sílaba de la tarjeta encendida y el resto en gris), la frase "O de oso" y una bocina para repetir. Con dos o más tarjetas que forman palabra muestra "¡Formaste mano!" con cada sílaba de otro color. |
| `Core/Corrector.cs` | Corrige el OCR. Para cada palabra prueba cambiar letras que se parecen (I↔L, 1→I, 0→O, 5→S), recuperar Ñ y acentos, y separar dos palabras pegadas; se queda con la opción más común en español. Una palabra que ya existe solo se cambia si la otra forma es 50 veces más común (así SENOR → SEÑOR, pero PAPA se queda). Nombres desconocidos, como una marca, no se tocan. |
| `Core/Filtro.cs` | Decide qué palabras del OCR se muestran. Quita lo que mide menos del 35 % del texto más grande (lo del fondo) y lo que no tiene sentido: palabras que no están en la lista del español y además no tienen vocales, repiten una letra tres veces ("wwwe"), repiten una sílaba ("lalala") o tienen poca confianza según ML Kit. Conserva números (rutas, precios, horarios) y nombres que se leen bien (OXXO). |
| `Runtime/LeeTuMundo.cs` | **Módulo 2** y **modo lector**. Toma la foto de pantalla (`ScreenCapture`), la envía al plugin de ML Kit y recibe las palabras con su posición (en JSON). Dibuja botones de colores con cada sílaba, acomodados en renglones con `Acomodo`. También maneja el reto y el modo sin AR (`WebCamTexture`). En el modo lector (`soloLeer`) conserva letras y números, ordena las palabras renglón por renglón y de izquierda a derecha (si el texto viene girado, respeta el orden del OCR), y las lee todas sin sílabas ni reto. |
| `Core/Acomodo.cs` | **Acomoda las palabras en pantalla.** Cada palabra es un grupo de cajas que nunca se parte. Los grupos fluyen en renglones centrados entre los botones de arriba y el botón rojo. Si no caben, se achican hasta un mínimo y luego se quitan las últimas palabras, pero nunca la del reto. Tiene **pruebas automáticas**: nada se sale de la zona, nada se encima y una palabra no se parte en dos renglones. |
| `Plugins/Android/LetrAROcr.androidlib/OcrLetrAR.java` | Plugin de Android que llama a ML Kit y regresa el resultado a C# por medio de una interfaz (`AndroidJavaProxy`). |
| `Runtime/JuegoSilabas.cs` | **Módulo 3**, juego "escucha y toca". Elige de preferencia sílabas que ya aprendiste, para reforzarlas. |
| `Runtime/ArmarPalabra.cs` | **Módulo 3**, juego "arma la palabra". Las fichas se arrastran con `IBeginDragHandler`, `IDragHandler` e `IEndDragHandler` y se acomodan en el espacio más cercano. |
| `Editor/VistaModelos.cs` | Menú **LetrAR → Foto de todas las cartillas con su modelo**: dibuja las 100 cartillas con su modelo en `Docs/capturas/modelos_1..3.png` para revisarlas sin teléfono. También saca las miniaturas del panel (**Miniaturas de las figuras**) y una foto del panel (**Foto del panel de la palabra**). |
| `Editor/ConstructorEscena.cs` | Construye la escena y configura Android desde un menú (**LetrAR → Construir escena**): IL2CPP, ARM64 y Android 10 como mínimo, que es lo que pide Vuforia 11.4. |
| `Editor/Compilador.cs` | Genera el APK (**LetrAR → Compilar APK**). |

### Reglas del silabificador (por si las preguntan)
1. **Una consonante entre dos vocales** se va con la vocal siguiente: ca-**sa**, me-**sa**.
2. **Dos consonantes** se separan (car-ta), **excepto los grupos inseparables** pr, pl, br, bl, fr, fl, tr, tl, dr, cr, cl, gr, gl: li-**bro**, ha-**blar**, a-**tlas**.
3. **Tres consonantes:** si las dos últimas son inseparables, se van juntas (hom-**bre**); si no, se separan 2 | 1 (**ins**-tan-te).
4. **ch, ll, rr, qu y gu** (antes de e o i) cuentan como una sola consonante: co-**che**, ca-**lle**, pe-**rro**, **que**-so, **gui**-ta-rra.
5. **Diptongo:** una vocal débil (i, u) junto a otra vocal se quedan en la misma sílaba: **tien**-da, a-**gua**.
6. **Hiato:** dos vocales fuertes (a, e, o), o una débil con acento (í, ú), se separan: po-**e**-ta, dí-**a**, pa-**ís**.

Hay **57 pruebas automáticas** en Unity (Test Runner) y todas pasan.

### ¿Por qué funciona sin internet?
- Vuforia reconoce las imágenes en el teléfono.
- El modelo de ML Kit va dentro del APK.
- La voz es la del propio Android.
- El progreso se guarda en un archivo local.

---

## 6. Preguntas que podría hacer el profe

- **¿Qué es un Image Target?** Una imagen plana que Vuforia aprende a reconocer por sus "puntos característicos": esquinas y contrastes. Por eso las cartillas llevan figuras de colores y no solo la letra: una letra sola tiene muy pocos puntos y Vuforia no la reconocería bien.
- **¿Qué pasa si el teléfono no tiene buena cámara o no puede usar AR?** El módulo "Lee tu mundo" pasa a modo sin AR con la cámara normal.
- **¿Por qué Android y no iPhone?** Porque la población objetivo usa principalmente Android de gama media o baja. iPhone queda fuera del alcance.
- **¿Qué falta?**
  - Probar con usuarios reales, de 5 a 10 personas, midiendo cuántas sílabas reconocen antes y después.
  - El ejercicio de **trazar la letra con el dedo**.
  - Lenguas indígenas y aritmética básica.
- **¿Cómo se mide si funciona?** Con una lista fija de sílabas, antes y después de 1 o 2 semanas; con una encuesta de facilidad de uso con caritas o por voz; y con el porcentaje de textos reales que la app reconoce.
