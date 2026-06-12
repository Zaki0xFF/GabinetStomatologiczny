using System.Threading.Tasks;

namespace GabinetStomatologiczny.Services
{
    public interface IWeatherService
    {
        Task<WeatherInfo?> GetCurrentWeatherAsync();
    }

    public class WeatherInfo
    {
        public double Temperature { get; set; }
        public double WindSpeed { get; set; }
        public int WeatherCode { get; set; }
        public bool IsSuccess { get; set; }
    }
}
