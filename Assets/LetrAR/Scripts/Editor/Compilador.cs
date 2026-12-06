using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LetrAR.Editor
{
    /// <summary>Compila el APK de Android en Compilados/LetrAR.apk.</summary>
    public static class Compilador
    {
        /// <summary>Compila el APK. En modo batch termina con código 1 si falla.</summary>
        [MenuItem("LetrAR/Compilar APK")]
        public static void CompilarApk()
        {
            ConstructorEscena.ConfigurarProyecto();
            EditorUserBuildSettings.buildAppBundle = false;
            var opciones = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/LetrAR/Scenes/LetrAR.unity" },
                locationPathName = "Compilados/LetrAR.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };
            var reporte = BuildPipeline.BuildPlayer(opciones);
            Debug.Log($"[LetrAR] Compilación: {reporte.summary.result}, {reporte.summary.totalSize / (1024 * 1024)} MB");
            if (Application.isBatchMode && reporte.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
