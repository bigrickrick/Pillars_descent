using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

[CreateAssetMenu]
public class EntityData : ScriptableObject
{
    public int MaxHealth;
    public string Name;
    public Sprite sprite;
    public bool Isplayer;
    public RuntimeAnimatorController controller;
    

    public List<Action> ActionList;
}
