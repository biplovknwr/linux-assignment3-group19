namespace LinuxCommandsApp.Models
{
    public class CommandInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Example { get; set; }
        public string Notes { get; set; }

        public string ToDisplayString()
        {
            return $"{Name,-8} | {Category,-10} | {Description}\n" +
                   $"  Example: {Example}\n" +
                   $"  Notes  : {Notes}";
        }
    }
}
