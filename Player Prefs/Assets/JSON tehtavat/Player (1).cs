using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player vastaa pelaajan toiminnasta (liikkuminen, hyökkäys).
/// </summary>
public class Player : MonoBehaviour
{
    private Health health;
    private Score score;

    void Awake()
    {
        // TODO: hae Health-komponentti
        health = GetComponent<Health>();
        score = GetComponent<Score>();

    }

    private void Start()
    {
        if (health == null)
        {
            Debug.LogError("Health-komponentti puuttuu");
        }

        Load();
    }

    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            TakeDamage(1);
        }

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            Heal(1);
            AddScore(1);
        }

        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            Save();
        }
    }

    public void TakeDamage(int amount)
    {
        // TODO: vähennä elämää Healthin kautta
        health.Modify(-amount);
    }

    public void Heal(int amount)
    {
        health.Modify(amount);
    }
    public void AddScore(int amount)
    {
        score.Add(amount);
    }

    public void Save()
    {
        PlayerData playerData = new PlayerData(this);

        string json = JsonUtility.ToJson(playerData);

        File.WriteAllText($"{Application.dataPath}/playerData.json", json);
    }

    public void Load()
    {
        string path = $"{Application.dataPath}/playerData.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);

            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            health.CurrentHealth = data.health;
            score.CurrentScore = data.score;

            Debug.Log("Load onnistui: " + data.health);
        }
        else
        {
            Debug.LogWarning("Tallennustiedostoa ei löytynyt!");
        }
    }
}

