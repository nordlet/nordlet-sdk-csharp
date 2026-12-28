using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind.HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKindSerializer)
)]
[Serializable]
public readonly record struct HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind
    : IStringEnum
{
    public static readonly HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind Allowance =
        new(Values.Allowance);

    public static readonly HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind EmployeeTax =
        new(Values.EmployeeTax);

    public static readonly HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind EmployeeContribution =
        new(Values.EmployeeContribution);

    public static readonly HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind EmployerContribution =
        new(Values.EmployerContribution);

    public static readonly HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind EmployerPayment =
        new(Values.EmployerPayment);

    public HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind(string value)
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
    public static HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind FromCustom(
        string value
    )
    {
        return new HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind(value);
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
        HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind value
    ) => value.Value;

    public static explicit operator HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind(
        string value
    ) => new(value);

    internal class HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKindSerializer
        : JsonConverter<HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind>
    {
        public override HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind Read(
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
            return new HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind ReadAsPropertyName(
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
            return new HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            HuTerminationCalculateDeclarationsResponseTaxPreviewComponentsItemKind value,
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
        public const string Allowance = "allowance";

        public const string EmployeeTax = "employee_tax";

        public const string EmployeeContribution = "employee_contribution";

        public const string EmployerContribution = "employer_contribution";

        public const string EmployerPayment = "employer_payment";
    }
}
