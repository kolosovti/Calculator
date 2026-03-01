#if UNITY_EDITOR
using System.IO;
using Calculator.Root;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Calculator.EditorTools
{

public static class CalculatorProjectSetupEditor
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string UiPrefabsFolder = "Assets/App/Prefabs/UI";
    private const string AppPrefabsFolder = "Assets/App/Prefabs/App";
    private const string StateFileName = "calculator_state.json";

    [MenuItem("Tools/Calculator/Generate Scene and Prefabs")]
    public static void GenerateSceneAndPrefabs()
    {
        EnsureFolders();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CalculatorUiReferences uiReferences = CalculatorUiFactory.CreateUiHierarchy();

        GameObject applicationObject = new GameObject("CalculatorApplication");
        CalculatorApplication calculatorApplication = applicationObject.AddComponent<CalculatorApplication>();
        calculatorApplication.Configure(uiReferences.CalculatorView, uiReferences.DialogView);

        SavePrefabs(uiReferences);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/Calculator/Generate Scene and Prefabs", true)]
    private static bool ValidateGenerateSceneAndPrefabs()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("Tools/Calculator/Reset Persistent Data")]
    public static void ResetPersistentData()
    {
        string persistentDataPath = Application.persistentDataPath;
        string stateFilePath = Path.Combine(persistentDataPath, StateFileName);

        bool removedStateFile = false;

        if (File.Exists(stateFilePath))
        {
            File.Delete(stateFilePath);
            removedStateFile = true;
        }

        Debug.Log(removedStateFile
            ? $"Calculator persistent data reset. Removed: {stateFilePath}"
            : $"Calculator persistent data reset. File not found: {stateFilePath}");
    }

    [MenuItem("Tools/Calculator/Reset Persistent Data", true)]
    private static bool ValidateResetPersistentData()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    private static void SavePrefabs(CalculatorUiReferences uiReferences)
    {
        GameObject cardRoot = uiReferences.CalculatorView.gameObject;
        GameObject screenRoot = cardRoot.transform.parent != null ? cardRoot.transform.parent.gameObject : cardRoot;
        GameObject dialogRoot = uiReferences.DialogView.gameObject;

        GameObject cardPrefab = PrefabUtility.SaveAsPrefabAsset(cardRoot, Path.Combine(UiPrefabsFolder, "CalculatorCard.prefab"));
        GameObject dialogPrefab = PrefabUtility.SaveAsPrefabAsset(dialogRoot, Path.Combine(UiPrefabsFolder, "ErrorDialog.prefab"));
        GameObject screenPrefab = PrefabUtility.SaveAsPrefabAsset(screenRoot, Path.Combine(UiPrefabsFolder, "CalculatorScreen.prefab"));

        GameObject applicationPrefabSource = new GameObject("CalculatorApplication");
        applicationPrefabSource.AddComponent<CalculatorApplication>();
        GameObject applicationPrefab = PrefabUtility.SaveAsPrefabAsset(
            applicationPrefabSource,
            Path.Combine(AppPrefabsFolder, "CalculatorApplication.prefab"));
        UnityEngine.Object.DestroyImmediate(applicationPrefabSource);

        bool cardSuccess = cardPrefab != null;
        bool dialogSuccess = dialogPrefab != null;
        bool screenSuccess = screenPrefab != null;
        bool appSuccess = applicationPrefab != null;

        if (!cardSuccess || !dialogSuccess || !screenSuccess || !appSuccess)
        {
            throw new UnityException("Failed to save one or more prefabs.");
        }
    }

    private static void EnsureFolders()
    {
        EnsureFolder("Assets/App/Prefabs");
        EnsureFolder(UiPrefabsFolder);
        EnsureFolder(AppPrefabsFolder);
    }

    private static void EnsureFolder(string folderPath)
    {
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            string parent = Path.GetDirectoryName(folderPath)?.Replace('\\', '/');
            string name = Path.GetFileName(folderPath);

            if (!string.IsNullOrWhiteSpace(parent) && !string.IsNullOrWhiteSpace(name))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }
}

}
#endif
