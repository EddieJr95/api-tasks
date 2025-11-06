using System.Text.Json.Serialization;

namespace MyNewApp.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TaskStatus
    {
        EmAndamento,
        Pendente,
        Concluida
    }
}
