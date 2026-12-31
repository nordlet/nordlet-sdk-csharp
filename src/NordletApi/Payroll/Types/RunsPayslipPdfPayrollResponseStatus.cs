using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(RunsPayslipPdfPayrollResponseStatus.RunsPayslipPdfPayrollResponseStatusSerializer)
)]
[Serializable]
public readonly record struct RunsPayslipPdfPayrollResponseStatus : IStringEnum
{
    public static readonly RunsPayslipPdfPayrollResponseStatus Draft = new(Values.Draft);

    public static readonly RunsPayslipPdfPayrollResponseStatus Approved = new(Values.Approved);

    public static readonly RunsPayslipPdfPayrollResponseStatus Reversed = new(Values.Reversed);

    public static readonly RunsPayslipPdfPayrollResponseStatus Cancelled = new(Values.Cancelled);

    public RunsPayslipPdfPayrollResponseStatus(string value)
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
    public static RunsPayslipPdfPayrollResponseStatus FromCustom(string value)
    {
        return new RunsPayslipPdfPayrollResponseStatus(value);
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

    public static bool operator ==(RunsPayslipPdfPayrollResponseStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(RunsPayslipPdfPayrollResponseStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(RunsPayslipPdfPayrollResponseStatus value) =>
        value.Value;

    public static explicit operator RunsPayslipPdfPayrollResponseStatus(string value) => new(value);

    internal class RunsPayslipPdfPayrollResponseStatusSerializer
        : JsonConverter<RunsPayslipPdfPayrollResponseStatus>
    {
        public override RunsPayslipPdfPayrollResponseStatus Read(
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
            return new RunsPayslipPdfPayrollResponseStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RunsPayslipPdfPayrollResponseStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RunsPayslipPdfPayrollResponseStatus ReadAsPropertyName(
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
            return new RunsPayslipPdfPayrollResponseStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RunsPayslipPdfPayrollResponseStatus value,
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
        public const string Draft = "draft";

        public const string Approved = "approved";

        public const string Reversed = "reversed";

        public const string Cancelled = "cancelled";
    }
}
