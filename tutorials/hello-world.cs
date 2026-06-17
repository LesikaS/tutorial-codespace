Console.WriteLine("Hello World");
string aFriend = "Billy";
Console.WriteLine("Hello " + aFriend);
aFriend = "Maira";
Console.WriteLine("Hello " +  aFriend);
Console.WriteLine($"Hello {aFriend}");
string firstName = "Maira";
string lastName = "Saige";
Console.WriteLine($"The name {firstName} has {firstName.Length} letters.");
Console.WriteLine($"The last-name {lastName} has {lastName.Length} letters.");
string greeting = "         Hello World  ";
Console.WriteLine($"[{greeting}]");
string trimmedGreeting = greeting.TrimStart();
Console.WriteLine($"[{trimmedGreeting}]");
trimmedGreeting = greeting.TrimEnd();
Console.WriteLine($"[{trimmedGreeting}]");
trimmedGreeting = greeting.Trim();
Console.WriteLine($"[{trimmedGreeting}]");
greeting = greeting.Replace("Hello", "Greetings");
Console.WriteLine(greeting);
string songLyrics = "You say goodbye, and I say hello";
Console.WriteLine(songLyrics.StartsWith("You"));
Console.WriteLine(songLyrics.StartsWith("goodbye"));

Console.WriteLine(songLyrics.EndsWith("hello"));
Console.WriteLine(songLyrics.EndsWith("goodbye"));

double min = double.MinValue;
double max = double.MaxValue;
Console.WriteLine($"The range of the double type is {min} to {max}");

double pi = Math.PI;
double radius = 2.50;
double area = pi * radius * radius;
Console.WriteLine($"The area of the circle is {area}");