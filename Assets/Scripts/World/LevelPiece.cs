using UnityEngine;
using System.Collections.Generic;

public enum PieceKind { Floor, Deck, Ferry, Spring, Spikes, Laser, Coin, Medkit, Spawn, Portal }
public sealed class LevelPiece : MonoBehaviour
{
    public PieceKind kind;
    [Min(1)] public float width=28;
    public Vector2 Point=>LevelLayout.Point(transform);
    public Rect Area(float height)=>new Rect(Point.x,Point.y,width,height);
}
