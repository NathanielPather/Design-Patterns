namespace DesignPatterns._3_Abstract_Factory
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Company msi = new MsiManufacturer();
            IGpu msiGpu = msi.CreateGpu();
            IMonitor msiMonitor = msi.CreateMonitor();

            Company asus = new AsusManufacturer();
            IGpu asusGpu = asus.CreateGpu();
            IMonitor AsusMonitor = asus.CreateMonitor();
        }
    }
}
