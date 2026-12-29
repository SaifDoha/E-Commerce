namespace ECommerce.Strategies
{
    public class PromotionPourcentage : IStrategiePromotion
    {
        public decimal CalculerPrix(decimal prix, decimal valeur)
        {
            decimal prixFinal = prix - (prix * valeur / 100);
            return Math.Round(prixFinal, 2, MidpointRounding.AwayFromZero);
        }
    }
}
