namespace Hermandad.BackEnd.Core.Domain.Models
{
    /// <summary>
    /// Modelo de transferencia de datos para Recibo
    /// </summary>
    public class ReciboModel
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
        /// Nombre completo del hermano (para mostrar en listados)
        /// </summary>
        public string NombreHermano { get; set; } = string.Empty;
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

    }
}