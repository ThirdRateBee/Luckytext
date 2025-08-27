using System.Diagnostics;

String Number;
String Insect1;
String Insect2;

Console.WriteLine("Tell me a nummber between 10-100");
Number = Console.ReadLine();

Console.WriteLine("Good! Now tell the the name of an insect!");
Insect1 = Console.ReadLine();

Console.WriteLine("Hm... I need another one!");
Insect2 = Console.ReadLine();

Console.WriteLine($"I've been stuck on this island for {Number} Days now! The food around here, it's just a bunch of {Insect1}'s and {Insect2}'s! It's horrible!");

Console.ReadLine();

