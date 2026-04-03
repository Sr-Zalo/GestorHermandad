using System.ComponentModel.DataAnnotations.Schema;

namespace Hermandad.BackEnd.Core.Domain.Entities
{
    /// <summary>
    /// Entidad que representa un recibo de pago de un hermano
    /// </summary>
    [Table("Recibo")]
    public class Recibo : BaseEntity
    {
        /// <summary>
        /// Identificador único del recibo
        /// </summary>
        public int ReciboId { get; set; }
        /// <summary>
        /// Identificador del hermano asociado
        /// </summary>
        public int HermanoId { get; set; }
        /// <summary>
        /// Concepto del recibo
        /// </summary>
        public string? Concepto { get; set; }
        /// <summary>
        /// Importe del recibo
        /// </summary>
        public decimal Importe { get; set; }
        /// <summary>
        /// Fecha de emisión del recibo
        /// </summary>
        public DateTime FechaEmision { get; set; }
        /// <summary>
        /// Fecha de pago del recibo (null si está pendiente)
        /// </summary>
        public DateTime? FechaPago { get; set; }
        /// <summary>
        /// Estado del recibo: 0=Pendiente, 1=Pagado, 2=Devuelto
        /// </summary>
        public byte Estado { get; set; }
        /// <summary>
        /// Navegación al hermano asociado
        /// </summary>
        public Hermano? Hermano { get; set; }
    }
}