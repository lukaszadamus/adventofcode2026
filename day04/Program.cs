using System.Text;

var barcodes = File.ReadAllLines("input.txt");

var result = Part1(barcodes);
Console.WriteLine($"Part1: {result}");

// var bigBarcode = new StringBuilder();
// barcodes.ToList().ForEach(b => bigBarcode.Append(b));
// var bigBarcodeResult = Part1([bigBarcode.ToString()]);
// Console.WriteLine($"Part2: {bigBarcodeResult}");

int Part1(string[] barcodes)
{
    var sum = 0;

    foreach (var barcode in barcodes)
    {
        var barcodeResult = new List<int>();
        R(barcode, GetPattern(barcode), "", 0, barcodeResult);

        if(barcodeResult.Count == 0)
        {
            Console.WriteLine($"No valid barcode found for: {barcode}");
            continue;
        }

        sum += barcodeResult.Min();
    }
    return sum;

    void R(string barcode, Dictionary<char, List<int>> pattern, string instructions, int index, List<int> found)
    {
        if (index > barcode.Length)
        {
            return;
        }

        if (found.Count > 0 && instructions.Length > found.Min())
        {
            return;
        }

        var newBarcode = GetBarcode(instructions, barcode);
        if (MatchesPattern(newBarcode, pattern))
        {
            if (found.Count == 0 || instructions.Length < found.Min())
            {
                found.Add(instructions.Length);
            }
            return;
        }


        if (barcode[index] == '?')
        {
            if(pattern.Count == 0)
            {
                found.Add(1);
                return;
            }
            foreach (var code in pattern.Keys)
            {
                R(barcode, pattern, new string(instructions) + code, index + 1, found);
            }
        }
        else
        {
            R(barcode, pattern, new string(instructions) + barcode[index], index + 1, found);
        }
    }
}



bool MatchesPattern(string barcode, Dictionary<char, List<int>> pattern)
{
    if (barcode.Length == 0)
    {
        return false;
    }

    if (pattern.Count == 0)
    {
        return true;
    }

    foreach (var kvp in pattern)
    {
        foreach (var index in kvp.Value)
        {
            if (barcode[index] != kvp.Key)
            {
                return false;
            }
        }
    }
    return true;
}

string GetBarcode(string instructions, string barcode)
{
    if (instructions.Length == 0)
    {
        return instructions;
    }

    var newBarcode = new StringBuilder();
    while (newBarcode.Length < barcode.Length)
    {
        newBarcode.Append(instructions);
    }
    return newBarcode.ToString();
}

Dictionary<char, List<int>> GetPattern(string barcode)
{
    var pattern = new Dictionary<char, List<int>>();
    for (int i = 0; i < barcode.Length; i++)
    {
        if (barcode[i] != '?')
        {
            if (pattern.TryGetValue(barcode[i], out List<int>? value))
            {
                value.Add(i);
            }
            else
            {
                pattern[barcode[i]] = [i];
            }
        }
    }
    return pattern;
}