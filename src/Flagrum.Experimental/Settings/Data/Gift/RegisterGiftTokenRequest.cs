namespace Flagrum.Experimental.Settings.Data.Gift;

internal class RegisterGiftTokenRequest
{
    public Guid ClientId { get; set; }
    public Guid Token { get; set; }
    public int Caller { get; set; }
}