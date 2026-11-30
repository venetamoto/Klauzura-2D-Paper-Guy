using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class MavaniOnce
{
    const string klic = "MavaniOnce_v1";
    static string[] snimky = { "Assets/Art/Hrdina/Mavani/Kresba_Mava_1.png", "Assets/Art/Hrdina/Mavani/Kresba_Mava_2.png" };

    static MavaniOnce()
    {
        if (EditorPrefs.GetBool(klic)) return;
        EditorApplication.update += Krok;
    }

    static void Krok()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        EditorApplication.update -= Krok;

        foreach (string c in snimky)
        {
            TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(c);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 110;
            TextureImporterSettings t = new TextureImporterSettings();
            imp.ReadTextureSettings(t);
            t.spriteAlignment = (int)SpriteAlignment.Custom;
            t.spritePivot = new Vector2(0.3838f, 0.0206f);
            imp.SetTextureSettings(t);
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = true;
            imp.mipmapFilter = TextureImporterMipFilter.KaiserFilter;
            imp.mipMapBias = -0.6f;
            imp.filterMode = FilterMode.Bilinear;
            imp.ignoreMipmapLimit = true;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorApplication.update += Krok; return; }

        Sprite[] s = { AssetDatabase.LoadAssetAtPath<Sprite>(snimky[0]), AssetDatabase.LoadAssetAtPath<Sprite>(snimky[1]) };

        GameObject prefab = PrefabUtility.LoadPrefabContents("Assets/Art/player 1.prefab");
        foreach (PlayerKresba k in prefab.GetComponentsInChildren<PlayerKresba>(true)) k.mavaniSnimky = s;
        PrefabUtility.SaveAsPrefabAsset(prefab, "Assets/Art/player 1.prefab");
        PrefabUtility.UnloadPrefabContents(prefab);

        string cesta = "Assets/Scenes/Varvara.unity";
        Scene sc = SceneManager.GetSceneByPath(cesta);
        bool otevrena = sc.isLoaded;
        if (!otevrena) sc = EditorSceneManager.OpenScene(cesta, OpenSceneMode.Additive);

        PlayerController2D hrac = null;
        PlayerKresba kresba = null;
        foreach (GameObject g in sc.GetRootGameObjects())
        {
            if (hrac == null) hrac = g.GetComponentInChildren<PlayerController2D>(true);
            if (kresba == null) kresba = g.GetComponentInChildren<PlayerKresba>(true);
            MavaniVOkne stare = g.GetComponent<MavaniVOkne>();
            if (stare != null) Undo.DestroyObjectImmediate(g);
        }
        if (kresba != null)
        {
            Undo.RecordObject(kresba, "mavani");
            kresba.mavaniSnimky = s;
            PrefabUtility.RecordPrefabInstancePropertyModifications(kresba);
        }

        GameObject o = new GameObject("Mavani_V_Okne");
        Undo.RegisterCreatedObjectUndo(o, "mavani");
        SceneManager.MoveGameObjectToScene(o, sc);
        MavaniVOkne m = o.AddComponent<MavaniVOkne>();
        m.player = hrac;
        m.kresba = kresba;
        Debug.Log("Mavani: hrac " + (hrac != null) + ", kresba " + (kresba != null));

        EditorSceneManager.MarkSceneDirty(sc);
        if (!EditorSceneManager.SaveScene(sc)) { Debug.LogError("MavaniOnce: nepodarilo se ulozit"); return; }
        if (!otevrena) EditorSceneManager.CloseScene(sc, true);
        EditorPrefs.SetBool(klic, true);
        Debug.Log("MavaniOnce hotovo");
        AssetDatabase.DeleteAsset("Assets/SCRIPTS/Editor");
    }
}
