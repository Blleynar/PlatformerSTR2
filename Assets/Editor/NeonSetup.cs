using UnityEditor;
public static class NeonSetup
{
    [MenuItem("Neon Run/Open game scene")]
    public static void Build()
    {
        if(UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
    }
}
