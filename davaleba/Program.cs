using System;
using System.Collections.Generic;
using System.Linq;

public class Player
{
    public string Name { get; set; }
    public int Score { get; set; }
    public bool IsActive { get; set; }

    public Player(string name, int score, bool isActive)
    {
        Name = name;
        Score = score;
        IsActive = isActive;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Score: {Score}, Active: {IsActive}";
    }
}

public class Program
{
    public static void Main()
    {
        
        string[] names = { "Giorgi", "Nino", "Luka", "Ana", "Davit",
                           "Mariam", "Saba", "Tamar", "Nika", "Eka" };
        int[] scores = { 85, 92, 70, 99, 60, 78, 92, 55, 88, 67 };
        bool[] active = { true, false, true, true, false, true, false, true, true, false };

        List<Player> players = Enumerable.Range(0, 10)
            .Select(i => new Player(names[i], scores[i], active[i]))
            .ToList();

      
        Console.WriteLine("--- Players sorted by score (descending) ---");
        players
            .OrderByDescending(p => p.Score)
            .ToList()
            .ForEach(p => Console.WriteLine(p));

        
        Console.WriteLine("\n--- Active players ---");
        players
            .Where(p => p.IsActive)
            .ToList()
            .ForEach(p => Console.WriteLine(p));

       
        Console.WriteLine("\n--- Player with the maximum score ---");
        Player maxPlayer = players.MaxBy(p => p.Score);
        Console.WriteLine(maxPlayer);

       
        Console.WriteLine("\n--- Active player with the minimum score ---");
        Player minActivePlayer = players
            .Where(p => p.IsActive)
            .MinBy(p => p.Score);
        Console.WriteLine(minActivePlayer);
    }
}
