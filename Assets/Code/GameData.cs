using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public string playerStars;

    public float maxHP;
    public float currentArmor;
    public float moveSpeed;

    public int money;
    public int currentLevel;
    public int currentExp;


    public float meleeDamage;
    public float rangedDamage;
    public float attackSpeed;
    public float dameMultiplier;
    public float criticalChance;
    public float Range;
    public float lifeSteal;
    public float healPerHit;
    public float dodgeChance;

    public List<string> equippedWeaponNames = new List<string>();

    public int currentWave;

}