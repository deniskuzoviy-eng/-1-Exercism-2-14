using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

public static class Tournament
{
    private class TeamStats
    {
        public string Name { get; }
        public int MP { get; private set; }
        public int W { get; private set; }
        public int D { get; private set; }
        public int L { get; private set; }
        public int P { get; private set; }

        public TeamStats(string name)
        {
            Name = name;
        }

        public void AddWin() { MP++; W++; P += 3; }
        public void AddLoss() { MP++; L++; }
        public void AddDraw() { MP++; D++; P += 1; }

        public override string ToString()
        {
            return string.Format("{0,-30} | {1,2} | {2,2} | {3,2} | {4,2} | {5,2}",
                                 Name, MP, W, D, L, P);
        }
    }

    public static void Tally(Stream inStream, Stream outStream)
    {
        var teamStatistics = new Dictionary<string, TeamStats>();

        using (var reader = new StreamReader(inStream))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                var parts = line.Split(';');
                if (parts.Length != 3) continue;

                string teamA = parts[0];
                string teamB = parts[1];
                string result = parts[2];

                if (!teamStatistics.ContainsKey(teamA)) teamStatistics[teamA] = new TeamStats(teamA);
                if (!teamStatistics.ContainsKey(teamB)) teamStatistics[teamB] = new TeamStats(teamB);

                switch (result)
                {
                    case "win":
                        teamStatistics[teamA].AddWin();
                        teamStatistics[teamB].AddLoss();
                        break;
                    case "loss":
                        teamStatistics[teamA].AddLoss();
                        teamStatistics[teamB].AddWin();
                        break;
                    case "draw":
                        teamStatistics[teamA].AddDraw();
                        teamStatistics[teamB].AddDraw();
                        break;
                }
            }
        }


        var outputBuilder = new StringBuilder();
        outputBuilder.Append("Team                           | MP |  W |  D |  L |  P");

        var sortedTeams = teamStatistics.Values
            .OrderByDescending(stats => stats.P)
            .ThenBy(stats => stats.Name);

        foreach (var team in sortedTeams)
        {
            outputBuilder.Append('\n');
            outputBuilder.Append(team.ToString());
        }

        using (var writer = new StreamWriter(outStream, new UTF8Encoding(false)))
        {
            writer.Write(outputBuilder.ToString());
        }
    }
}