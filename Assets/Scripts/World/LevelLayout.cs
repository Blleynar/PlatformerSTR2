using UnityEngine;
using System.Collections.Generic;

public sealed class LevelLayout : MonoBehaviour
{
    public string title;
    public static Vector3 Position(float x,float y)=>new Vector3((x-240)/27,(135-y)/27,0);
    public static Vector2 Point(Transform t)=>new Vector2(t.position.x*27+240,135-t.position.y*27);
    internal void Load(NeonRun g)
    {
        var ground=new List<Rect>();
        g.foes.Clear();g.guardian=null;g.coins.Clear();g.medicine.Clear();
        g.pads.Clear();g.spikes.Clear();g.lasers.Clear();g.ferries.Clear();
        g.Width=480;
        foreach(var item in GetComponentsInChildren<LevelPiece>()){
            if(!item.enabled)continue;
            var p=item.Point;

            switch(item.kind){
                case PieceKind.Floor: ground.Add(item.Area(270-p.y));break;
                case PieceKind.Deck: ground.Add(item.Area(10));break;
                case PieceKind.Ferry: g.ferries.Add(new Ferry{rect=item.Area(10),start=p.x,source=item.transform});break;
                case PieceKind.Spring: g.pads.Add(item.Area(5));break;
                case PieceKind.Spikes: g.spikes.Add(item.Area(10));break;
                case PieceKind.Laser: g.lasers.Add(item.Area(63));break;
                case PieceKind.Coin: g.coins.Add(item);break;
                case PieceKind.Medkit: g.medicine.Add(item);break;
                case PieceKind.Spawn: g.hero=g.player.Spawn(p);break;
                case PieceKind.Portal: g.Exit=item.Area(41);break;
            }
            g.Width=Mathf.Max(g.Width,p.x+item.width);
        }
        g.Ground=ground.ToArray();
        foreach(var enemy in GetComponentsInChildren<EnemyController>()){
            if(!enemy.enabled)continue;

            var e=enemy.Spawn(Point(enemy.transform));
            g.foes.Add(e);
            if(enemy.kind==EnemyKind.Guardian)g.guardian=e;
        }
    }
}
public class Ferry { public Rect rect; public float start; public Transform source; }

