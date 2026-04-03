using System.ComponentModel.DataAnnotations.Schema;

namespace Hermandad.BackEnd.Core.Domain.Entities
{
    /// <summary>
    /// Entidad que representa a un hermano de la hermandad
    /// </summary>
    [Table("Hermano")]
    public class Hermano : BaseEntity
    {
        /// <summary>
        /// Identificador único del hermano
        /// </summary>
        public int HermanoId { get; set; }
        /// <summary>
        /// Nombre del hermano
        /// </summary>
        public string Nombre { get; set; } = string.Empty;
        /// <summary>
        /// Apellidos del hermano
        /// </summary>
        public string Apellidos { get; set; } = string.Empty;
        /// <summary>
        /// Dirección del hermano
        /// </summary>
        public string Direccion { get; set; } = string.Empty;
        /// <summary>
        /// IBAN de la cuenta bancaria del hermano
        /// </summary>
        public string IBAN { get; set; } = string.Empty;
        /// <summary>
        /// DNI del hermano (opcional)
        /// </summary>
        public string? DNI { get; set; }
    }
}