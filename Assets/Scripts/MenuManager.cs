using System.IO;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

//we wrap the color in a class as Json utility need it. And mark this class as Serializable.
//If we ever want to save more thing (like name, or score etc..) we can just add it to that class!
[System.Serializable]
public class Player
{
    public string playerName;
    public string animal;
    public float time;

}

[System.Serializable]
public class HighScoreList
{
    public Player[] players = new Player[5];
}


public class MenuManager : MonoBehaviour
{

    public static MenuManager Instance;
    public Player Player = new Player();
    private HighScoreList highScoreList = new HighScoreList();
    public int selectedAnimalIndex;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadHighScore();
    }

    public void AddHighScore()
    {
        List<Player> players = new List<Player>();

        // Hämta tidigare highscores
        if (highScoreList.players != null)
        {
            foreach (Player p in highScoreList.players)
            {
                if (p != null)
                {
                    players.Add(p);
                }
            }
        }

        // Skapa en ny spelare
        Player newPlayer = new Player
        {
            playerName = Player.playerName,
            animal = Player.animal,
            time = Player.time
        };

        // Lägg till EN gång
        players.Add(newPlayer);

        // Sortera snabbaste tiden först
        players.Sort((a, b) => a.time.CompareTo(b.time));
        // Vänd listan så att längsta tiden är först
        players.Reverse();

        // Behåll max fem spelare
        if (players.Count > 5)
        {
            players.RemoveRange(5, players.Count - 5);
        }

        highScoreList.players = players.ToArray();

        SaveHighScore();
    }

    public void UpdateHighScoreUI(TMP_Text[] highscores)
    {
        for (int i = 0; i < highscores.Length; i++)
        {
            if (highscores[i] == null)
                continue;

            // Kontrollera om det finns en spelare på denna plats
            if (highScoreList.players != null &&
                i < highScoreList.players.Length &&
                highScoreList.players[i] != null)
            {
                Player p = highScoreList.players[i];

                highscores[i].text =
                    (i + 1) + ". " +
                    p.playerName + " - " +
                    p.animal + " - " +
                    p.time.ToString("F2") + "s";
            }
            else
            {
                highscores[i].text = (i + 1) + ". ---";
            }
        }
    }

    public void LoadHighScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);

            highScoreList =
                JsonUtility.FromJson<HighScoreList>(json);

            if (highScoreList == null ||
                highScoreList.players == null)
            {
                highScoreList = new HighScoreList();
            }
        }
        else
        {
            highScoreList = new HighScoreList();
        }
    }
    public void SaveHighScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        string json = JsonUtility.ToJson(highScoreList, true);

        File.WriteAllText(path, json);

        Debug.Log("High scores saved!");
    }


}
