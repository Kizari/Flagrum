namespace Flagrum.Experimental.Settings.Data.Gift;

internal class GiftTokenRecord
{
    public Guid Token { get; set; }
    public DateTime? ExpiryUtc { get; set; }
    public string Note { get; set; } = null!;
    public Guid? ClientId { get; set; }
    public int DurationDays { get; set; }
    public GiftTokenAccessFlags Access { get; set; }
}

[Flags]
internal enum GiftTokenAccessFlags
{
    None = 0,
    Flagrum = 1 << 0,
    Lucent = 1 << 1
}

internal class CreateGiftTokenRequest
{
    public int DurationDays { get; set; }
    public string Note { get; set; } = null!;
    public GiftTokenAccessFlags Access { get; set; }
}