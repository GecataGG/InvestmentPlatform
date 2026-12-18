namespace InvestmentPlatform.Core.DTOs
{
    public class WalletDto
    {
        public decimal Balance { get; set; }
        public decimal InitialBalance { get; set; }
        public string Currency { get; set; } = string.Empty;
    }
}