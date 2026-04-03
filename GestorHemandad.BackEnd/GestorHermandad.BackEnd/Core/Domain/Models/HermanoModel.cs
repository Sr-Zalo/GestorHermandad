namespace Hermandad.BackEnd.Core.Domain.Models
{
    /// <summary>
    /// Modelo de transferencia de datos para Hermano
    /// </summary>
    public class HermanoModel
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