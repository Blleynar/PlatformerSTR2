using UnityEngine;
using System.Collections.Generic;

public class Shot
    {
        public Vector2 pos,velocity;
        public bool hostile;
    }
public sealed class ProjectileSystem : MonoBehaviour
{
    [Min(1)] public float playerSpeed=305, enemySpeed=165, bossSpeed=190;
    internal readonly List<Shot> shots=new();
    internal void Step(float dt,NeonRun game)
    {
        var p=game.hero;
        var foes=game.foes;
        for(int i=shots.Count-1;i>=0;i--)
        {
            var s=shots[i];
            s.pos+=s.velocity*dt;
            bool hit=s.pos.x<0||s.pos.x>game.scroll+510||s.pos.x<game.scroll-30||s.pos.y<0||s.pos.y>270;
            if(s.hostile)
            {
                if(p.Body.Contains(s.pos)){game.Hurt();hit=true;}
            }
            else for(int j=foes.Count-1;j>=0;j--)
            {
                var e=foes[j];
                if(!e.Body.Contains(s.pos))continue;
                if(e==game.guardian && Mathf.Abs(e.x-p.x)>260){hit=true;break;}
                e.flash=.09f;
                if(--e.hp==0){e.source.position=LevelLayout.Position(e.home.center.x,e.home.y);game.Consume(e.source.gameObject);foes.RemoveAt(j);game.kills++;}
                hit=true;
                break;
            }
            if(hit)shots.RemoveAt(i);
        }
    }
}


