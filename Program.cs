// See https://aka.ms/new-console-template for more information

// Create a class named “Point” and 2 properties: X coordinate and Y coordinate.


// Instantiate 2 points: P1 and P2.


// Create a method to determine if P2 is to the right or left of P1 or on same axis, by comparing
// the x coordinates. (If p1.x is more than p2.x, it is to the right.)  



class Point
{
    public double Xcoordinate { get; set; }
    public double Ycoordinate { get; set; }
}

class ComparePoints
{
    public static void Check(Point p1, Point p2)
    {
        if (p1.Xcoordinate > p2.Xcoordinate)
        {
            Console.WriteLine("\nP2 is to the left of P1. It is less than P1.");
        }
        else if (p1.Xcoordinate < p2.Xcoordinate)
        {
            Console.WriteLine("\nP2 is to the right of P1. It is more than P1");
        }
        else
        {
            Console.WriteLine("\nP1 and P2 are on the same vertical axis");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Point p1 = new Point();
        Point p2 = new Point();

        // Ask user for P1 coordinates
        Console.Write("\nEnter X coordinate for P1: ");
        p1.Xcoordinate = Convert.ToDouble(Console.ReadLine());
        Console.Write("\nEnter Y coordinate for P1: ");
        p1.Ycoordinate = Convert.ToDouble(Console.ReadLine());

        // Ask user for P2 coordinates
        Console.Write("\nEnter X coordinate for P2: ");
        p2.Xcoordinate = Convert.ToDouble(Console.ReadLine());
        Console.Write("\nEnter Y coordinate for P2: ");
        p2.Ycoordinate = Convert.ToDouble(Console.ReadLine());

        // Compare them
        ComparePoints.Check(p1, p2);
    }
}
