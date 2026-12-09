using System.Text.Json.Serialization;

namespace BikeShopManager.AppCore.Features.Errors;

public record Error(
    string Code,
    string Message,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IDictionary<string, string[]>? Errors = null
)
{
    internal static Error None => new Error("Error.None", "No message !");

    // Public : the WebApi global exception handler returns the same error.
    // Generic message on purpose : the exception details go to the logs, never to the client.
    public static Error Exception =>
        new Error("Error.Exception", "An unexpected error occurred. Please try again later.");

    internal static Error Null => new Error("Error.Null", "Null value returned !");
    internal static Error Empty => new Error("Error.TableIsEmpty", "Table is empty !");
}
