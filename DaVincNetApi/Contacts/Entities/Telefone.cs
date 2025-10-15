using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace DaVincNetApi.Contacts.Entities
{
    [System.ComponentModel.DataAnnotations.Schema.Table("Telefone")]
    [Supabase.Postgrest.Attributes.Table("Telefone")]
    public class Telefone : BaseModel
    {
        [Key]
        [System.ComponentModel.DataAnnotations.Schema.Column("ID")]
        [PrimaryKey("ID")]
        public Guid Id { get; set; }

        [Required]
        [System.ComponentModel.DataAnnotations.Schema.Column("IDCONTATO")]
        [Supabase.Postgrest.Attributes.Column("IDCONTATO")]
        public Guid IdContato { get; set; }

        [Required]
        [MaxLength(16)]
        [System.ComponentModel.DataAnnotations.Schema.Column("NUMERO")]
        [Supabase.Postgrest.Attributes.Column("NUMERO")]
        public string Numero { get; set; } = string.Empty;
    }
}
