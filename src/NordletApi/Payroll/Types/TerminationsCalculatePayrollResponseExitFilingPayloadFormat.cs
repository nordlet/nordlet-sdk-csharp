using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(TerminationsCalculatePayrollResponseExitFilingPayloadFormat.TerminationsCalculatePayrollResponseExitFilingPayloadFormatSerializer)
)]
[Serializable]
public readonly record struct TerminationsCalculatePayrollResponseExitFilingPayloadFormat
    : IStringEnum
{
    public static readonly TerminationsCalculatePayrollResponseExitFilingPayloadFormat Xml = new(
        Values.Xml
    );

    public static readonly TerminationsCalculatePayrollResponseExitFilingPayloadFormat Dsn = new(
        Values.Dsn
    );

    public static readonly TerminationsCalculatePayrollResponseExitFilingPayloadFormat Json = new(
        Values.Json
    );

    public TerminationsCalculatePayrollResponseExitFilingPayloadFormat(string value)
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
    public static TerminationsCalculatePayrollResponseExitFilingPayloadFormat FromCustom(
        string value
    )
    {
        return new TerminationsCalculatePayrollResponseExitFilingPayloadFormat(value);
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
        TerminationsCalculatePayrollResponseExitFilingPayloadFormat value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        TerminationsCalculatePayrollResponseExitFilingPayloadFormat value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        TerminationsCalculatePayrollResponseExitFilingPayloadFormat value
    ) => value.Value;

    public static explicit operator TerminationsCalculatePayrollResponseExitFilingPayloadFormat(
        string value
    ) => new(value);

    internal class TerminationsCalculatePayrollResponseExitFilingPayloadFormatSerializer
        : JsonConverter<TerminationsCalculatePayrollResponseExitFilingPayloadFormat>
    {
        public override TerminationsCalculatePayrollResponseExitFilingPayloadFormat Read(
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
            return new TerminationsCalculatePayrollResponseExitFilingPayloadFormat(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            TerminationsCalculatePayrollResponseExitFilingPayloadFormat value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override TerminationsCalculatePayrollResponseExitFilingPayloadFormat ReadAsPropertyName(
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
            return new TerminationsCalculatePayrollResponseExitFilingPayloadFormat(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            TerminationsCalculatePayrollResponseExitFilingPayloadFormat value,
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
        public const string Xml = "xml";

        public const string Dsn = "dsn";

        public const string Json = "json";
    }
}
