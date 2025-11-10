namespace AnalisisVentas.Core.Application.Dto.DataWareHouse
{
    public class DimCustomerDto
    {
        public int CustomerKey { get; set; } // Clave surrogate del DW
        public int? CustomerID { get; set; } // ID original (del sistema transaccional)
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public int? SourceID { get; set; } 
    }
}