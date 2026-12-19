using UnityEngine;
using System.Collections.Generic;

public sealed class PixelRenderer : MonoBehaviour
{
    NeonRun game;
    internal void Prepare(NeonRun session)
    {
        game=session;
        if(!frame)frame=new Texture2D(960,540,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,hideFlags=HideFlags.HideAndDontSave};
        MakeSky();
    }
    void OnDestroy(){if(frame)Destroy(frame);}
    const int W=960,H=540;
    Color32[] pixels,sky;
    internal Texture2D frame;


    int palette=-1;
    const int navy=0x0b1026, aqua=0x47fce2, gold=0xffc64a, pink=0xff456e;
    static Color32 C(int n)=>new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);
    static int Mix(int a,int b,float t)
    {
        Color32 c=Color.Lerp(C(a),C(b),t);
        return (c.r<<16)|(c.g<<8)|c.b;
    }
    void B(int x,int y,int w,int h,int color)
    {
        int l=Mathf.Max(0,x),r=Mathf.Min(W,x+w);
        if(l>=r)return;
        var c=C(color);
        for(int j=Mathf.Max(0,y);j<Mathf.Min(H,y+h);j++)
        {
            int p=(H-1-j)*W;
            for(int i=p+l;i<p+r;i++)pixels[i]=c;
        }
    }
    void MakeSky()
    {
        if(palette==game.level)return;
        palette=game.level;
        var rng=new System.Random(game.level+232);
        pixels=sky=new Color32[W*H];
        int top=game.level==1?0x071835:0x160e39;
        int mid=game.level==1?0x235e91:game.level==0?0x75439e:0x902754;
        int low=game.level==1?0x69eddd:game.level==0?0xff9967:0xff554b;
        for(int y=0;y<H;y++)
            B(0,y,W,1,y<170?Mix(top,mid,y/170f):Mix(mid,low,(y-170)/155f));
        for(int i=0;i<460;i++)
        {
            int x=rng.Next(W),y=rng.Next(196);
            B(x,y,2,1,0xe6dfff);
            if(i%21==0){B(x-2,y,6,1,0xffeeee);B(x,y-2,1,5,0xffffff);}
        }
        for(int y=-104;y<=104;y++)
        {
            int w=(int)Mathf.Sqrt(10816-y*y);
            int c=Mix(game.level==1?0xe0ffff:0xfff4bd,game.level==1?0x47bfd9:0xff5569,(104+y)/208f);
            B(685-w,168+y,2*w,1,c);
            if(y%13==0)B(685-w,168+y,w,2,Mix(c,low,.27f));
        }
        for(int x=-192;x<193;x++)
        {
            int y=(int)(29*Mathf.Sqrt(1-x*x/37249f)-x*.24f);
            B(685+x,168+y,1,4,0xffebbe);
            B(685+x,176+y,1,1,0xffebbe);
            if(Mathf.Abs(x)>101)B(685+x,168-y-(int)(x*.48f),1,3,0xffebbe);
        }
        for(int i=0;i<60;i++)
        {
            int x=rng.Next(W),y=rng.Next(155,294);
            for(int j=0;j<7;j++)B(x+rng.Next(-60,60),y+rng.Next(9),rng.Next(10,83),rng.Next(1,5),Mix(mid,low,.57f));
        }
        for(int layer=0;layer<4;layer++)
        for(int x=-25;x<W;)
        {
            int w=rng.Next(18,49)+layer*7;
            int y=rng.Next(215,330)+layer*42;
            if(rng.Next(7)==0)y-=80;
            int c=Mix(mid,navy,.32f+layer*.21f);
            B(x,y,w,H,c);
            B(x+5,y-9,w/2,10,c);
            B(x+w/3,y-36,2,31,c);
            B(x+w/3,y-37,2,2,pink);
            B(x+w-4,y,4,H,Mix(c,mid,.35f));
            for(int j=y+6;j<H;j+=8)
            for(int k=x+4;k<x+w-7;k+=6)
                if(rng.Next(5)==0)B(k,j,3,4,Mix(c,rng.Next(2)==0?low:aqua,.18f+layer*.09f));
            if(layer>=2 && rng.Next(3)==0){
                B(x+4,y+3,4,52,pink);
                B(x+5,y+4,1,50,0xffdfca);
            }
            x+=w+rng.Next(2,14);
        }
        // Keep the skyline cool and low-contrast behind interactable objects.
        for(int y=0;y<H;y++){
            float fade=Mathf.SmoothStep(.25f,.76f,(y-90)/220f);
            for(int x=0;x<W;x++){
                int i=(H-1-y)*W+x;
                sky[i]=Color.Lerp(sky[i],C(game.level==1?0x162f46:game.level==2?0x331933:0x232244),fade);
            }
        }
        pixels=new Color32[W*H];
    }
    int X(float world)=>Mathf.RoundToInt((world-game.scroll)*2);
    void Platform(Rect r)
    {
        int x=X(r.x),y=(int)r.y*2,w=(int)r.width*2;
        if(x>W||x+w<0)return;
        bool thin=r.height==10;
        int trim=thin?0xffbe64:game.level==0?0x63ffe5:game.level==1?0x76ceff:0xb8a3ff;
        B(x-3,y-3,w+6,thin?27:H,0x06091a);
        B(x,y,w,8,trim);B(x,y,w,3,0xeaffff);
        B(x+2,y+9,w-4,9,0x374364);
        for(int i=6;i<w-9;i+=24)B(x+i,y+11,12,4,0x7187a0);
        if(thin){
            B(x+6,y+19,7,5,trim);B(x+w-13,y+19,7,5,trim);
            return;
        }
        for(int i=7;i<w-54;i+=60){
            B(x+i,y+24,55,210,0x222944);
            B(x+i+4,y+29,46,203,0x10152d);
            for(int j=0;j<5;j++)B(x+i+10,y+38+j*7,32,3,0x252c48);
            B(x+i+6,y+84,5,6,0x426580);
            if(game.level==1)B(x+i+2,y+94,50,5,0x336188);
            if(game.level==2)B(x+i+9,y+96,34,4,0x763955);
        }
        for(int j=0;j<2;j++){
            int u=x+(j==0?6:w-14);
            B(u,y-15,8,15,navy);B(u,y-15,8,6,trim);
        }
    }
    void Devices()
    {
        if(game.level==1)for(int i=0;i<W;i+=6){
            int h=492+(int)(4*Mathf.Sin(game.clock*3+i*.035f));
            B(i,h,6,60,0x143755);B(i,h,6,2,0x4388ae);
            B(i,h+8+i%17,6,2,0x246089);
        }
        foreach(var r in game.Ground)Platform(r);
        foreach(var f in game.ferries){
            int y=(int)f.rect.y*2;
            for(int i=0;i<500;i+=14)B(X(f.start)+i,y+15,7,3,0x8ac9ff);
            Platform(f.rect);
            for(int i=12;i<160;i+=42)B(X(f.rect.x)+i,y+23,15,6,aqua);
        }
        foreach(var r in game.pads){
            int x=X(r.x),y=(int)r.yMax*2;
            B(x,y-12,56,12,navy);B(x+2,y-10,52,6,0xbaff39);
            for(int j=0;j<2;j++)
            for(int i=-10;i<=10;i++)B(x+28+i,y-32+Mathf.Abs(i)-j*12+(int)(3*Mathf.Sin(game.clock*6)),1,6,0xcaff58);
        }
        foreach(var r in game.spikes){
            int x=X(r.x),y=(int)r.yMax*2;
            for(int j=0;j<r.width*2-12;j+=14)
            for(int i=0;i<7;i++){
                B(x+j+i,y-6-3*i,14-2*i,4,0xffffff);
                B(x+j+i,y-3-3*i,14-2*i,3,pink);
            }
        }
        foreach(var r in game.lasers){
            int x=X(r.x),y=(int)r.y*2;
            bool live=game.Live(r);
            int c=live?pink:Mathf.Repeat(game.clock+r.x*.01f,3.2f)>2.7f?gold:aqua;
            for(int j=0;j<2;j++){
                B(x-10,y+j*125-7,32,14,navy);
                B(x-5,y+j*125-4,22,8,c);
            }
            if(live){B(x-2,y,16,126,pink);B(x+4,y,4,126,0xffeeee);}
            else for(int i=12;i<120;i+=15)B(x+5,y+i,2,6,c);
        }
        foreach(var item in game.medicine){
            var v=item.Point;
            int x=X(v.x),y=(int)v.y*2;
            B(x-16,y-14,32,28,navy);B(x-13,y-11,26,22,0xffffff);
            B(x-8,y-3,16,6,0xec2054);B(x-3,y-8,6,16,0xec2054);
        }
    }

    void Bot(Actor a,float t)
    {
        int x=X(a.x),y=Mathf.RoundToInt(a.y*2);
        if(x< -40||x>1000)return;
        bool player=a==game.hero;
        if(player && a.flash>0 && (int)(a.flash*12)%2==1)return;
        if(a==game.guardian){
            B(x-29,y-42,58,33,0x100b23);
            B(x-25,y-38,50,21,0x96376e);
            for(int j=-1;j<=1;j+=2){
                B(x+j*20-6,y-49,12,24,pink);
                B(x+j*20-4,y-45,8,7,gold);
            }
            B(x-40,y-64,80,9,navy);B(x-39,y-63,78*a.hp/20,7,pink);
        }
        if(player){D(-14,-36,27,19,0xf2ffff);D(-9,-40,19,7,0xf2ffff);}
        int c=player?aqua:a.flash>0?0xffffff:a.ranged?gold:pink;
        int shade=Mix(c,navy,.58f);
        void D(int i,int j,int w,int h,int col)=>B(x+(a.dir==1?i:-i-w),y+j,w,h,col);
        int step=player?(game.hero.grounded?(int)(Mathf.Sin(game.walk)*4):5):a.ranged?0:(int)(Mathf.Sin(t*10)*3);
        for(int i=-1;i<=1;i+=2){
            D(i*5-4+i*step,-11,8,11,navy);
            D(i*5-3+i*step,-8,6,5,shade);
            D(i*5-3+i*step,-3,8,2,c);
        }
        if(player)for(int j=0;j<24;j++)D(-8-j,-21+(int)(3*Mathf.Sin(t*8-j*.26f)),1,6-j/6,pink);
        D(-10,-23,19,15,navy);D(-7,-20,12,9,shade);
        D(-5,-19,10,5,c);D(-8,-11,13,2,0x8183a5);
        D(-12,-34,24,14,navy);D(-8,-38,17,5,navy);
        D(-10,-32,20,10,shade);D(-7,-36,15,5,c);
        D(-9,-33,17,6,c);D(-5,-31,17,8,navy);
        D(-2,-30,13,4,c);D(4,-30,6,2,0xffffff);
        D(-12,-29,5,7,0x494869);D(-11,-28,3,4,c);
        if(!player&&!a.ranged){
            D(-11,-41,4,10,c);D(7,-41,4,10,c);
            D(9,-17,9,5,navy);D(16,-26,3,12,0xffc5b6);
        }else{
            D(1,-21,23,9,navy);D(6,-20,16,3,0xb7bedb);
            D(15,-16,7,2,c);D(-4,-19,9,7,shade);D(-3,-19,7,3,c);
            if(a.cool>(player ? .12f:1.76f))D(24,-20,8,6,0xfff6ab);
        }
    }
    internal void Render(float t)
    {
        System.Array.Copy(sky,pixels,sky.Length);
        for(int i=0;i<70;i++)B((int)Mathf.Repeat(i*79-game.scroll*.42f+t*6,W),i*83%420,2,2,0xffffbf);
        Devices();
        foreach(var item in game.coins)
        {
            var v=item.Point;
            int x=X(v.x),y=(int)(v.y*2+3*Mathf.Sin(t*4+v.x));
            if(x< -10||x>970)continue;
            int w=3+(int)(4*Mathf.Abs(Mathf.Cos(t*3+v.x*.01f)));
            B(x-w-2,y-9,w*2+4,19,navy);
            B(x-w,y-5,w*2,12,0x983f24);B(x-w+2,y-8,w*2-4,17,0xe78022);
            B(x-w,y-5,w*2,10,gold);B(x-w+2,y-7,w*2-4,13,gold);
            B(x-1,y-4,3,8,0xfffbd0);B(x-w+2,y-6,3,3,0xffffff);
        }
        int gx=X(game.Exit.x),gy=(int)game.Exit.y*2;
        B(gx,gy,60,82,navy);
        for(int j=0;j<6;j++)B(gx+4+j*4,gy+4+j*4,52-j*8,78-j*4,Mix(aqua,navy,Mathf.Repeat(t+j*.18f,1)));
        if(game.Locked){B(gx+3,gy+3,54,79,navy);B(gx+20,gy+27,20,20,pink);B(gx+24,gy+31,12,16,navy);B(gx+15,gy+41,30,22,pink);}
        foreach(var e in game.foes)Bot(e,t);
        Bot(game.hero,t);
        foreach(var s in game.weapons.shots){
            int x=X(s.pos.x),y=(int)s.pos.y*2;
            if(!s.hostile){B(x-9,y-5,18,10,aqua);B(x-5,y-2,10,4,0xffffff);continue;}
            // World and framebuffer both use positive Y downwards.
            Vector2 dir=s.velocity.normalized;
            for(int i=-16;i<=8;i++){
                int radius=i< -7?1+(i+16)/4:i<4?5:9-i;
                int cx=x+Mathf.RoundToInt(dir.x*i),cy=y+Mathf.RoundToInt(dir.y*i);
                B(cx-radius,cy-radius,2*radius+1,2*radius+1,i< -7?0xf14174:pink);
            }
            for(int i=-5;i<=7;i++){
                int size=i>5?1:2;
                B(x+Mathf.RoundToInt(dir.x*i)-size,y+Mathf.RoundToInt(dir.y*i)-size,
                    2*size+1,2*size+1,i<0?gold:0xfff8ea);
            }
        }
        frame.SetPixels32(pixels);frame.Apply(false);
    }
}
