string[] lines = File.ReadAllLines("input.txt");

var trees = new HashSet<Point>();

for (int y = 0; y < lines.Length; y++)
{
    string line = lines[y];
    for (int x = 0; x < line.Length; x++)
    {
        char c = line[x];
        if (c == '#')
        {
            trees.Add(new Point(x, y));
        }
    }
}

int squares = 0;


foreach (var tree in trees)
{
    var treesOnRight = trees.Where(x => tree.Y == x.Y && tree.X < x.X);

    foreach (var right in treesOnRight)
    {
        var distance = right.X - tree.X;

        int count = trees
            .Count(x => (x.Y == tree.Y + distance && x.X == tree.X)
            || (x.Y == tree.Y + distance && x.X == tree.X + distance));

        if (count == 2)
        {
            squares++;
        }
    }
}

Console.WriteLine($"Part1: {squares}");

int squaresIncludingRotated = 0;

foreach (var a in trees)
{
    var cCandidates = trees.Except([a]);  

    foreach (var c in cCandidates)
    {        
        var bx = (a.X + c.X - (a.Y - c.Y)) % 2 == 0;
        if (!bx)
        {
            continue;
        }
        var by = (a.Y + c.Y + (a.X - c.X)) % 2 == 0;
        if (!by)
        {
            continue;
        }

        var b = new Point((a.X + c.X - (a.Y - c.Y)) / 2, (a.Y + c.Y + (a.X - c.X)) / 2);

        var dx = (a.X + c.X + (a.Y - c.Y)) % 2 == 0;
        if (!dx)
        {
            continue;
        }
        var dy = (a.Y + c.Y - (a.X - c.X)) % 2 == 0;
        if (!dy)
        {
            continue;
        }

        var d = new Point((a.X + c.X + (a.Y - c.Y)) / 2, (a.Y + c.Y - (a.X - c.X)) / 2);

        if (trees.Contains(b) && trees.Contains(d))
        {
            squaresIncludingRotated++;
        }
    }
}

Console.WriteLine($"Part2: {squaresIncludingRotated / 4}");

record Point(int X, int Y);