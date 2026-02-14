using System;
using Ghosts;

namespace Profile
{
    class User
    {
        static void Main()
        {
            Console.WriteLine("Hello user, what is your name: ");
            string name = Console.ReadLine() ?? "";
            Console.WriteLine($"Hello {name}");
            Ghosts.Body.DrawGhost();
            Console.WriteLine("The Ghost Profile:");
            Ghosts.GhostProfile.Profile();
            Console.WriteLine("The Ghost Friends:");
            Ghosts.GhostFriends.Friends();
        }
    }
}




