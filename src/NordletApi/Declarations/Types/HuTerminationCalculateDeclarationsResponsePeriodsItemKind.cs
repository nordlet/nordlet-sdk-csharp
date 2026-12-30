using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(HuTerminationCalculateDeclarationsResponsePeriodsItemKind.HuTerminationCalculateDeclarationsResponsePeriodsItemKindSerializer)
)]
[Serializable]
public readonly record struct HuTerminationCalculateDeclarationsResponsePeriodsItemKind
    : IStringEnum
{
    public static readonly HuTerminationCalculateDeclarationsResponsePeriodsItemKind Worked = new(
        Values.Worked
    );

    public static readonly HuTerminationCalculateDeclarationsResponsePeriodsItemKind SickEmployer =
        new(Values.SickEmployer);

    public static readonly HuTerminationCalculateDeclarationsResponsePeriodsItemKind Release = new(
        Values.Release
    );

    public HuTerminationCalculateDeclarationsResponsePeriodsItemKind(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static HuTerminationCalculateDeclarationsResponsePeriodsItemKind FromCustom(string value)
    {
        return new HuTerminationCalculateDeclarationsResponsePeriodsItemKind(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(
        HuTerminationCalculateDeclarationsResponsePeriodsItemKind value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        HuTerminationCalculateDeclarationsResponsePeriodsItemKind value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        HuTerminationCalculateDeclarationsResponsePeriodsItemKind value
    ) => value.Value;

    public static explicit operator HuTerminationCalculateDeclarationsResponsePeriodsItemKind(
        string value
    ) => new(value);

    internal class HuTerminationCalculateDeclarationsResponsePeriodsItemKindSerializer
        : JsonConverter<HuTerminationCalculateDeclarationsResponsePeriodsItemKind>
    {
        public override HuTerminationCalculateDeclarationsResponsePeriodsItemKind Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new HuTerminationCalculateDeclarationsResponsePeriodsItemKind(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            HuTerminationCalculateDeclarationsResponsePeriodsItemKind value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override HuTerminationCalculateDeclarationsResponsePeriodsItemKind ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new HuTerminationCalculateDeclarationsResponsePeriodsItemKind(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            HuTerminationCalculateDeclarationsResponsePeriodsItemKind value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Worked = "worked";

        public const string SickEmployer = "sick_employer";

        public const string Release = "release";
    }
}
