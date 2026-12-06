package mx.ipn.escom.letrar.ocr;

/** Respuesta del reconocimiento de texto; la implementa C# con AndroidJavaProxy. */
public interface ResultadoOcr {
    /** json: {"palabras":[{"t":"FARMACIA","x":10,"y":20,"w":300,"h":80}, ...]} en píxeles de la imagen. */
    void alReconocer(String json);

    /** mensaje: descripción técnica del error (solo para la bitácora). */
    void alFallar(String mensaje);
}
