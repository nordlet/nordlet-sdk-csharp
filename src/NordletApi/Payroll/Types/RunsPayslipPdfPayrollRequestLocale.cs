using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(RunsPayslipPdfPayrollRequestLocale.RunsPayslipPdfPayrollRequestLocaleSerializer)
)]
[Serializable]
public readonly record struct RunsPayslipPdfPayrollRequestLocale : IStringEnum
{
    public static readonly RunsPayslipPdfPayrollRequestLocale En = new(Values.En);

    public static readonly RunsPayslipPdfPayrollRequestLocale Lt = new(Values.Lt);

    public static readonly RunsPayslipPdfPayrollRequestLocale De = new(Values.De);

    public static readonly RunsPayslipPdfPayrollRequestLocale Fr = new(Values.Fr);

    public static readonly RunsPayslipPdfPayrollRequestLocale Es = new(Values.Es);

    public static readonly RunsPayslipPdfPayrollRequestLocale It = new(Values.It);

    public static readonly RunsPayslipPdfPayrollRequestLocale Pt = new(Values.Pt);

    public static readonly RunsPayslipPdfPayrollRequestLocale Nl = new(Values.Nl);

    public static readonly RunsPayslipPdfPayrollRequestLocale Pl = new(Values.Pl);

    public static readonly RunsPayslipPdfPayrollRequestLocale Sv = new(Values.Sv);

    public static readonly RunsPayslipPdfPayrollRequestLocale Da = new(Values.Da);

    public static readonly RunsPayslipPdfPayrollRequestLocale No = new(Values.No);

    public static readonly RunsPayslipPdfPayrollRequestLocale Fi = new(Values.Fi);

    public static readonly RunsPayslipPdfPayrollRequestLocale Et = new(Values.Et);

    public static readonly RunsPayslipPdfPayrollRequestLocale Lv = new(Values.Lv);

    public static readonly RunsPayslipPdfPayrollRequestLocale Cs = new(Values.Cs);

    public static readonly RunsPayslipPdfPayrollRequestLocale Sk = new(Values.Sk);

    public static readonly RunsPayslipPdfPayrollRequestLocale Hu = new(Values.Hu);

    public static readonly RunsPayslipPdfPayrollRequestLocale Ro = new(Values.Ro);

    public static readonly RunsPayslipPdfPayrollRequestLocale Bg = new(Values.Bg);

    public static readonly RunsPayslipPdfPayrollRequestLocale Hr = new(Values.Hr);

    public static readonly RunsPayslipPdfPayrollRequestLocale Sl = new(Values.Sl);

    public static readonly RunsPayslipPdfPayrollRequestLocale El = new(Values.El);

    public static readonly RunsPayslipPdfPayrollRequestLocale Mt = new(Values.Mt);

    public static readonly RunsPayslipPdfPayrollRequestLocale Is = new(Values.Is);

    public static readonly RunsPayslipPdfPayrollRequestLocale Ga = new(Values.Ga);

    public static readonly RunsPayslipPdfPayrollRequestLocale Zh = new(Values.Zh);

    public static readonly RunsPayslipPdfPayrollRequestLocale Ja = new(Values.Ja);

    public static readonly RunsPayslipPdfPayrollRequestLocale Ar = new(Values.Ar);

    public static readonly RunsPayslipPdfPayrollRequestLocale Hi = new(Values.Hi);

    public static readonly RunsPayslipPdfPayrollRequestLocale Ru = new(Values.Ru);

    public static readonly RunsPayslipPdfPayrollRequestLocale Tr = new(Values.Tr);

    public static readonly RunsPayslipPdfPayrollRequestLocale Uk = new(Values.Uk);

    public RunsPayslipPdfPayrollRequestLocale(string value)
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
    public static RunsPayslipPdfPayrollRequestLocale FromCustom(string value)
    {
        return new RunsPayslipPdfPayrollRequestLocale(value);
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

    public static bool operator ==(RunsPayslipPdfPayrollRequestLocale value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(RunsPayslipPdfPayrollRequestLocale value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(RunsPayslipPdfPayrollRequestLocale value) => value.Value;

    public static explicit operator RunsPayslipPdfPayrollRequestLocale(string value) => new(value);

    internal class RunsPayslipPdfPayrollRequestLocaleSerializer
        : JsonConverter<RunsPayslipPdfPayrollRequestLocale>
    {
        public override RunsPayslipPdfPayrollRequestLocale Read(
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
            return new RunsPayslipPdfPayrollRequestLocale(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RunsPayslipPdfPayrollRequestLocale value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RunsPayslipPdfPayrollRequestLocale ReadAsPropertyName(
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
            return new RunsPayslipPdfPayrollRequestLocale(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RunsPayslipPdfPayrollRequestLocale value,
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
        public const string En = "en";

        public const string Lt = "lt";

        public const string De = "de";

        public const string Fr = "fr";

        public const string Es = "es";

        public const string It = "it";

        public const string Pt = "pt";

        public const string Nl = "nl";

        public const string Pl = "pl";

        public const string Sv = "sv";

        public const string Da = "da";

        public const string No = "no";

        public const string Fi = "fi";

        public const string Et = "et";

        public const string Lv = "lv";

        public const string Cs = "cs";

        public const string Sk = "sk";

        public const string Hu = "hu";

        public const string Ro = "ro";

        public const string Bg = "bg";

        public const string Hr = "hr";

        public const string Sl = "sl";

        public const string El = "el";

        public const string Mt = "mt";

        public const string Is = "is";

        public const string Ga = "ga";

        public const string Zh = "zh";

        public const string Ja = "ja";

        public const string Ar = "ar";

        public const string Hi = "hi";

        public const string Ru = "ru";

        public const string Tr = "tr";

        public const string Uk = "uk";
    }
}
