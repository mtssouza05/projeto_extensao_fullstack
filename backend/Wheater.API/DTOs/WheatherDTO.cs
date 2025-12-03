namespace Wheater.API.DTOs
{
    public record WheatherDTO
    {
        public string City { get; set; }
        public double Temperature { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public string Time { get; set; }
    }
}
