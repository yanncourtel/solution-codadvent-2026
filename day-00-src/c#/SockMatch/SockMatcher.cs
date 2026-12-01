namespace SockMatch;

public static class SockMatcher
{
    private const int PatternWeight = 25;
    private const int ColorWeight = 20;
    private const int MaterialWeight = 20;
    private const int SizeWeight = 20;
    private const int SizePenaltyPerPoint = 4;
    private const int WarmthWeight = 15;
    private const int WarmthPenaltyPerPoint = 3;
    private const int MatchBonus = 5;
    private const int PerfectMatchScore = 100;

    private static int ComputeCompatibilityScore(Sock a, Sock b)
    {
        var score = 0;

        score += ComputePatternWeight(a, b);
        score += a.Color == b.Color ? ColorWeight : 0;
        score += a.Material == b.Material ? MaterialWeight : 0;
        score += Math.Max(0, SizeWeight - Math.Abs(a.Size - b.Size) * SizePenaltyPerPoint);
        score += Math.Max(0, WarmthWeight - Math.Abs(a.Warmth - b.Warmth) * WarmthPenaltyPerPoint);

        if (a.Pattern == b.Pattern && a.Color == b.Color && a.Material == b.Material && a.Size == b.Size && a.Warmth == b.Warmth)
            score += MatchBonus;

        return score;
    }

    private static int ComputePatternWeight(Sock a, Sock b)
    {
        return a.Pattern == b.Pattern ? PatternWeight : 0;
    }

    public static bool IsPair(Sock a, Sock b) => ComputeCompatibilityScore(a, b) >= PerfectMatchScore;
}
