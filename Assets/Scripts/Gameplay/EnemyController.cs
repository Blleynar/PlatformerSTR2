using UnityEngine;
using System.Collections.Generic;

public enum EnemyKind { Melee, Shooter, Guardian }
public sealed class EnemyController : MonoBehaviour
{
    public EnemyKind kind;
    [Min(1)] public int health=3;
    [Min(8)] public float patrolRadius=50;
    [Min(0)] public float speed=36;
    public Actor Spawn(Vector2 pos)
    {
        return new Actor{source=transform,x=pos.x,y=pos.y,home=new Rect(pos.x-patrolRadius,pos.y,2*patrolRadius,0),
            dir=-1,ranged=kind!=EnemyKind.Melee,hp=health,cool=1,brain=this};
    }
    internal void Step(Actor e,NeonRun game,float dt)
    {
        var p=game.hero;
        var guardian=game.guardian;
        var shots=game.weapons.shots;
        e.flash-=dt;
        e.cool-=dt;
        Vector2 aim=p.Body.center-e.Body.center;
        if(e.ranged)
        {
            e.dir=aim.x>0?1:-1;
            if(e.cool<=0 && aim.magnitude<(e==guardian?260:172))
            {
                Vector2 forward=aim.sqrMagnitude>.001f?aim.normalized:Vector2.right*e.dir;
                float speed=e==guardian?game.weapons.bossSpeed:game.weapons.enemySpeed;
                shots.Add(new Shot{pos=e.Body.center,velocity=forward*speed,hostile=true});
                if(e==guardian){
                    Vector2 side=new Vector2(-forward.y,forward.x)*.33f;
                    for(int sign=-1;sign<=1;sign+=2)
                        shots.Add(new Shot{pos=e.Body.center,velocity=(forward+side*sign).normalized*speed,hostile=true});
                }
                e.cool=e==guardian?1.12f:1.85f;
            }
        }
        else
        {
            if(Mathf.Abs(aim.y)<22 && Mathf.Abs(aim.x)<62)e.dir=aim.x>0?1:-1;
            e.x+=e.dir*this.speed*dt;
            if(e.x<e.home.x+7||e.x>e.home.xMax-7)
            {
                e.x=Mathf.Clamp(e.x,e.home.x+7,e.home.xMax-7);
                e.dir=-e.dir;
            }
        }
        if(e.Body.Overlaps(p.Body)) game.Hurt();
        transform.position=LevelLayout.Position(e.x,e.y);
    }
}
