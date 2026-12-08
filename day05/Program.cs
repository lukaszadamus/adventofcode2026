var buttons = File.ReadAllText("input.txt").Split(" ");

var result = new HashSet<int>();
Part1(result, 0, 0, buttons);
Console.WriteLine($"Part1: {result.Sum()}");

var result2 = new HashSet<int>();
var visited = new HashSet<string>();
Part2(result2, visited, 0, buttons);
Console.WriteLine($"Part2: {result2.Sum()}");


void Part1(HashSet<int> set, int display, int presses, string[] buttons)
{
    if (presses > 3)
    {
        return;
    }

    set.Add(display);

    foreach (var button in buttons)
    {
        var newDisplay = button switch
        {
            "[oct]" => Oct(display),
            "[bksp]" => Bksp(display),
            _ when button.Contains("->") => Replace(display, button),
            _ when button.StartsWith("[/") => Divide(display, button),
            _ when button.StartsWith("[*") => Multiply(display, button),
            _ => Type(display, button)
        };

        Part1(set, newDisplay, presses + 1, buttons);
    }
}


void Part2(HashSet<int> numbers, HashSet<string> visited, int display, string[] buttons)
{    
    numbers.Add(display);

    foreach (var button in buttons)
    {    
        var newDisplay = button switch
        {
            "[oct]" => Oct(display),
            "[bksp]" => Bksp(display),
            _ when button.Contains("->") => Replace(display, button),
            _ when button.StartsWith("[/") => Divide(display, button),
            _ when button.StartsWith("[*") => Multiply(display, button),
            _ => Type(display, button)
        };

        var state = display.ToString() + button;
        if (visited.Contains(state))
        {
            return;            
        }
        visited.Add(state);


        Part2(numbers, visited, newDisplay, buttons);
    }
}

int Oct(int display, int maxDigits = 4)
{
    var octal = Convert.ToString(display, 8);
    return octal.Length > maxDigits ? display : int.Parse(octal);
}

int Bksp(int display)
{
    var str = display.ToString();
    if (str.Length == 1)
    {
        return 0;
    }
    else
    {
        return int.Parse(str[..^1]);
    }
}

int Replace(int display, string button)
{
    var instruction = Drop(button);
    var str = display
        .ToString()
        .Replace(instruction.Split("->")[0], instruction.Split("->")[1]);
    return int.Parse(str);
}

int Divide(int display, string button)
{
    var divisor = int.Parse(Drop(button)[1..]);
    return (int)Math.Floor((double)display / divisor);
}

int Multiply(int display, string button, int maxDigits = 4)
{
    var multiplier = int.Parse(Drop(button)[1..]);
    var newDisplay = (display * multiplier).ToString();

    return newDisplay.Length > maxDigits ? display : int.Parse(newDisplay);
}

int Type(int display, string button, int maxDigits = 4)
{
    var instruction = Drop(button);

    if (display == 0)
    {
        return int.Parse(instruction);
    }

    var str = display.ToString() + instruction;
    
    if (str.Length > maxDigits)
    {
        str = str[..maxDigits];
    }

    return int.Parse(str);
}

string Drop(string button)
{
    var str = button
        .Replace("[", "")
        .Replace("]", "");
    return str;
}
