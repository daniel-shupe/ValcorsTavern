using System.Text.RegularExpressions;

namespace ValcorsTavern.Web.Services;

public class DiceRoller
{
    private static readonly Regex DiceRegex = new(
        @"^(?<count>\d+)d(?<sides>\d+)(?<modifier>[+-]\d+)?$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly Random _random = new();

    public DiceRollResult Roll(string expression)
    {
        expression = expression.Replace(" ", "");

        var match = DiceRegex.Match(expression);

        if (!match.Success)
        {
            throw new InvalidOperationException("Invalid dice expression.");
        }

        var count = int.Parse(match.Groups["count"].Value);
        var sides = int.Parse(match.Groups["sides"].Value);
        var modifierText = match.Groups["modifier"].Value;
        var modifier = string.IsNullOrWhiteSpace(modifierText)
            ? 0
            : int.Parse(modifierText);

        if (count < 1 || count > 20)
            throw new InvalidOperationException("Dice count must be between 1 and 20.");

        if (sides < 2 || sides > 1000)
            throw new InvalidOperationException("Die sides must be between 2 and 1000.");

        var rolls = new List<int>();

        for (var i = 0; i < count; i++)
        {
            rolls.Add(_random.Next(1, sides + 1));
        }

        var total = rolls.Sum() + modifier;

        var breakdown = modifier == 0
            ? $"{expression}: [{string.Join(", ", rolls)}] = {total}"
            : $"{expression}: [{string.Join(", ", rolls)}] {modifierText} = {total}";

        return new DiceRollResult(expression, total, breakdown);
    }
}

public record DiceRollResult(string Expression, int Total, string Breakdown);