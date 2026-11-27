using Flagrum.Experimental.Architecture;

namespace Flagrum.Experimental.ModManager.Editor;

public class AddFileViewModel
{
    [DataUri(ErrorMessage = "Invalid URI. Please carefully check your URI for errors and try again.")]
    public string? Uri { get; set; }
}