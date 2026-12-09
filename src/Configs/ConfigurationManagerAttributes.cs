/// <summary>
/// Order metadata understood by Silksong.ModMenu's automatic ConfigFile menu generator.
/// ModMenu detects this attribute by type name and reads <see cref="Order"/> through reflection.
/// </summary>
internal sealed class ConfigurationManagerAttributes {
    /// <summary>
    /// Relative display order. Higher values appear higher in the menu.
    /// </summary>
    public int? Order;
}
