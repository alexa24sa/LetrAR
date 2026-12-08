package mx.ipn.escom.letrar.ocr;

import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.Rect;

import com.google.mlkit.vision.common.InputImage;
import com.google.mlkit.vision.text.Text;
import com.google.mlkit.vision.text.TextRecognition;
import com.google.mlkit.vision.text.TextRecognizer;
import com.google.mlkit.vision.text.latin.TextRecognizerOptions;

import org.json.JSONArray;
import org.json.JSONObject;

/** Reconoce texto en una imagen con ML Kit Text Recognition v2 (modelo incluido, sin internet). */
public class OcrLetrAR {
    private final TextRecognizer reconocedor = TextRecognition.getClient(TextRecognizerOptions.DEFAULT_OPTIONS);

    /**
     * Reconoce las palabras de una imagen.
     * Entradas: imagen codificada (JPG o PNG) y objeto que recibe el resultado.
     * Salida: ninguna directa; llama a resultado.alReconocer(json) o resultado.alFallar(mensaje).
     */
    public void reconocer(byte[] imagen, final ResultadoOcr resultado) {
        Bitmap bmp = BitmapFactory.decodeByteArray(imagen, 0, imagen.length);
        if (bmp == null) {
            resultado.alFallar("imagen inválida");
            return;
        }
        reconocedor.process(InputImage.fromBitmap(bmp, 0))
                .addOnSuccessListener(texto -> resultado.alReconocer(aJson(texto, bmp.getWidth(), bmp.getHeight())))
                .addOnFailureListener(e -> resultado.alFallar(String.valueOf(e.getMessage())));
    }

    private static String aJson(Text texto, int ancho, int alto) {
        JSONArray palabras = new JSONArray();
        try {
            for (Text.TextBlock bloque : texto.getTextBlocks())
                for (Text.Line linea : bloque.getLines())
                    for (Text.Element el : linea.getElements()) {
                        Rect r = el.getBoundingBox();
                        if (r == null) continue;
                        JSONObject o = new JSONObject();
                        o.put("t", el.getText());
                        o.put("x", r.left);
                        o.put("y", r.top);
                        o.put("w", r.width());
                        o.put("h", r.height());
                        // Qué tan seguro está ML Kit de la palabra (0 a 1); sirve para descartar basura.
                        o.put("c", (double) el.getConfidence());
                        palabras.put(o);
                    }
            return new JSONObject().put("palabras", palabras).put("ancho", ancho).put("alto", alto).toString();
        } catch (Exception e) {
            return "{\"palabras\":[]}";
        }
    }
}
