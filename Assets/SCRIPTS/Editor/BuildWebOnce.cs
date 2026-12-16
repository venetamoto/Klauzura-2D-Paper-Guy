using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public static class BuildWebOnce
{
    const string klic = "BuildWebOnce_v2";

    static BuildWebOnce()
    {
        EditorApplication.update += Cekat;
    }

    static void Cekat()
    {
        if (EditorPrefs.GetBool(klic)) { Smazat(); return; }
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        EditorApplication.update -= Cekat;
        EditorPrefs.SetBool(klic, true);

        // pro itch.io: gzip + rozbaleni v prohlizeci (itch neposila hlavicky pro .gz)
        WebGLCompressionFormat staraKomprese = PlayerSettings.WebGL.compressionFormat;
        bool staryFallback = PlayerSettings.WebGL.decompressionFallback;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        BuildPlayerOptions o = new BuildPlayerOptions();
        o.scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);
        o.locationPathName = "Build/Web";
        o.target = BuildTarget.WebGL;
        o.options = BuildOptions.None;
        Debug.Log("BuildWebOnce: start, scen " + o.scenes.Length);
        BuildReport r = BuildPipeline.BuildPlayer(o);
        Debug.Log("BuildWebOnce: vysledek " + r.summary.result + ", chyb " + r.summary.totalErrors + ", velikost " + r.summary.totalSize);

        PlayerSettings.WebGL.compressionFormat = staraKomprese;
        PlayerSettings.WebGL.decompressionFallback = staryFallback;
        Smazat();
    }

    static void Smazat()
    {
        EditorApplication.update -= Cekat;
        AssetDatabase.DeleteAsset("Assets/SCRIPTS/Editor");
    }
}
