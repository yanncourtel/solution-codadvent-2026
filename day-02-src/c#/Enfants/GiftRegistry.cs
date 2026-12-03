namespace Enfants;

public static class GiftRegistry
{
    private const char GoodDeedIndicator = '+';
    private const char BadDeedIndicator = '-';

    public static bool CanReceiveGift(string? listOfDeeds) 
        => !string.IsNullOrEmpty(listOfDeeds)
        && DoesListContainOnlyValidChar(listOfDeeds) 
        && TotalGoodDeeds(listOfDeeds) > TotalBadDeeds(listOfDeeds);

    private static int TotalBadDeeds(string listOfDeeds) 
        => listOfDeeds.Count(BadDeedIndicator);

    private static int TotalGoodDeeds(string listOfDeeds) 
        => listOfDeeds.Count(GoodDeedIndicator);

    private static bool DoesListContainOnlyValidChar(string listOfDeeds)
        => listOfDeeds.ContainsAny(GoodDeedIndicator, BadDeedIndicator);
}
