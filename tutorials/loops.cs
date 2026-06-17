int sum = 0;
for (int i = 0; i < 21; i++)
{
    if(i % 3 == 0)
    {
        sum += i;
    }
}

Console.WriteLine($"The sum is {sum}");