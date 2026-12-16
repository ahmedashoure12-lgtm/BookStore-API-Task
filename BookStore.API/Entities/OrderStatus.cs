using System.Text.Json.Serialization;

namespace BookStore.API.Entities;

// بيتخزن في الـ DB كنص (Pending, Paid...) وبيتقري ويتكتب في الـ JSON كنص برضه
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OrderStatus
{
    Pending = 0,
    Paid = 1,
    Shipped = 2,
    Delivered = 3,
    Cancelled = 4
}
