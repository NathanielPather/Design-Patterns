namespace DesignPatterns._4_Builder
{
    public class Car
    {
        private List<object> _parts = new List<object>();

        public void Add(string part)
        {
            this._parts.Add(part);
        }
    }
}
