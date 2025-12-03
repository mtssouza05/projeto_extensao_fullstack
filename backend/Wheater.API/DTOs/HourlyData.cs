namespace Wheater.API.DTOs
{
    public record HourlyData
    {
        public DateTime Time { get; set; }
        public double Temperature { get; set; }
        public int Humidity { get; set; }
        public double WinSpeed { get; set; }
    }
}
