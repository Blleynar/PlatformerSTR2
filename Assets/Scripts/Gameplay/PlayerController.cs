using UnityEngine;
using System.Collections.Generic;

public sealed class PlayerController : MonoBehaviour
{
    [Min(1)] public int maxHealth=5;
    [Min(1)] public float moveSpeed=116,jumpSpeed=267,gravity=620;
    [Min(.01f)] public float fireInterval=.18f;
    internal float grace,buffer;
    internal Actor Spawn(Vector2 pos)
    {
        grace=buffer=0;
        transform.position=LevelLayout.Position(pos.x,pos.y);
        return new Actor{x=pos.x,y=pos.y,grounded=true,hp=maxHealth};
    }
    internal void Step(NeonRun game,float dt,int move,bool fire)
    {
        var p=game.hero;
        p.flash-=dt;
        p.cool-=dt;
        p.x=Mathf.Clamp(p.x+move*moveSpeed*dt,6,game.Width-6);
        if(move!=0)p.dir=move;
        grace=p.grounded ? .09f:grace-dt;
        if(buffer>0 && grace>0){p.vy=-jumpSpeed;buffer=grace=0;}
        buffer-=dt;
        float old=p.y;
        p.vy+=gravity*dt;
        p.y+=p.vy*dt;
        p.grounded=false;
        foreach(var r in game.Ground)game.Land(r,old);
        foreach(var f in game.ferries)game.Land(f.rect,old);
        game.Interact();
        if(p.y>286){p.hp=0;return;}
        if(fire && p.cool<=0)
        {
            game.weapons.shots.Add(new Shot{pos=p.Body.center,velocity=Vector2.right*p.dir*game.weapons.playerSpeed});
            p.cool=fireInterval;
        }
        transform.position=LevelLayout.Position(p.x,p.y);
    }
}
