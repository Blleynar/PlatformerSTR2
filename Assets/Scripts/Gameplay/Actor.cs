using UnityEngine;

public class Actor
{
    public Transform source;
    public EnemyController brain;
    public float x,y,vy,cool,flash;
    public int dir=1,hp=3;
    public bool grounded,ranged;
    public Rect home;
    public Rect Body => new Rect(x-6,y-16,12,16);
}

