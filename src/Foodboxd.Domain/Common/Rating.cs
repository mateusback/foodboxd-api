namespace Foodboxd.Domain.Common;

public static class Rating
{
    public const decimal Min = 0.5m;
    public const decimal Max = 5.0m;
    public const decimal Step = 0.5m;

    public static bool IsValid(decimal value) =>
        value >= Min && value <= Max && (value * 2) % 1 == 0;
}
