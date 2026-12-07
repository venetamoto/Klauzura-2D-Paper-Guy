using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Jednorazove: v levelech Ines (Ines, ines 2) se hrdina pri padu / mimo level rozpadne jako u Varvary.
// Hrdina dostane MimoSesit s 6 kresbami rozpadu; kdyz scena nema Camera_Bounds, vytvori se hranice podle levelu.
[InitializeOnLoad]
public static class InesRozpadOnce
{
    const string klic = "InesRozpadOnce_v1";

    static InesRozpadOnce()
    {
        if (EditorPrefs.GetBool(klic)) return;
        EditorApplication.update += Cekej;
    }

    static void Cekej()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        EditorApplication.update -= Cekej;

        Sprite[] rozpad = new Sprite[6];
        for (int i = 0; i < 6; i++)
        {
            rozpad[i] = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Hrdina/Rozpad/Kresba_Rozpad_" + (i + 1) + ".png");
            if (rozpad[i] == null)
            {
                Debug.LogError("InesRozpadOnce: chybi kresba rozpadu " + (i + 1));
                return;
            }
        }

        bool ok = Udelej("Assets/Scenes/Ines.unity", rozpad) && Udelej("Assets/Scenes/ines 2.unity", rozpad) && BilaJidla("Assets/Scenes/Varvara.unity") && BilaJidla("Assets/Scenes/VarvaraKonec.unity");
        if (!ok) return;

        EditorPrefs.SetBool(klic, true);
        Debug.Log("InesRozpadOnce: hotovo");
        AssetDatabase.DeleteAsset("Assets/SCRIPTS/Editor");
    }

    static bool Udelej(string cesta, Sprite[] rozpad)
    {
        Scene s = SceneManager.GetSceneByPath(cesta);
        bool otevrel = false;
        if (!s.isLoaded)
        {
            s = EditorSceneManager.OpenScene(cesta, OpenSceneMode.Additive);
            otevrel = true;
        }

        GameObject hrdina = null;
        BoxCollider2D bounds = null;
        foreach (GameObject r in s.GetRootGameObjects())
        {
            foreach (Transform t in r.GetComponentsInChildren<Transform>(true))
            {
                if (hrdina == null && t.CompareTag("Player") && t.GetComponent<Rigidbody2D>() != null) hrdina = t.gameObject;
                if (bounds == null && t.name == "Camera_Bounds") bounds = t.GetComponent<BoxCollider2D>();
            }
        }
        if (hrdina == null)
        {
            Debug.LogError("InesRozpadOnce: ve scene " + s.name + " neni hrdina s tagem Player");
            if (otevrel && SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(s, true);
            return false;
        }

        MimoSesit ms = hrdina.GetComponent<MimoSesit>();
        if (ms == null) ms = Undo.AddComponent<MimoSesit>(hrdina);
        Undo.RecordObject(ms, "rozpad");
        ms.rozpad = rozpad;
        ms.rozpadTime = 1.2f;
        ms.delay = 0.6f;
        ms.okraj = 0.5f;

        if (ms.sesit == null)
        {
            if (bounds == null) bounds = Hranice(s, hrdina);
            ms.sesit = bounds;
        }
        PrefabUtility.RecordPrefabInstancePropertyModifications(ms);
        Debug.Log("InesRozpadOnce: " + s.name + " - hrdina " + hrdina.name + ", hranice " + ms.sesit.bounds);

        EditorSceneManager.MarkSceneDirty(s);
        bool ok = EditorSceneManager.SaveScene(s);
        if (otevrel && SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(s, true);
        return ok;
    }

    // jidlo ve Varvare: bila barva SpriteRendereru, aby byla videt zelena kresba (cervene/modre odstiny ji zcernaly)
    static bool BilaJidla(string cesta)
    {
        Scene s = SceneManager.GetSceneByPath(cesta);
        bool otevrel = false;
        if (!s.isLoaded)
        {
            s = EditorSceneManager.OpenScene(cesta, OpenSceneMode.Additive);
            otevrel = true;
        }
        int pocet = 0;
        foreach (GameObject r in s.GetRootGameObjects())
        {
            foreach (EdibleCollectible e in r.GetComponentsInChildren<EdibleCollectible>(true))
            {
                foreach (SpriteRenderer sr in e.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    Undo.RecordObject(sr, "bila jidla");
                    sr.color = Color.white;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
                    pocet++;
                }
            }
        }
        Debug.Log("InesRozpadOnce: Varvara - bila barva u " + pocet + " jidel");
        EditorSceneManager.MarkSceneDirty(s);
        bool ok = EditorSceneManager.SaveScene(s);
        if (otevrel && SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(s, true);
        return ok;
    }

    // hranice levelu podle vsech kreseb a pevnych colideru (bez hrdiny), nahore volno
    static BoxCollider2D Hranice(Scene s, GameObject hrdina)
    {
        bool prvni = true;
        Bounds b = new Bounds();
        foreach (GameObject r in s.GetRootGameObjects())
        {
            foreach (SpriteRenderer sr in r.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr.transform.IsChildOf(hrdina.transform) || sr.sprite == null) continue;
                if (prvni) { b = sr.bounds; prvni = false; }
                else b.Encapsulate(sr.bounds);
            }
            foreach (Collider2D c in r.GetComponentsInChildren<Collider2D>(true))
            {
                if (c.transform.IsChildOf(hrdina.transform) || c.isTrigger || !c.enabled) continue;
                if (prvni) { b = c.bounds; prvni = false; }
                else b.Encapsulate(c.bounds);
            }
        }
        GameObject g = new GameObject("Camera_Bounds");
        Undo.RegisterCreatedObjectUndo(g, "hranice");
        SceneManager.MoveGameObjectToScene(g, s);
        g.layer = 2;
        g.transform.position = new Vector3(b.center.x, b.center.y + 10f, 0f);
        BoxCollider2D box = g.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(b.size.x + 2f, b.size.y + 22f);
        return box;
    }
}
