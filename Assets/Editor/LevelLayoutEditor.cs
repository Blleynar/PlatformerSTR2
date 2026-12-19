using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LevelLayout))]
public class LevelLayoutEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var level=(LevelLayout)target;
        var game=level.GetComponentInParent<NeonRun>(true);
        if(!game || Application.isPlaying)return;
        EditorGUILayout.HelpBox("В режиме Play карта загружается из объектов этой группы. Старт игрока задаёт Checkpoints / Spawn.",MessageType.Info);
        if(!GUILayout.Button("Показать уровень в Scene"))return;
        foreach(var map in game.levels){
            Undo.RecordObject(map.gameObject,"Show level");
            map.gameObject.SetActive(map==level);
        }
        foreach(var piece in level.GetComponentsInChildren<LevelPiece>()){
            if(piece.kind!=PieceKind.Spawn)continue;
            Undo.RecordObject(game.player.transform,"Show level");
            game.player.transform.position=piece.transform.position;
            break;
        }
        var view=EditorWindow.GetWindow<SceneView>();
        view.in2DMode=true;
        view.Frame(new Bounds(Vector3.zero,new Vector3(18,10,1)),true);
    }
}
