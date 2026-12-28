using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(HuTerminationCertificatesDeclarationsResponseTerminationType.HuTerminationCertificatesDeclarationsResponseTerminationTypeSerializer)
)]
[Serializable]
public readonly record struct HuTerminationCertificatesDeclarationsResponseTerminationType
    : IStringEnum
{
    public static readonly HuTerminationCertificatesDeclarationsResponseTerminationType EmployerNotice =
        new(Values.EmployerNotice);

    public static readonly HuTerminationCertificatesDeclarationsResponseTerminationType EmployeeNotice =
        new(Values.EmployeeNotice);

    public static readonly HuTerminationCertificatesDeclarationsResponseTerminationType MutualAgreement =
        new(Values.MutualAgreement);

    public static readonly HuTerminationCertificatesDeclarationsResponseTerminationType Immediate =
        new(Values.Immediate);

    public static readonly HuTerminationCertificatesDeclarationsResponseTerminationType FixedTermExpiry =
        new(Values.FixedTermExpiry);

    public HuTerminationCertificatesDeclarationsResponseTerminationType(string value)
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
    public static HuTerminationCertificatesDeclarationsResponseTerminationType FromCustom(
        string value
    )
    {
        return new HuTerminationCertificatesDeclarationsResponseTerminationType(value);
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
        HuTerminationCertificatesDeclarationsResponseTerminationType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        HuTerminationCertificatesDeclarationsResponseTerminationType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        HuTerminationCertificatesDeclarationsResponseTerminationType value
    ) => value.Value;

    public static explicit operator HuTerminationCertificatesDeclarationsResponseTerminationType(
        string value
    ) => new(value);

    internal class HuTerminationCertificatesDeclarationsResponseTerminationTypeSerializer
        : JsonConverter<HuTerminationCertificatesDeclarationsResponseTerminationType>
    {
        public override HuTerminationCertificatesDeclarationsResponseTerminationType Read(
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
            return new HuTerminationCertificatesDeclarationsResponseTerminationType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            HuTerminationCertificatesDeclarationsResponseTerminationType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override HuTerminationCertificatesDeclarationsResponseTerminationType ReadAsPropertyName(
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
            return new HuTerminationCertificatesDeclarationsResponseTerminationType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            HuTerminationCertificatesDeclarationsResponseTerminationType value,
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
        public const string EmployerNotice = "employer_notice";

        public const string EmployeeNotice = "employee_notice";

        public const string MutualAgreement = "mutual_agreement";

        public const string Immediate = "immediate";

        public const string FixedTermExpiry = "fixed_term_expiry";
    }
}
