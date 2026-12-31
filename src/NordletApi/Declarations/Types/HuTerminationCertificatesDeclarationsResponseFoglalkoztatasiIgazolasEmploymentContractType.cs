using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType.HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractTypeSerializer)
)]
[Serializable]
public readonly record struct HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType
    : IStringEnum
{
    public static readonly HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType Permanent =
        new(Values.Permanent);

    public static readonly HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType FixedTerm =
        new(Values.FixedTerm);

    public HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType(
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
    public static HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType FromCustom(
        string value
    )
    {
        return new HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType(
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
        HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType value
    ) => value.Value;

    public static explicit operator HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType(
        string value
    ) => new(value);

    internal class HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractTypeSerializer
        : JsonConverter<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType>
    {
        public override HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType Read(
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
            return new HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType ReadAsPropertyName(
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
            return new HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType value,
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
        public const string Permanent = "permanent";

        public const string FixedTerm = "fixed_term";
    }
}
