namespace DesignPatterns._4_Builder
{
    public class Program
    {
        static void Main(string[] args)
        {
            var builder = new CarBuilder();

            Console.WriteLine("Build Full Product:");
            builder.BuildWheels();
            builder.BuildEngine();
            builder.BuildSteering();

            var cutomBuilder = new CarBuilder();

            Console.WriteLine("Build Partial Product:");
            cutomBuilder.BuildEngine();
            Console.Write(cutomBuilder.GetProduct().ListParts());
        }
    }
}
