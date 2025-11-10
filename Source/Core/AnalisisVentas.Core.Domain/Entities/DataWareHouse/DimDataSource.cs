namespace AnalisisVentas.Core.Domain.Entities.DataWareHouse
{
    public class DimDataSource
    {
              public int DataSourceKey { get; set; }
        public int? SourceID { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public string? Description { get; set; }
    }
}