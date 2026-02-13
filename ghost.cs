using System;

namespace Ghosts
{
    class Body
    {
        public static void DrawGhost()
        {
            Console.WriteLine(" .-. ");
            Console.WriteLine("(o o)");
            Console.WriteLine("| 0 |");
            Console.WriteLine("|   |");
            Console.WriteLine("'~~~'");
        }
    }
    class GhostProfile
    {
        public static void Profile()
        {
            string name = "Ghosty";
            Console.WriteLine(name);
            int age = 50;
            Console.WriteLine(age);
            bool isFriendly = true;
            Console.WriteLine(isFriendly);
        }

    }
}