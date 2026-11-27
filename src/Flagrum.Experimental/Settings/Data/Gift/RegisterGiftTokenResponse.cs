namespace Flagrum.Experimental.Settings.Data.Gift;

internal class RegisterGiftTokenResponse(RegisterGiftTokenStatus status)
{
    public RegisterGiftTokenStatus Status { get; set; } = status;
}

internal enum RegisterGiftTokenStatus
{
    InvalidToken,
    Expired,
    AlreadyRegistered,
    Success
}