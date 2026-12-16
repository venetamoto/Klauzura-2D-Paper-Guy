using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CheckpointSkrytOnce
{
    const string klic = "CheckpointSkrytOnce_v1";
    const string cesta = "Assets/Scenes/Varvara.unity";

    static CheckpointSkrytOnce()
    {
        EditorApplication.update += Cekat;
    }

    static void Cekat()
    {
        if (EditorPrefs.GetBool(klic)) { Smazat(); return; }
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        EditorApplication.update -= Cekat;
        Scene sc = SceneManager.GetSceneByPath(cesta);
        bool otevrena = sc.isLoaded;
        if (!otevrena) sc = EditorSceneManager.OpenScene(cesta, OpenSceneMode.Additive);
        int pocet = 0;
        foreach (GameObject r in sc.GetRootGameObjects())
            if (r.name.StartsWith("checkpoint"))
                foreach (SpriteRenderer sr in r.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    Undo.RecordObject(sr, "checkpoint");
                    sr.enabled = false;
                    pocet++;
                }
        Debug.Log("CheckpointSkrytOnce: skryto " + pocet);
        EditorSceneManager.MarkSceneDirty(sc);
        if (!EditorSceneManager.SaveScene(sc)) { Debug.LogError("CheckpointSkrytOnce: nepodarilo se ulozit"); return; }
        EditorPrefs.SetBool(klic, true);
        if (!otevrena) EditorSceneManager.CloseScene(sc, true);
        Smazat();
    }

    static void Smazat()
    {
        EditorApplication.update -= Cekat;
        AssetDatabase.DeleteAsset("Assets/SCRIPTS/Editor");
    }
}
