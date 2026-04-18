namespace Advanced_C__Session_3;

internal class Leaderboard
{
    /*
        Exercise 2: Leaderboard
            1. Create a leaderboard that automatically sorts players by score.
            2. Add: 500="Ahmed", 200="Sara", 800="Ali", 350="Mona"
            3. Print all entries (they should be sorted by score automatically)
            4. Access the first key and first value 
            5. Check if score 500 exists
            6. Safely get the player with score 999
            7. Remove the player with score 200 and print the updated list
    */



    SortedDictionary<int, string> leaderboard = new()
    {
        [500] = "Ahmed",
        [200] = "Sara",
        [800] = "Ali",
        [350] = "Mona"
    };

    public Leaderboard()
    {
        LeaderboardDetails();
    }

    public void DisplayLeaderboard()
    {
        Console.WriteLine("Leaderboard:");
        foreach (var entry in leaderboard)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        }
    }


    public void GetFirstEntry()
    {
        Console.WriteLine("Getting the first entry from the leaderboard:");
        var firstEntry = leaderboard.First();
        Console.WriteLine($"First Entry: {firstEntry.Key} - {firstEntry.Value}");
    }


    public void ScoreExistence(int Score)
    {
        if (leaderboard.ContainsKey(Score))
        {
            Console.WriteLine($"yes, the Score Exists");
        }
        else
        {
            Console.WriteLine($"No, the Score does not exist");
        }
    }


    public void GetPlayerbyScore(int Score)
    {
        if (leaderboard.TryGetValue(Score, out var playerName))
        {
            Console.WriteLine($"Yes, this player Exists {playerName}");
        }
        else
        {
            Console.WriteLine($"No, this player does not exist");
        }
    }


    public void RemovePlayerByScore(int Score)
    {
        if (leaderboard.Remove(Score))
        {
            Console.WriteLine($"Player with score {Score} has been removed from the leaderboard.");
        }
        else
        {
            Console.WriteLine($"No player with score {Score} found in the leaderboard.");
        }
    }


    public void LeaderboardDetails(int checkScore = 500, int GetPlayer = 999, int RemovePlayer = 200)
    {
        DisplayLeaderboard();
        GetFirstEntry();
        ScoreExistence(checkScore);
        GetPlayerbyScore(GetPlayer);
        RemovePlayerByScore(RemovePlayer);
        DisplayLeaderboard();
    }
}
