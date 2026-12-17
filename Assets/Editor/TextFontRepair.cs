using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class TextFontRepair
{
    private const string Title = "Music Folders";
    private const string DefaultFontName = "LiberationSans SDF";
    private const string TextResourcesMenu = "Window/TextMeshPro/Import TMP Essential Resources";

    public static bool TryGetFont(out TMP_FontAsset font)
    {
        font = Resources.Load("TMP Settings") != null ? TMP_Settings.defaultFontAsset : null;

        if (font == null)
            font = FindDefaultFont();

        if (font != null)
            return true;

        EditorUtility.DisplayDialog(Title,
            "Не найден шрифт TextMeshPro. Сейчас откроется окно импорта: нажмите Import, затем повторите команду.",
            "Понятно");
        EditorApplication.ExecuteMenuItem(TextResourcesMenu);

        return false;
    }

    [MenuItem("Music Folders/Исправить шрифты")]
    private static void Repair()
    {
        if (TryGetFont(out TMP_FontAsset font) == false)
            return;

        int repairedCount = RepairPrefabs(font) + RepairScene(font);

        AssetDatabase.SaveAssets();
        Debug.Log($"Шрифт назначен. Исправлено текстов: {repairedCount}");
    }

    private static TMP_FontAsset FindDefaultFont()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets" }))
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));

            if (font != null && font.name == DefaultFontName)
                return font;
        }

        return null;
    }

    private static int RepairPrefabs(TMP_FontAsset font)
    {
        int repairedCount = 0;

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (prefab == null || HasTextWithoutFont(prefab) == false)
                continue;

            GameObject contents = PrefabUtility.LoadPrefabContents(path);
            repairedCount += AssignFont(contents.GetComponentsInChildren<TMP_Text>(true), font, path);
            PrefabUtility.SaveAsPrefabAsset(contents, path);
            PrefabUtility.UnloadPrefabContents(contents);
        }

        return repairedCount;
    }

    private static int RepairScene(TMP_FontAsset font)
    {
        int repairedCount = 0;

        foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            repairedCount += AssignFont(root.GetComponentsInChildren<TMP_Text>(true), font, "сцена");

        if (repairedCount > 0)
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        return repairedCount;
    }

    private static bool HasTextWithoutFont(GameObject prefab)
    {
        foreach (TMP_Text text in prefab.GetComponentsInChildren<TMP_Text>(true))
        {
            if (text.font == null)
                return true;
        }

        return false;
    }

    private static int AssignFont(TMP_Text[] texts, TMP_FontAsset font, string place)
    {
        int repairedCount = 0;

        foreach (TMP_Text text in texts)
        {
            if (text.font != null)
                continue;

            text.font = font;
            EditorUtility.SetDirty(text);
            repairedCount++;
            Debug.Log($"Назначен шрифт: {text.name} ({place})");
        }

        return repairedCount;
    }
}
