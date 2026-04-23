namespace DesignPatterns._2_Factory_Method
{
    public class BeefBurgerRestaurant : Restauraunt
    {
        public override Burger CreateBurger()
        {
            return new BeefBurger();

        }
    }
}
