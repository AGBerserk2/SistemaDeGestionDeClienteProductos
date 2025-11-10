namespace AnalisisVentas.Core.Application.Dto.DataWareHouse
{
    public class DimDataSourceDto
    {
              public int DataSourceKey { get; set; }
        public int? SourceID { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public string? Description { get; set; }
    }
}