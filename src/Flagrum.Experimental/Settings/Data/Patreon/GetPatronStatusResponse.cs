namespace Flagrum.Experimental.Settings.Data.Patreon;

internal enum PatreonTier
{
    Free,
    Tier1,
    Tier2,
    Tier3
}

internal class GetPatronStatusResponse
{
    public PatronStatus Status { get; set; }
    public List<PatreonTier> Tiers { get; set; } = [];
}

internal enum PatronStatus
{
    NotLinked,
    Linked
}