using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource.HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSourceSerializer)
)]
[Serializable]
public readonly record struct HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource
    : IStringEnum
{
    public static readonly HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource LeaveBalance =
        new(Values.LeaveBalance);

    public static readonly HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource Statutory =
        new(Values.Statutory);

    public HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource(
        string value
    )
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
    public static HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource FromCustom(
        string value
    )
    {
        return new HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource(
            value
        );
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
        HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource value
    ) => value.Value;

    public static explicit operator HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource(
        string value
    ) => new(value);

    internal class HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSourceSerializer
        : JsonConverter<HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource>
    {
        public override HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource Read(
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
            return new HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource ReadAsPropertyName(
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
            return new HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource value,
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
