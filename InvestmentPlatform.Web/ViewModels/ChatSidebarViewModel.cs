namespace InvestmentPlatform.Web.ViewModels
{
    public class ChatSidebarViewModel
    {
        // Активът от текущата страница – подава се като контекст към AI
        public int? AssetId { get; set; }
        public string? AssetSymbol { get; set; }

        // true, когато няма API ключ
        public bool IsDemoMode { get; set; }
    }
}