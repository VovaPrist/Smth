// Interactive Story v1.0
string choice, choicel1;
// Premise
Console.WriteLine("You are in a dark room. There is a door to your left and right.");
Console.Write("Which one do you take? (left/right): ");
while (true)
{
    string input = Console.ReadLine().ToLower();
    if (input == "left" || input == "right")
    {
        choice = input;
        break;
    }
    Console.Write("Invalid choice. Please type 'left' or 'right': ");
}

if (choice == "left")
{
    Console.WriteLine("You open the door and are immediately staring into the event horizon of a black hole. It sucks in taxcollectors, and everything you dislike in this world, but if you dont close the door immediately you will be sucked in too.");
    Console.Write("Do you choose to sacrifise yourself to save the world and become a hero? Or close the door fast and escape singularity (Step inside/Close the door): ");
    choicel1 = Console.ReadLine().ToLower();
    if (choicel1 == "step inside")
    {
        Console.WriteLine("You step inside the black hole and become a hero, saving the world from all the things you dislike. You are celebrated as a hero.");
    }
    else if (choicel1 == "close the door")
    {
        Console.WriteLine("You close the door just in time, escaping the singularity. You live to see another day, but the world remains unchanged.");
    }
    else
    {
        Console.WriteLine("Secret ending. The black hole sucks you in, but inside you discover fourth dimension that lets you travel through time and space like in Interstellar. You become a godlike being, able to manipulate reality itself.");
    }
}
else if (choice == "right")
{
    Console.WriteLine("You open the door and discover a room with 100 angry silverback gorillas ready to attack you. Game over.");
}
else
{
    Console.WriteLine("Invalid choice. You stand still and the room collapses. Game over.");
}