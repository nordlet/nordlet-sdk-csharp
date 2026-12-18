using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[JsonConverter(
    typeof(PlKsefReceivedSyncDeclarationsResponseState.PlKsefReceivedSyncDeclarationsResponseStateSerializer)
)]
[Serializable]
public readonly record struct PlKsefReceivedSyncDeclarationsResponseState : IStringEnum
{
    public static readonly PlKsefReceivedSyncDeclarationsResponseState Started = new(
        Values.Started
    );

    public static readonly PlKsefReceivedSyncDeclarationsResponseState Pending = new(
        Values.Pending
    );

    public static readonly PlKsefReceivedSyncDeclarationsResponseState Done = new(Values.Done);

    public PlKsefReceivedSyncDeclarationsResponseState(string value)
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
    public static PlKsefReceivedSyncDeclarationsResponseState FromCustom(string value)
    {
        return new PlKsefReceivedSyncDeclarationsResponseState(value);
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
        PlKsefReceivedSyncDeclarationsResponseState value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        PlKsefReceivedSyncDeclarationsResponseState value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(PlKsefReceivedSyncDeclarationsResponseState value) =>
        value.Value;

    public static explicit operator PlKsefReceivedSyncDeclarationsResponseState(string value) =>
        new(value);

    internal class PlKsefReceivedSyncDeclarationsResponseStateSerializer
        : JsonConverter<PlKsefReceivedSyncDeclarationsResponseState>
    {
        public override PlKsefReceivedSyncDeclarationsResponseState Read(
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
            return new PlKsefReceivedSyncDeclarationsResponseState(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PlKsefReceivedSyncDeclarationsResponseState value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PlKsefReceivedSyncDeclarationsResponseState ReadAsPropertyName(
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
            return new PlKsefReceivedSyncDeclarationsResponseState(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PlKsefReceivedSyncDeclarationsResponseState value,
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
        public const string Started = "started";

        public const string Pending = "pending";

        public const string Done = "done";
    }
}
