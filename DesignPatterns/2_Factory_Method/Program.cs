namespace DesignPatterns._2_Factory_Method
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Restauraunt beefRestaurant = new BeefBurgerRestaurant();
            Burger beefBurger = beefRestaurant.OrderBurger();

            Restauraunt veggieRestaurant = new VeggieBurgerRestaurant();
            Burger veggieBurger = veggieRestaurant.OrderBurger();
        }
    }
}
