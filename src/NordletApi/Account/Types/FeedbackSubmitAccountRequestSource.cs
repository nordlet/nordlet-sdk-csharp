using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(FeedbackSubmitAccountRequestSource.FeedbackSubmitAccountRequestSourceSerializer)
)]
[Serializable]
public readonly record struct FeedbackSubmitAccountRequestSource : IStringEnum
{
    public static readonly FeedbackSubmitAccountRequestSource Mcp = new(Values.Mcp);

    public static readonly FeedbackSubmitAccountRequestSource Api = new(Values.Api);

    public static readonly FeedbackSubmitAccountRequestSource App = new(Values.App);

    public FeedbackSubmitAccountRequestSource(string value)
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
    public static FeedbackSubmitAccountRequestSource FromCustom(string value)
    {
        return new FeedbackSubmitAccountRequestSource(value);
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

    public static bool operator ==(FeedbackSubmitAccountRequestSource value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FeedbackSubmitAccountRequestSource value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FeedbackSubmitAccountRequestSource value) => value.Value;

    public static explicit operator FeedbackSubmitAccountRequestSource(string value) => new(value);

    internal class FeedbackSubmitAccountRequestSourceSerializer
        : JsonConverter<FeedbackSubmitAccountRequestSource>
    {
        public override FeedbackSubmitAccountRequestSource Read(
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
            return new FeedbackSubmitAccountRequestSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FeedbackSubmitAccountRequestSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FeedbackSubmitAccountRequestSource ReadAsPropertyName(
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
            return new FeedbackSubmitAccountRequestSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FeedbackSubmitAccountRequestSource value,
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
        public const string Mcp = "mcp";

        public const string Api = "api";

        public const string App = "app";
    }
}
