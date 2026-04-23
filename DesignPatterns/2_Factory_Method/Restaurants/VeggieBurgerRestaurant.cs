namespace DesignPatterns._2_Factory_Method
{
    public class VeggieBurgerRestaurant : Restauraunt
    {
        public override Burger CreateBurger()
        {
            return new VeggieBurger();
        }
    }
}
