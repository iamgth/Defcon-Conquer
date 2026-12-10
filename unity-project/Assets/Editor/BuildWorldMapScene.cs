#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BuildWorldMapScene
{
    private const string ScenePath = "Assets/Scenes/WorldMap.unity";
    private const string MapPath = "Assets/Resources/WorldMap.png";

    [MenuItem("Conquer/Build Full-Screen Map Scene")]
    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(MapPath) == null)
        {
            Debug.LogError("WorldMap.png is missing from Assets/Resources.");
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        new GameObject("Conquer Full-Screen World Map").AddComponent<WorldMapGame>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(ScenePath);
        Debug.Log("World map scene created. Press Play to launch the campaign screen.");
    }
}
#endif
