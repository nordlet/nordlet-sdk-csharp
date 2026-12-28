using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource.HuTerminationCalculateDeclarationsResponseLeaveYearsItemSourceSerializer)
)]
[Serializable]
public readonly record struct HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource
    : IStringEnum
{
    public static readonly HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource LeaveBalance =
        new(Values.LeaveBalance);

    public static readonly HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource Statutory =
        new(Values.Statutory);

    public HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource(string value)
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
    public static HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource FromCustom(
        string value
    )
    {
        return new HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource(value);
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
        HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource value
    ) => value.Value;

    public static explicit operator HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource(
        string value
    ) => new(value);

    internal class HuTerminationCalculateDeclarationsResponseLeaveYearsItemSourceSerializer
        : JsonConverter<HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource>
    {
        public override HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource Read(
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
            return new HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource ReadAsPropertyName(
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
            return new HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource value,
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
        public const string LeaveBalance = "leave_balance";

        public const string Statutory = "statutory";
    }
}
