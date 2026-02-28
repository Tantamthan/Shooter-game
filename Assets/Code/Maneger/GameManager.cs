using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerStarsData SelectedCharacter;
    public static List<GameObject> Enemy = new List<GameObject>();
    public static List<GameObject> Coin = new List<GameObject>();
    public WeaponData SelectedWeapon = null;
    public int currentWave = 0;

    public static void addToList<T>(List<T> list, T obj)
    {
        list.Add(obj);
    }
    public static void removeFormList<T>(List<T> list, T obj)
    {
        list.Remove(obj);
    }
    public static void clearAll()
    {
        Enemy.Clear();
        Coin.Clear();
    }
    public static void addEnemy(GameObject enemy)
    {
        Enemy.Add(enemy);
    }
    public static void delEnemy(GameObject enemy)
    {
        Enemy.Remove(enemy);
    }
    public static void addCoin(GameObject enemy)
    {
        Coin.Add(enemy);
    }
    public static void delCoin(GameObject enemy)
    {
        Coin.Remove(enemy);
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // không bị phá khi load scene mới
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
