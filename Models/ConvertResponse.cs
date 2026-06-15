namespace WebApplication1.Models
{
    public class ConvertResponse
    {
        public double OriginalValue { get; set; }
        public string FromUnit { get; set; } = "";
        public string ToUnit { get; set; } = "";
        public double ConvertedValue { get; set; }
    }
}
