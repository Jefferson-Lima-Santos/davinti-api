using Newtonsoft.Json;

namespace DaVincNetApi.Contacts.Queries
{
    public class ContactDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("nome")]
        public string Nome { get; set; } = string.Empty;

        [JsonProperty("idade")]
        public int Idade { get; set; }

        [JsonProperty("telefones")]
        public List<TelefoneDto> Telefones { get; set; } = new List<TelefoneDto>();
    }

    public class TelefoneDto
    {

        [JsonProperty("numero")]
        public string Numero { get; set; } = string.Empty;
    }
}