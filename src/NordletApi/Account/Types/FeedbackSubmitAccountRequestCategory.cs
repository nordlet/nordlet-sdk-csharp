using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(FeedbackSubmitAccountRequestCategory.FeedbackSubmitAccountRequestCategorySerializer)
)]
[Serializable]
public readonly record struct FeedbackSubmitAccountRequestCategory : IStringEnum
{
    public static readonly FeedbackSubmitAccountRequestCategory Bug = new(Values.Bug);

    public static readonly FeedbackSubmitAccountRequestCategory Feature = new(Values.Feature);

    public static readonly FeedbackSubmitAccountRequestCategory Friction = new(Values.Friction);

    public static readonly FeedbackSubmitAccountRequestCategory General = new(Values.General);

    public FeedbackSubmitAccountRequestCategory(string value)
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
    public static FeedbackSubmitAccountRequestCategory FromCustom(string value)
    {
        return new FeedbackSubmitAccountRequestCategory(value);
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

    public static bool operator ==(FeedbackSubmitAccountRequestCategory value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FeedbackSubmitAccountRequestCategory value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FeedbackSubmitAccountRequestCategory value) =>
        value.Value;

    public static explicit operator FeedbackSubmitAccountRequestCategory(string value) =>
        new(value);

    internal class FeedbackSubmitAccountRequestCategorySerializer
        : JsonConverter<FeedbackSubmitAccountRequestCategory>
    {
        public override FeedbackSubmitAccountRequestCategory Read(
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
            return new FeedbackSubmitAccountRequestCategory(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FeedbackSubmitAccountRequestCategory value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FeedbackSubmitAccountRequestCategory ReadAsPropertyName(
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
            return new FeedbackSubmitAccountRequestCategory(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FeedbackSubmitAccountRequestCategory value,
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
        public const string Bug = "bug";

        public const string Feature = "feature";

        public const string Friction = "friction";

        public const string General = "general";
    }
}
