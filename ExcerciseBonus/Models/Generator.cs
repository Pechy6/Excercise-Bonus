using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExcerciseBonus.Models;

public class Generator
{
    public string Input { get; set; }
    public List<int> Numbers { get; private set; } = new();
    public string Operation { get; set; }
    public List<SelectListItem> Operations { get; private set; }

    public Generator()
    {

        Operation = "Ascending";
        Operations =
        [
            new SelectListItem { Text = "Vzestupne", Value = "Ascending", Selected = true },
            new SelectListItem { Text = "Sestupne", Value = "Descending" }
        ];
    }

    public int AddNumberToList(string input)
    {
        Input = input;
        if (string.IsNullOrWhiteSpace(input)) return 0;


        var matches = Regex.Matches(input, @"\d+");
        var added = 0;

        foreach (Match match in matches)
        {
            if (int.TryParse(match.Value, out var n))
            {
                Numbers.Add(n);
                added++;
            }
        }

        return added;
    }

    public int Sum()
    {
        return Numbers?.Sum() ?? 0;
    }

    public int? LessNumber()
    {
        return (Numbers != null && Numbers.Count > 0) ? Numbers.Min() : null;
    }

    public int? MoreNumber()
    {
        return (Numbers != null && Numbers.Count > 0) ? Numbers.Max() : null;
    }

    public double? Average()
    {
        return (Numbers != null && Numbers.Count > 0) ? Numbers.Average() : null;
    }

    public void SortNumbers()
    {
        Numbers = Operation switch
        {
            "Ascending" => Sort(),
            "Descending" => SortByDescending(),
            _ => Numbers
        };
    }

    private List<int> Sort()
    {
        return Numbers.
            OrderBy(x => x).
            ToList();
    }

    private List<int> SortByDescending()
    {
        return Numbers.
            OrderByDescending(x => x).
            ToList();
    }
}