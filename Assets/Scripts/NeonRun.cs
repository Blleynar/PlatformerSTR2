using UnityEngine.InputSystem;
using UnityEngine;
using System.Collections.Generic;

internal enum Page { Main, Levels, Guide, Game, Pause, Lost, Results }

public sealed class NeonRun : MonoBehaviour
{
    public PlayerController player;
    public ProjectileSystem weapons;
    public PixelRenderer display;
    public LevelLayout[] levels;
    internal Page page,back;
    internal readonly List<LevelPiece> coins=new(),medicine=new();
    internal readonly List<Actor> foes=new();
    internal readonly List<Rect> spikes=new(),pads=new(),lasers=new();
    internal readonly List<Ferry> ferries=new();
    internal Actor hero,guardian;
    internal bool Locked=>guardian!=null && guardian.hp>0;
    internal float clock,elapsed,scroll,walk,Width;
    internal Rect[] Ground;
    internal Rect Exit;
    internal int collected,kills,deaths,level;
    internal bool singleLevel;
    internal int Score=>collected*10+kills*100;
    int bankCoins,bankKills;
    internal int AttemptScore=>Score-bankKills*100-bankCoins*10;

    void Start()
    {
        foreach(var sr in GetComponentsInChildren<SpriteRenderer>(true))sr.enabled=false;
        Begin();
        page=Page.Main;
    }
    internal void Begin(int selected=-1)
    {
        bankCoins=bankKills=deaths=0;
        elapsed=0;
        singleLevel=selected>=0;
        Load(singleLevel?selected:0);
    }
    readonly List<GameObject> consumed=new();
    internal void Consume(GameObject item)
    {
        consumed.Add(item);
        item.SetActive(false);
    }
    internal void Load(int index)
    {
        foreach(var item in consumed)item.SetActive(true);
        consumed.Clear();
        foreach(var e in foes)e.source.position=LevelLayout.Position(e.home.center.x,e.home.y);
        foreach(var f in ferries)f.source.position=LevelLayout.Position(f.start,f.rect.y);
        level=index;
        page=Page.Game;
        collected=bankCoins; kills=bankKills;
        scroll=walk=clock=0;
        weapons.shots.Clear();
        for(int i=0;i<levels.Length;i++)levels[i].gameObject.SetActive(i==level);
        levels[level].Load(this);
        display.Prepare(this);
    }
    void Update()
    {
        if(!Application.isPlaying)return;
        var k=Keyboard.current;
        if(k==null)return;
        if(k.escapeKey.wasPressedThisFrame)
        {
            if(page==Page.Levels)page=Page.Main;
            else if(page==Page.Guide)page=back;
            else if(page==Page.Game)page=Page.Pause;
            else if(page==Page.Pause)page=Page.Game;
            return;
        }
        if(page==Page.Lost && k.rKey.wasPressedThisFrame){Load(level);return;}
        if(page!=Page.Game)return;
        elapsed+=Time.deltaTime;
        int move=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
        if(k.spaceKey.wasPressedThisFrame||k.wKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame)player.buffer=.12f;
        bool fire=k.jKey.isPressed||k.leftCtrlKey.isPressed||Mouse.current?.leftButton.isPressed==true;
        walk=move==0?0:walk+Time.deltaTime*14;
        float dt=Mathf.Min(Time.deltaTime,.08f);
        int steps=Mathf.CeilToInt(dt*120);
        for(int i=0;i<steps;i++)
            if(Tick(dt/steps,move,fire)) break;
        scroll=Mathf.Clamp(hero.x-174,0,Width-480);
        if(hero.hp<=0){deaths++;page=Page.Lost;}
    }
    bool Tick(float dt,int move,bool fire)
    {
        Actor p=hero;
        MoveBoats(dt);
        player.Step(this,dt,move,fire);
        if(p.hp<=0)return true;
        foreach(var e in foes)e.brain.Step(e,this,dt);
        weapons.Step(dt,this);
        if(p.hp<=0)return true;
        for(int i=coins.Count-1;i>=0;i--)
            if(Mathf.Abs(p.x-coins[i].Point.x)<11 && Mathf.Abs(p.y-10-coins[i].Point.y)<19)
            {Consume(coins[i].gameObject);coins.RemoveAt(i);collected++;}
        if(!Locked && p.Body.Overlaps(Exit))
        {
            bankCoins=collected; bankKills=kills;
            if(singleLevel||level==2)page=Page.Results;
            else Load(level+1);
            return true;
        }
        return false;
    }
    internal void Hurt()
    {
        if(hero.flash>0)return;
        hero.hp--;
        hero.flash=1.2f;
    }
    internal bool Live(Rect laser)=>Mathf.Repeat(clock+laser.x*.01f,3.2f)<1.35f;

    void MoveBoats(float dt)
    {
        clock+=dt;
        foreach(var f in ferries){
            float next=f.start+82*(1-Mathf.Cos(clock*1.35f));
            if(hero.grounded && hero.y==f.rect.y && hero.x>=f.rect.x-5 && hero.x<=f.rect.xMax+5)
                hero.x+=next-f.rect.x;
            f.rect.x=next;
            f.source.position=LevelLayout.Position(next,f.rect.y);
        }
    }
    internal void Land(Rect r,float old)
    {
        if(old<=r.y && hero.y>=r.y && hero.x+5>r.x && hero.x-5<r.xMax)
        {hero.y=r.y;hero.vy=0;hero.grounded=true;}
    }
    internal void Interact()
    {
        foreach(var r in pads)
            if(hero.grounded && Mathf.Abs(hero.y-r.yMax)<.01f && hero.Body.Overlaps(r))
            {hero.vy=-410;hero.grounded=false;player.grace=player.buffer=0;}
        foreach(var r in spikes)if(hero.Body.Overlaps(r))Hurt();
        foreach(var r in lasers)if(Live(r)&&hero.Body.Overlaps(r))Hurt();
        for(int i=medicine.Count-1;i>=0;i--)
            if(hero.hp>0 && hero.hp<player.maxHealth && Vector2.Distance(hero.Body.center,medicine[i].Point)<15)
            {hero.hp=Mathf.Min(hero.hp+2,player.maxHealth);Consume(medicine[i].gameObject);medicine.RemoveAt(i);}
    }
}

