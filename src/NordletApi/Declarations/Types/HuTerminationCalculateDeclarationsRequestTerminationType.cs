using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(HuTerminationCalculateDeclarationsRequestTerminationType.HuTerminationCalculateDeclarationsRequestTerminationTypeSerializer)
)]
[Serializable]
public readonly record struct HuTerminationCalculateDeclarationsRequestTerminationType : IStringEnum
{
    public static readonly HuTerminationCalculateDeclarationsRequestTerminationType EmployerNotice =
        new(Values.EmployerNotice);

    public static readonly HuTerminationCalculateDeclarationsRequestTerminationType EmployeeNotice =
        new(Values.EmployeeNotice);

    public static readonly HuTerminationCalculateDeclarationsRequestTerminationType MutualAgreement =
        new(Values.MutualAgreement);

    public static readonly HuTerminationCalculateDeclarationsRequestTerminationType Immediate = new(
        Values.Immediate
    );

    public static readonly HuTerminationCalculateDeclarationsRequestTerminationType FixedTermExpiry =
        new(Values.FixedTermExpiry);

    public HuTerminationCalculateDeclarationsRequestTerminationType(string value)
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
    public static HuTerminationCalculateDeclarationsRequestTerminationType FromCustom(string value)
    {
        return new HuTerminationCalculateDeclarationsRequestTerminationType(value);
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
        HuTerminationCalculateDeclarationsRequestTerminationType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        HuTerminationCalculateDeclarationsRequestTerminationType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        HuTerminationCalculateDeclarationsRequestTerminationType value
    ) => value.Value;

    public static explicit operator HuTerminationCalculateDeclarationsRequestTerminationType(
        string value
    ) => new(value);

    internal class HuTerminationCalculateDeclarationsRequestTerminationTypeSerializer
        : JsonConverter<HuTerminationCalculateDeclarationsRequestTerminationType>
    {
        public override HuTerminationCalculateDeclarationsRequestTerminationType Read(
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
            return new HuTerminationCalculateDeclarationsRequestTerminationType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            HuTerminationCalculateDeclarationsRequestTerminationType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override HuTerminationCalculateDeclarationsRequestTerminationType ReadAsPropertyName(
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
            return new HuTerminationCalculateDeclarationsRequestTerminationType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            HuTerminationCalculateDeclarationsRequestTerminationType value,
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
