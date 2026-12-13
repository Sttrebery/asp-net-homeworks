namespace homework_9.Models;

public class Forecast
{
    public int Id { get; set; }
    public string City  { get; set; } = string.Empty;
    public double Temperature  { get; set; }
    public double WindSpeed { get; set; }
    public string Description { get; set; } = string.Empty;
}