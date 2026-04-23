
namespace DesignPatterns._3_Abstract_Factory
{
    public class MsiManufacturer : Company
    {
        public override IGpu CreateGpu()
        {
            throw new NotImplementedException();
        }

        public override IMonitor CreateMonitor()
        {
            throw new NotImplementedException();
        }
    }
}
