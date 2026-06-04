namespace CarMarket.BusinessLogic.Structure
{
    public static class JwtSettings
    {
        public const string Issuer = "CarMarketApi";
        public const string Audience = "CarMarketClients";
        public const string SecretKey = "carmarket_2026_super_secret_min_32_chars!";
        public const int ExpireMinutes = 60;
    }
}
