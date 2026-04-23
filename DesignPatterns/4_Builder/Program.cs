namespace DesignPatterns._4_Builder
{
    public class Program
    {
        static void Main(string[] args)
        {
            var builder = new CarBuilder();
            builder.BuildWheels();
            builder.BuildEngine();
            builder.BuildSteering();

            var cutomBuilder = new CarBuilder();
            cutomBuilder.BuildEngine();
        }
    }
}
