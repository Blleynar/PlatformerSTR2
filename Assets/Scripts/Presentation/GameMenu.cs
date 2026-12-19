using UnityEngine;
using System.Collections.Generic;

public sealed class GameMenu : MonoBehaviour
{
    public NeonRun game;
    const int W=960,H=540;
    const int navy=0x0b1026,aqua=0x47fce2,gold=0xffc64a,pink=0xff456e;
    static Color32 C(int n)=>new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);
    GUIStyle font;
    void Panel(int x,int y,int w,int h,int color,float opacity=1)
    {
        Color c=C(color);c.a=opacity;
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void TextAt(int x,int y,string text,int size,int color=0xffffff)
    {
        font.fontSize=size;
        font.normal.textColor=C(color);
        GUI.Label(new Rect(x,y,940,size+12),text,font);
    }
    bool Button(int x,int y,string title,bool primary=false)
    {
        Rect r=new Rect(x,y,302,47);
        bool over=r.Contains(Event.current.mousePosition);
        Panel(x,y,302,47,over?0xffde81:primary?aqua:0x282e51);
        TextAt(x+18,y+6,title,19,primary||over?navy:0xffffff);
        TextAt(x+270,y+5,">",20,primary||over?navy:aqua);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void OnGUI()
    {
        if(!game||!game.display.frame)return;
        var old=GUI.matrix;
        font??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,padding=new RectOffset(),alignment=TextAnchor.MiddleLeft};
        float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
        Panel(0,0,Screen.width,Screen.height,navy);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-W*scale)/2,(Screen.height-H*scale)/2,0),Quaternion.identity,Vector3.one*scale);
        GUI.BeginGroup(new Rect(0,0,W,H));
        if(Event.current.type==EventType.Repaint){
            game.display.Render(Time.time);
            GUI.DrawTexture(new Rect(0,0,W,H),game.display.frame);
        }
        if(game.page==Page.Game){
            Panel(19,17,305,64,navy,.92f);
            TextAt(34,21,"0"+(game.level+1)+"   /   "+game.levels[game.level].title,17);
            for(int i=0;i<game.player.maxHealth;i++)Panel(35+155*i/game.player.maxHealth,56,Mathf.Max(1,155/game.player.maxHealth-3),9,i<game.hero.hp?pink:0x444567);
            Panel(205,57,99,6,0x35395d);
            Panel(205,57,(int)(99*game.hero.x/game.Width),6,aqua);
            Panel(604,17,337,47,navy,.92f);
            if(game.Locked && game.hero.x>3820)TextAt(367,21,"СТРАЖ ЯДРА",21,pink);
            TextAt(620,24,"Монеты  "+game.collected,18,gold);
            TextAt(775,24,"Очки  "+game.Score,18,aqua);
        }
        else if(game.page==Page.Main||game.page==Page.Pause){
            bool paused=game.page==Page.Pause;
            Panel(49,61,377,413,navy,.94f);
            Panel(49,61,88,5,aqua);
            TextAt(85,94,"N E O N    /    0 1 — 0 3",16,aqua);
            TextAt(87,125,paused?"ПАУЗА":"NEON RUN",51,pink);
            TextAt(84,122,paused?"ПАУЗА":"NEON RUN",51);
            TextAt(87,197,"Гонка над городом",19,0xcac2ef);
            if(Button(86,paused?258:236,paused?"Продолжить":"Играть",true)){
                if(paused)game.page=Page.Game;else game.Begin();
            }
            if(!paused && Button(86,292,"Выбор уровня"))game.page=Page.Levels;
            if(Button(86,paused?318:348,"Управление")){game.back=game.page;game.page=Page.Guide;}
            if(Button(86,paused?378:404,paused?"В главное меню":"Выход")){
                if(paused){game.Begin();game.page=Page.Main;}
                else{
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying=false;
#else
                    Application.Quit();
#endif
                }
            }
        }
        else if(game.page==Page.Levels){
            Panel(49,61,377,413,navy,.96f);
            Panel(49,61,88,5,aqua);
            TextAt(85,93,"Выбор уровня",32);
            TextAt(86,148,"Один уровень со своим счётом",16,aqua);
            for(int i=0;i<game.levels.Length;i++)
                if(Button(86,201+i*60,"0"+(i+1)+"    "+game.levels[i].title,i==0))game.Begin(i);
            if(Button(86,399,"Назад"))game.page=Page.Main;
        }
        else if(game.page==Page.Lost){
            Panel(292,143,376,258,navy,.95f);
            TextAt(329,169,"Попытка окончена",26,pink);
            TextAt(329,212,"Очки за попытку   "+(game.AttemptScore),17);
            if(Button(329,260,"Повторить уровень",true))game.Load(game.level);
            if(Button(329,320,"Главное меню")){game.Begin();game.page=Page.Main;}
        }
        else{
            Panel(196,42,568,456,navy,.96f);
            Panel(196,42,106,5,aqua);
            bool guide=game.page==Page.Guide;
            TextAt(235,69,guide?"Управление":game.singleLevel?"Уровень пройден":"Забег завершён",34,aqua);
            string[] rows=guide?new[]{"Движение","Прыжок","Стрельба по ходу движения","Пауза","Повтор после гибели"}:
                new[]{game.singleLevel?"Уровень":"Пройдено уровней","Монеты   × 10","Враги   × 100","Смерти","Время"};
            string[] values=guide?new[]{"A / D  или  ← / →","Пробел / W / ↑","ЛКМ / J / Ctrl","Esc","R"}:
                new[]{game.singleLevel?game.levels[game.level].title:"3 / 3",game.collected.ToString(),game.kills.ToString(),game.deaths.ToString(),System.TimeSpan.FromSeconds(game.elapsed).ToString(@"hh\:mm\:ss")};
            for(int i=0;i<5;i++){
                TextAt(236,135+i*42,rows[i],18);
                TextAt(550,135+i*42,values[i],18,gold);
            }
            TextAt(236,355,guide?"Доберись до портала. В финале победи стража.":"ИТОГО     "+game.Score+"  ОЧКОВ",guide?17:24,aqua);
            if(Button(236,417,guide?"Назад":"Главное меню",true)){
                if(guide)game.page=game.back;else{game.Begin();game.page=Page.Main;}
            }
        }
        GUI.EndGroup();
        GUI.matrix=old;
    }
}
