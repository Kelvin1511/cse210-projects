using System;

// Creativity & Exceeding Requirements:
// 1. Dynamic Quest Rank system in GoalManager (Novice Seeker -> Pathfinder -> Seasoned Vanguard -> Quest Grandmaster)
//    calculated dynamically from the player's accumulated points.
// 2. Defensive input parsing (ReadInt) and file-existence checks so invalid menu or numeric entries do not crash the program.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}