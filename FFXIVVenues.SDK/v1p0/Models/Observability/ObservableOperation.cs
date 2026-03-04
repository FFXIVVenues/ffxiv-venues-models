using System.Text.Json.Serialization;

namespace FFXIVVenues.SDK.v1p0.Models.Observability
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ObservableOperation
    {
        Create,
        Update,
        Delete
    }
}