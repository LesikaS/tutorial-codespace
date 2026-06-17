using System;

Point pt3 = new Point(1, 1);
var pt4 = pt3 with {Y = 10};
double slopeResults =pt4.Slope();
Console.WriteLine($"The slope of {pt4} is {slopeResults}");
Console.WriteLine($"The points are {pt3} and {pt4}");

var pt = (X:1 ,Y:2);
var slope = (double)pt.Y / (double)pt.X;
Console.WriteLine($"The slope of the line from the origin to the point {pt} has the slope {slope}");
pt = (X:pt.X + 5, Y:pt.Y * 5);
Console.WriteLine($"The point is now at {pt}.");
var subscript = (A: 0, B:0);
subscript = pt;
Console.WriteLine(subscript);
 

public record Point(int X, int Y)
{
    public double Slope() => (double)Y / (double)X;
}