using System;

namespace mssa_1._4._1
{
    public class Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    class Program
    {
        static void ComparePoints(Point p1, Point p2)
        {
            if (p2.X > p1.X)
            {
                Console.WriteLine("P2 is to the right of P1");
            }
            else if (p2.X < p1.X)
            {
                Console.WriteLine("P2 is to the left of P1");
            }
            else
            {
                Console.WriteLine("P2 is on the same vertical axis as P1");
            }
        }

        static void Main(string[] args)
        {
            Point P1 = new Point(3, 5);
            Point P2 = new Point(7, 2);

            ComparePoints(P1, P2);
        }
    }   
}
