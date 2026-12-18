namespace InvestmentPlatform.Data.Models.Enums
{
    public enum OrderType
    {
        Market = 1,   // изпълнява се веднага по текущата цена
        Limit = 2     // изпълнява се, когато цената достигне зададената
    }
}