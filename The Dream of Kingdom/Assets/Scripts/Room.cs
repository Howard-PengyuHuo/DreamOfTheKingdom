using System;
using UnityEngine;

public class Room : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    public void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    
}
