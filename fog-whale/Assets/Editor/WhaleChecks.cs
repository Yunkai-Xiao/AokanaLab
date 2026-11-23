using System;
using System.Collections.Generic;

public static class WhaleChecks
{
    public static void Run()
    {
        var covered = new HashSet<int>();
        for (int seed = 0; seed < 512; seed++)
        {
            var voyage = new WhaleGame(seed, seed % 2 == 0);
            int previous = -1;
            for (int stage = 0; stage < WhaleGame.VoyageLength; stage++)
            {
                Require(voyage.Stage == stage && voyage.Photos.Count == stage, "album progression");
                Require(voyage.FoundX == -1 && voyage.FoundY == -1, "hidden position");
                Require(voyage.CandidateCount == 25 && voyage.Listens == 0 && voyage.Shots == 0, "fresh water");
                Require(!voyage.NextWhale(), "unfinished encounter cannot be skipped");
                Require(!voyage.Act(WhaleTool.Bearing, 5, 0), "off chart");
                Require(!voyage.Act((WhaleTool)99, 0, 0), "unknown tool");
                if (voyage.Duo) Require(!voyage.Act(WhaleTool.Range, 2, 2), "first watch belongs to bearing");
                SolveWithSignals(voyage);
                int cell = voyage.FoundY * 5 + voyage.FoundX;
                Require(cell != previous, "new encounter in a different cell");
                previous = cell;
                Require(voyage.Found && voyage.Shots == 1 && voyage.PhotoTitle.Length > 0, "photo recorded");
                Require(!voyage.Act(WhaleTool.Camera, voyage.FoundX, voyage.FoundY), "duplicate catch blocked");
                if (covered.Add(stage * 25 + cell)) CheckEveryProbe(seed, stage, voyage.FoundX, voyage.FoundY);
                bool last = stage == WhaleGame.VoyageLength - 1;
                Require(voyage.Finished == last, "voyage finish timing");
                Require(voyage.NextWhale() == !last, "voyage advances exactly twice");
            }
        }
        Require(covered.Count == 75, "verified every species at every position");
        UnityEngine.Debug.Log("WhaleChecks PASS: 512 voyages, 1,536 encounters, both crews, all 3 species at all 25 positions with every probe.");
    }

    static void SolveWithSignals(WhaleGame game)
    {
        while (game.CandidateCount > 1)
        {
            int cell = FirstCandidate(game);
            int previous = game.CandidateCount;
            WhaleTool tool = game.Duty;
            Require(game.Act(tool, cell % 5, cell / 5), "listening station accepted");
            Require(game.CandidateCount > 0 && game.CandidateCount < previous, "listening at a candidate makes progress");
            Require(game.Duty != tool && game.Clues.Count == game.Listens, "handoff retains notes");
        }
        int target = FirstCandidate(game);
        Require(game.Act(WhaleTool.Camera, target % 5, target / 5) && game.Found, "signal-only strategy wins");
    }

    static void CheckEveryProbe(int seed, int stage, int whaleX, int whaleY)
    {
        for (int cell = 0; cell < 25; cell++)
        {
            int x = cell % 5, y = cell / 5;
            int dx = whaleX - x, dy = whaleY - y;
            foreach (WhaleTool tool in new[] { WhaleTool.Bearing, WhaleTool.Range, WhaleTool.Camera })
            {
                var game = new WhaleGame(seed);
                for (int previous = 0; previous < stage; previous++)
                {
                    SolveWithSignals(game);
                    Require(game.NextWhale(), "set up next species");
                }
                Require(game.Act(tool, x, y), "first action accepted");
                int expectedCount = 0;
                for (int i = 0; i < 25; i++)
                {
                    int cx = i % 5 - x, cy = i / 5 - y;
                    bool expected;
                    if (tool == WhaleTool.Bearing)
                        expected = game.Clues[0].Text == ExpectedBearing(stage, cx, cy);
                    else if (tool == WhaleTool.Range)
                        expected = game.Clues[0].Text == ExpectedRange(stage, cx, cy);
                    else if (dx == 0 && dy == 0)
                        expected = cx == 0 && cy == 0;
                    else if (Math.Abs(dx) >= Math.Abs(dy))
                        expected = Math.Sign(cx) == Math.Sign(dx);
                    else
                        expected = Math.Sign(cy) == Math.Sign(dy);
                    Require(expected == game.IsPossible(i % 5, i / 5), "chart agrees with observed clue");
                    if (expected) expectedCount++;
                }
                Require(expectedCount == game.CandidateCount && game.IsPossible(whaleX, whaleY), "count and truthful clues");
                Require(!game.Act(tool, x, y) && game.Clues.Count == 1, "duplicate reading does not consume a turn");
                if (tool == WhaleTool.Camera && !game.Found)
                {
                    Require(game.Act(tool, whaleX, whaleY) && game.Found && game.Shots == 2, "recover after a miss");
                    Require(game.PhotoTitle == "浪间重逢", "recovered photograph credited");
                }
            }
        }
    }

    static string ExpectedBearing(int stage, int dx, int dy)
    {
        if (dx == 0 && dy == 0) return "正下方";
        string eastWest = dx < 0 ? "西" : "东";
        string northSouth = dy < 0 ? "北" : "南";
        if (stage == 2) return "偏" + (Math.Abs(dy) > Math.Abs(dx) ? northSouth : eastWest);
        if (dx == 0) return "正" + northSouth;
        if (dy == 0) return "正" + eastWest;
        return eastWest + northSouth;
    }

    static string ExpectedRange(int stage, int dx, int dy)
    {
        int distance = Math.Abs(dx) + Math.Abs(dy);
        if (stage != 1 || distance == 0) return distance + " 格";
        string[] bands = { "1～2 格", "3～4 格", "5～6 格", "7～8 格" };
        return bands[(distance - 1) / 2];
    }

    static int FirstCandidate(WhaleGame game)
    {
        for (int cell = 0; cell < 25; cell++)
            if (game.IsPossible(cell % 5, cell / 5)) return cell;
        throw new InvalidOperationException("Chart has no remaining candidates.");
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("WhaleChecks: " + message);
    }
}
