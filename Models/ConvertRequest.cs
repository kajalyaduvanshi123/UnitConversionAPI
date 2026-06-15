namespace WebApplication1.Models
{
    public class ConvertRequest
    {
        public double Value { get; set; }
        public string FromUnit { get; set; } = ""; 
        public string ToUnit { get; set; } = "";
    }
}
