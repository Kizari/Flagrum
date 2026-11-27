namespace Flagrum.Experimental.Settings.Data.Gift;

internal class GetGiftTokenStatusResponse(GiftTokenStatus status)
{
    public GiftTokenStatus Status { get; set; } = status;
}

/// <summary>
/// The status of a gift token registration for Flagrum features.
/// </summary>
internal enum GiftTokenStatus
{
    /// <summary>
    /// This installation of Flagrum does not have a registered gift token.
    /// </summary>
    InvalidClient,

    /// <summary>
    /// The registered gift token has expired.
    /// </summary>
    Expired,

    /// <summary>
    /// The registered gift token is valid.
    /// </summary>
    Valid
}