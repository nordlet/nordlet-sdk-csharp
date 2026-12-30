using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(TerminationsCalculatePayrollResponseExitFilingDeadlineUnit.TerminationsCalculatePayrollResponseExitFilingDeadlineUnitSerializer)
)]
[Serializable]
public readonly record struct TerminationsCalculatePayrollResponseExitFilingDeadlineUnit
    : IStringEnum
{
    public static readonly TerminationsCalculatePayrollResponseExitFilingDeadlineUnit Calendar =
        new(Values.Calendar);

    public static readonly TerminationsCalculatePayrollResponseExitFilingDeadlineUnit Working = new(
        Values.Working
    );

    public static readonly TerminationsCalculatePayrollResponseExitFilingDeadlineUnit NextPayroll =
        new(Values.NextPayroll);

    public TerminationsCalculatePayrollResponseExitFilingDeadlineUnit(string value)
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
    public static TerminationsCalculatePayrollResponseExitFilingDeadlineUnit FromCustom(
        string value
    )
    {
        return new TerminationsCalculatePayrollResponseExitFilingDeadlineUnit(value);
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
        TerminationsCalculatePayrollResponseExitFilingDeadlineUnit value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        TerminationsCalculatePayrollResponseExitFilingDeadlineUnit value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        TerminationsCalculatePayrollResponseExitFilingDeadlineUnit value
    ) => value.Value;

    public static explicit operator TerminationsCalculatePayrollResponseExitFilingDeadlineUnit(
        string value
    ) => new(value);

    internal class TerminationsCalculatePayrollResponseExitFilingDeadlineUnitSerializer
        : JsonConverter<TerminationsCalculatePayrollResponseExitFilingDeadlineUnit>
    {
        public override TerminationsCalculatePayrollResponseExitFilingDeadlineUnit Read(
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
            return new TerminationsCalculatePayrollResponseExitFilingDeadlineUnit(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            TerminationsCalculatePayrollResponseExitFilingDeadlineUnit value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override TerminationsCalculatePayrollResponseExitFilingDeadlineUnit ReadAsPropertyName(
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
            return new TerminationsCalculatePayrollResponseExitFilingDeadlineUnit(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            TerminationsCalculatePayrollResponseExitFilingDeadlineUnit value,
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
        public const string Calendar = "calendar";

        public const string Working = "working";

        public const string NextPayroll = "next_payroll";
    }
}
