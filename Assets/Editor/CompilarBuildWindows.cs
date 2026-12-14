using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Genera el ejecutable standalone de Windows 64-bit (Build/EvacuacionesClase.exe)
/// incluyendo la escena principal Escenario.unity actualizada.
/// </summary>
public static class CompilarBuildWindows
{
    const string EscenaPrincipal = "Assets/Scenes/Escenario.unity";
    const string RutaEjecutable = "Build/EvacuacionesClase.exe";

    [MenuItem("Evacuaciones/Compilar Ejecutable Windows (Build)")]
    public static void Ejecutar()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(EscenaPrincipal, true)
        };

        string carpeta = Path.GetDirectoryName(RutaEjecutable);
        if (!string.IsNullOrEmpty(carpeta) && !Directory.Exists(carpeta))
        {
            Directory.CreateDirectory(carpeta);
        }

        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = new[] { EscenaPrincipal },
            locationPathName = RutaEjecutable,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        BuildSummary sum = report.summary;
        Debug.Log($"[BuildCheck] result={sum.result} errors={sum.totalErrors} warnings={sum.totalWarnings} time={sum.totalTime.TotalSeconds:0.0}s path={sum.outputPath}");

        if (sum.result != BuildResult.Succeeded)
        {
            throw new System.Exception($"Falló el build de Windows: {sum.result} (errores={sum.totalErrors})");
        }
    }
}
