namespace DesignPatterns._2_Factory_Method
{
    public abstract class Restauraunt
    {
        public Burger OrderBurger()
        {
            Burger burger = CreateBurger();
            burger.Prepare();
            return burger;
        }

        public abstract Burger CreateBurger();
    }
}
