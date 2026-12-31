using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(RunsPayslipPdfPayrollResponseContentType.RunsPayslipPdfPayrollResponseContentTypeSerializer)
)]
[Serializable]
public readonly record struct RunsPayslipPdfPayrollResponseContentType : IStringEnum
{
    public static readonly RunsPayslipPdfPayrollResponseContentType ApplicationPdf = new(
        Values.ApplicationPdf
    );

    public RunsPayslipPdfPayrollResponseContentType(string value)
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
    public static RunsPayslipPdfPayrollResponseContentType FromCustom(string value)
    {
        return new RunsPayslipPdfPayrollResponseContentType(value);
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
        RunsPayslipPdfPayrollResponseContentType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        RunsPayslipPdfPayrollResponseContentType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(RunsPayslipPdfPayrollResponseContentType value) =>
        value.Value;

    public static explicit operator RunsPayslipPdfPayrollResponseContentType(string value) =>
        new(value);

    internal class RunsPayslipPdfPayrollResponseContentTypeSerializer
        : JsonConverter<RunsPayslipPdfPayrollResponseContentType>
    {
        public override RunsPayslipPdfPayrollResponseContentType Read(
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
            return new RunsPayslipPdfPayrollResponseContentType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RunsPayslipPdfPayrollResponseContentType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RunsPayslipPdfPayrollResponseContentType ReadAsPropertyName(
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
            return new RunsPayslipPdfPayrollResponseContentType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RunsPayslipPdfPayrollResponseContentType value,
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
        public const string ApplicationPdf = "application/pdf";
    }
}
