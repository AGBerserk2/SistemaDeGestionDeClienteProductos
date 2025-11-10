namespace AnalisisVentas.Core.Application.Dto.DataWareHouse
{
    public class DimDateDto
    {
            public int DateKey { get; set; } // formato YYYYMMDD
        public DateTime Date { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public string DayOfWeek { get; set; } = string.Empty;
   
    }
}