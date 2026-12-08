var input = File.ReadAllLines("input.txt");

var lights = new List<Light>();

foreach (string line in input)
{
    var parts = line.Split("-");
    var id = int.Parse(parts[0]);
    var neighbors = parts[1].Split(",").Select(int.Parse).ToList();

    var light = lights.FirstOrDefault(x => x.Id == id);
    if (light == null)
    {
        light = new Light(id, []);
        lights.Add(light);
    }

    foreach (var neighborId in neighbors)
    {
        if (!light.Neighbors.Contains(neighborId))
        {
            light.Neighbors.Add(neighborId);
        }

        var neighbor = lights.FirstOrDefault(x => x.Id == neighborId);
        if (neighbor != null && !neighbor.Neighbors.Contains(id))
        {
            neighbor.Neighbors.Add(id);
        }
        else
        {
            lights.Add(new Light(neighborId, [id]));
        }
    }
}

Console.WriteLine($"Part1: {Part1(lights)}");

int Part1(List<Light> lights)
{
    var gridSize = Math.Sqrt(lights.Count);
    var midPoint = Math.Floor(gridSize / 2);
    var visited = new HashSet<int>();

    Light? previous = null;
    Light? current = lights.First(x => x.Neighbors.Count == 2);
    visited.Add(current.Id);

    // edge
    for (int i = 0; i < midPoint; i++)
    {
        var candidates = lights
            .Where(x => current.Neighbors.Contains(x.Id))
            .Where(x => x.Neighbors.Count == 3)
            .Where(x => previous == null || x.Id != previous.Id)
            .ToList();

        previous = current;
        current = candidates.First();
        visited.Add(current.Id);
    }

    // mid
    for (int i = 0; i < midPoint; i++)
    {
        var candidates = lights
            .Where(x => current.Neighbors.Contains(x.Id))
            .Where(x => x.Neighbors.Count == 4)
            .Where(x => i == 0 || !x.Neighbors.Intersect(previous.Neighbors.Except([current.Id])).Any())
            .ToList();

        previous = current;
        current = candidates.First();
        visited.Add(current.Id);
    }
    return current.Id;
}

record Light(int Id, List<int> Neighbors);
