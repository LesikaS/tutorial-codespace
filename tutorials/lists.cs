List<string> names = ["<name>", "Anna", "Torres"];
foreach (var name in names)
{
    Console.WriteLine($"Hello {name.ToUpper()}");
}

Console.WriteLine();
names.Add(" John");
names.Add(" Jane");
names.Remove(" Anna");
foreach (var name in names)
{
    Console.WriteLine($"Hello from {name.ToUpper()}!");
}

Console.WriteLine($"The list has {names.Count} names in it.");

Console.WriteLine($"I've added {names[2]} and {names[4]} to the list");

var index = names.IndexOf("Torres");
if(index == -1)
{
    Console.WriteLine($"When item is not found return index as {index}");
} 
else
{
    Console.WriteLine ($"The name {names[index]} is at index {index}");
}

names.Sort();
Console.WriteLine("The sorted list is:");
foreach (var name in names)
{
    Console.WriteLine(name);
}

List<int> fibbonacciNumbers = [1,1];

while(fibbonacciNumbers.Count < 20)
{
var previous = fibbonacciNumbers[fibbonacciNumbers.Count - 1];
var previous2 = fibbonacciNumbers[fibbonacciNumbers.Count - 2];

fibbonacciNumbers.Add(previous + previous2);
}

foreach(var item in fibbonacciNumbers)
{
    Console.WriteLine(item);
}