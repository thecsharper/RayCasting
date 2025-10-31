var square = new[]
        {
            new Point(0,0), new Point(4,0),
            new Point(4,4), new Point(0,4)
        };

var tests = new[]
{
            (new Point(2, 2), true),     // inside
            (new Point(0, 0), false),    // vertex
            (new Point(2, 0), false),    // on edge
            (new Point(5, 5), false),    // outside
            (new Point(1, 1), true)
        };

foreach (var (p, expected) in tests)
{
    bool ans = PolygonChecker.IsInside(square, p);
    Console.WriteLine($"{p.X},{p.Y} → {ans}  {(ans == expected ? "OK" : "FAIL")}");
}

public class PolygonChecker
{
    public static bool IsInside(Point[] polygon, Point p)
    {
        int n = polygon.Length;
        if (n < 3) return false;

        bool inside = false;
        double px = p.X, py = p.Y;

        for (int i = 0; i < n; i++)
        {
            Point a = polygon[i];
            Point b = polygon[(i + 1) % n];

            // Order points: a.Y <= b.Y
            if (a.Y > b.Y)
            {
                var temp = a; a = b; b = temp;
            }

            // Skip horizontal edges
            if (a.Y == b.Y) continue;

            // Check if ray (p → +∞) intersects edge [a,b]
            bool aboveA = py > a.Y;
            bool belowB = py < b.Y;
            if (!aboveA || belowB) continue;  // ray doesn't span vertically

            // Avoid counting vertex touches
            if (py == a.Y || py == b.Y) continue;

            // Compute x-coordinate of intersection
            double xIntersect = a.X + (py - a.Y) * (b.X - a.X) / (b.Y - a.Y);

            // Count only if intersection is to the right of p
            if (xIntersect > px)
                inside = !inside;
        }

        return inside;
    }
}

public record Point(double X, double Y);
