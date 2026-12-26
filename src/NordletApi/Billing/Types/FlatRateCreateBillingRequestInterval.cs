using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(FlatRateCreateBillingRequestInterval.FlatRateCreateBillingRequestIntervalSerializer)
)]
[Serializable]
public readonly record struct FlatRateCreateBillingRequestInterval : IStringEnum
{
    public static readonly FlatRateCreateBillingRequestInterval Month = new(Values.Month);

    public static readonly FlatRateCreateBillingRequestInterval Year = new(Values.Year);

    public FlatRateCreateBillingRequestInterval(string value)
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
    public static FlatRateCreateBillingRequestInterval FromCustom(string value)
    {
        return new FlatRateCreateBillingRequestInterval(value);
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

    public static bool operator ==(FlatRateCreateBillingRequestInterval value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlatRateCreateBillingRequestInterval value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlatRateCreateBillingRequestInterval value) =>
        value.Value;

    public static explicit operator FlatRateCreateBillingRequestInterval(string value) =>
        new(value);

    internal class FlatRateCreateBillingRequestIntervalSerializer
        : JsonConverter<FlatRateCreateBillingRequestInterval>
    {
        public override FlatRateCreateBillingRequestInterval Read(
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
            return new FlatRateCreateBillingRequestInterval(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlatRateCreateBillingRequestInterval value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlatRateCreateBillingRequestInterval ReadAsPropertyName(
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
            return new FlatRateCreateBillingRequestInterval(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlatRateCreateBillingRequestInterval value,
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
        public const string Month = "month";

        public const string Year = "year";
    }
}
