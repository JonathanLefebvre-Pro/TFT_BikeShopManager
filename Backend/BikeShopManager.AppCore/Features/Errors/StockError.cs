namespace BikeShopManager.AppCore.Features.Errors;

public static class StockError<T>
{
    public static Error NotFound =>
        new Error($"Stock{typeof(T).Name}Error.NotFound", $"{typeof(T).Name} not found !");
    public static Error NotInserted =>
        new Error($"Stock{typeof(T).Name}Error.NotInserted", $"{typeof(T).Name} not inserted !");
    public static Error NotUpdated =>
        new Error($"Stock{typeof(T).Name}Error.NotUpdated", $"{typeof(T).Name} not updated !");
    public static Error NotDisabled =>
        new Error($"Stock{typeof(T).Name}Error.NotDisabled", $"{typeof(T).Name} not disabled !");
    public static Error NotEnabled =>
        new Error($"Stock{typeof(T).Name}Error.NotEnabled", $"{typeof(T).Name} not enabled !");
    public static Error NotDeleted =>
        new Error($"Stock{typeof(T).Name}Error.NotDeleted", $"{typeof(T).Name} not deleted !");
    public static Error Empty =>
        new Error($"Stock{typeof(T).Name}Error.TableIsEmpty", $"{typeof(T).Name} table is empty !");

    public static Error ValidationError =>
        new Error(
            $"Stock{typeof(T).Name}Error.ValidationError",
            $"{typeof(T).Name} entity validation failed !"
        );

    /// <summary>
    /// Delete refused : the row is still used by other rows (SQL foreign keys).
    /// Message for humans (Scalar, logs) + detail per table in Errors for the frontend.
    /// </summary>
    /// <param name="references">Number of rows using the entity, per table (ex : "Articles" => 3).</param>
    public static Error InUse(IReadOnlyDictionary<string, int> references) =>
        new Error(
            $"Stock{typeof(T).Name}Error.InUse",
            references.Count == 0
                ? $"{typeof(T).Name} is still in use !"
                : $"{typeof(T).Name} is used by "
                    + string.Join(", ", references.Select(r => $"{r.Value} {r.Key}"))
                    + " !",
            references.ToDictionary(r => r.Key, r => new[] { r.Value.ToString() })
        );

    public static Error FromValidation(IDictionary<string, string[]> errors)
    {
        return new Error(
            $"Stock{typeof(T).Name}Error.ValidationError",
            $"{typeof(T).Name} entity validation failed !",
            errors
        );
    }

    public static Error AlreadyExists =>
        new Error(
            $"Stock{typeof(T).Name}Error.AlreadyExists",
            $"{typeof(T).Name} already exists !"
        );
}
