string pattern = "roygbv";
char[] program = [.. File.ReadAllLines("input.txt").First()];

int nextIndex(char instruction) => pattern.IndexOf(instruction);

int distance(int currentIndex, int nextIndex)
{
    if (currentIndex < nextIndex)
    {
        return nextIndex - currentIndex;
    }
    else if (currentIndex > nextIndex)
    {
        return pattern.Length - currentIndex + nextIndex;
    }
    else
    {
        return pattern.Length;
    }
}

int totalDistance(char[] program)
{
    int currentIndex = 0;
    int instruction = 0;
    int total = 0;
    while (instruction < program.Length)
    {
        total += distance(currentIndex, nextIndex(program[instruction]));
        currentIndex = nextIndex(program[instruction]);
        instruction++;
    }
    return total;
}

Console.WriteLine($"Part 1: {totalDistance(program)}");

var indexes = program
    .GroupBy(c => c)
    .Select(g => new { Index = pattern.IndexOf(g.Key), Count = g.Count() })
    .ToDictionary(g => g.Index, g => g.Count);

var rearrangedProgram = new List<char> { 'r' };
indexes[pattern.IndexOf('r')]--;
var currentIndex = 0;

while (indexes.Any(kv => kv.Value > 0))
{
    var next = indexes
        .Where(kv => kv.Value > 0)
        .Select(kv => new { Index = kv.Key, Distance = distance(currentIndex, kv.Key) })
        .OrderByDescending(kv => kv.Distance)
        .ThenBy(kv => kv.Index)
        .First();

    rearrangedProgram.AddRange(Enumerable.Repeat(pattern[next.Index], indexes[next.Index]));
    indexes[next.Index] = 0;
    currentIndex = next.Index;
}

Console.WriteLine($"Part 2: {totalDistance([.. rearrangedProgram])}");