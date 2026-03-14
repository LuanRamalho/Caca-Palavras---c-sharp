using System;
using System.IO;
using System.Collections.Generic;

public static class HighScoreManager
{
    private static string filePath = "highscores.txt";

    public static string GetHighScore(string level)
    {
        if (!File.Exists(filePath)) return "--:--";
        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            var parts = line.Split(':');
            if (parts[0] == level) return parts[1] + ":" + parts[2];
        }
        return "--:--";
    }

    public static void SaveScore(string level, string time)
    {
        var scores = new Dictionary<string, string>();
        if (File.Exists(filePath))
        {
            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split(':');
                if (parts.Length == 3) scores[parts[0]] = parts[1] + ":" + parts[2];
            }
        }

        if (!scores.ContainsKey(level) || string.Compare(time, scores[level]) < 0 || scores[level] == "--:--")
        {
            scores[level] = time;
            List<string> output = new List<string>();
            foreach (var entry in scores) output.Add($"{entry.Key}:{entry.Value}");
            File.WriteAllLines(filePath, output);
        }
    }
}