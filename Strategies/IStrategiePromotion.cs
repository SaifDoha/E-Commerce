namespace ECommerce.Strategies
{
    public interface IStrategiePromotion
    {
        decimal CalculerPrix(decimal prix, decimal valeur);
    }
}
