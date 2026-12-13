namespace Capital_Item_Justification.ViewModels
{
    public class RequesterClarificationViewModel
    {
        public int PendingCount { get; set; }
        public int AnsweredCount { get; set; }
        public List<ClarificationViewModel> PendingClarifications { get; set; } = new();
        public List<ClarificationViewModel> AnsweredClarifications { get; set; } = new();
    }

}
