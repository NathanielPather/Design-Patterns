namespace DesignPatterns._4_Builder
{
    public interface ICarBuilder
    {
        void BuildWheels();
        void BuildSteering();
        void BuildEngine();
    }
}
