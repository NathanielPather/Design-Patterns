namespace DesignPatterns._3_Abstract_Factory
{
    public abstract class Company
    {
        public abstract IGpu CreateGpu();
        public abstract IMonitor CreateMonitor(); 
    }
}
