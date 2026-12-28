using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(HuKivaPreviewDeclarationsResponseKind.HuKivaPreviewDeclarationsResponseKindSerializer)
)]
[Serializable]
public readonly record struct HuKivaPreviewDeclarationsResponseKind : IStringEnum
{
    public static readonly HuKivaPreviewDeclarationsResponseKind Advance = new(Values.Advance);

    public static readonly HuKivaPreviewDeclarationsResponseKind Annual = new(Values.Annual);

    public HuKivaPreviewDeclarationsResponseKind(string value)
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
    public static HuKivaPreviewDeclarationsResponseKind FromCustom(string value)
    {
        return new HuKivaPreviewDeclarationsResponseKind(value);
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

    public static bool operator ==(HuKivaPreviewDeclarationsResponseKind value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(HuKivaPreviewDeclarationsResponseKind value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(HuKivaPreviewDeclarationsResponseKind value) =>
        value.Value;

    public static explicit operator HuKivaPreviewDeclarationsResponseKind(string value) =>
        new(value);

    internal class HuKivaPreviewDeclarationsResponseKindSerializer
        : JsonConverter<HuKivaPreviewDeclarationsResponseKind>
    {
        public override HuKivaPreviewDeclarationsResponseKind Read(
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
            return new HuKivaPreviewDeclarationsResponseKind(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            HuKivaPreviewDeclarationsResponseKind value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override HuKivaPreviewDeclarationsResponseKind ReadAsPropertyName(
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
            return new HuKivaPreviewDeclarationsResponseKind(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            HuKivaPreviewDeclarationsResponseKind value,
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
        public const string Advance = "advance";

        public const string Annual = "annual";
    }
}
