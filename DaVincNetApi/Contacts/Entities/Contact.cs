using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace DaVincNetApi.Contacts.Entities
{
    [System.ComponentModel.DataAnnotations.Schema.Table("Contact")]
    [Supabase.Postgrest.Attributes.Table("Contact")]
    public class Contact : BaseModel
    {
        [Key]
        [System.ComponentModel.DataAnnotations.Schema.Column("ID")]
        [PrimaryKey("ID")]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        [System.ComponentModel.DataAnnotations.Schema.Column("NOME")]
        [Supabase.Postgrest.Attributes.Column("NOME")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [System.ComponentModel.DataAnnotations.Schema.Column("IDADE")]
        [Supabase.Postgrest.Attributes.Column("IDADE")]
        public int Idade { get; set; }
    }
}
