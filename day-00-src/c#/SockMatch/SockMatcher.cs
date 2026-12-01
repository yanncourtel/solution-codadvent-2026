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

    public static bool IsPair(Sock a, Sock b) => ComputeCompatibilityScore(a, b) >= PerfectMatchScore;

    private static int ComputeCompatibilityScore(Sock a, Sock b)
    {
        var score = 0;

        score += ComputePatternWeightScore(a, b);
        score += ComputeColorWeightScore(a, b);
        score += ComputeMaterialWeightScore(a, b);
        score += ComputeSizePenaltyScore(a, b);
        score += ComputeWarmthPenaltyScore(a, b);
        score += ComputeBonusMatchScore(a, b);

        return score;
    }

    private static int ComputePatternWeightScore(Sock a, Sock b) 
        => a.Pattern == b.Pattern ? PatternWeight : 0;

    private static int ComputeColorWeightScore(Sock a, Sock b) 
        => a.Color == b.Color ? ColorWeight : 0;

    private static int ComputeMaterialWeightScore(Sock a, Sock b) 
        => a.Material == b.Material ? MaterialWeight : 0;

    private static int ComputeSizePenaltyScore(Sock a, Sock b) 
        => Math.Max(0, SizeWeight - Math.Abs(a.Size - b.Size) * SizePenaltyPerPoint);

    private static int ComputeWarmthPenaltyScore(Sock a, Sock b) 
        => Math.Max(0, WarmthWeight - Math.Abs(a.Warmth - b.Warmth) * WarmthPenaltyPerPoint);

    private static int ComputeBonusMatchScore(Sock a, Sock b) 
        => a.Match(b) ? MatchBonus : 0;
}
