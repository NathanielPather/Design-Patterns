namespace DesignPatterns._4_Builder
{
    public class CarBuilder : ICarBuilder
    {
        private Car _product = new Car();

        public CarBuilder()
        {
            this.Reset();
        }

        public void Reset()
        {
            this._product = new Car();
        }

        public Car GetProduct()
        {
            Car result = this._product;
            this.Reset();

            return result;
        }

        public void BuildEngine()
        {
            throw new NotImplementedException();
        }

        public void BuildSteering()
        {
            throw new NotImplementedException();
        }

        public void BuildWheels()
        {
            throw new NotImplementedException();
        }
    }
}
