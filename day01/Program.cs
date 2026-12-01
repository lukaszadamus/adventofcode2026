var input = File.ReadAllLines("input.txt")
    .Select(long.Parse)
    .GroupBy(line => line)     
    .Select(g => new {g.Key, count = g.Count()})
    .OrderByDescending(g => g.count);

Console.WriteLine($"Part 1: {input.Take(3).Aggregate(1L, (acc, x) => acc * x.Key)}");
Console.WriteLine($"Part 2: {input.TakeLast(3).Aggregate(1L, (acc, x) => acc * x.Key)}");