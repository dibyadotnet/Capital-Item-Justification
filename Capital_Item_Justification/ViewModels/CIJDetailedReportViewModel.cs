namespace Capital_Item_Justification.ViewModels
{
    public class CIJDetailedReportViewModel
    {
        public int CIJId { get; set; }
        public string? CIJNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string? RequesterName {  get; set; }
        public int? ProjectId { get; set; }
        public int RequestDepartmentId { get; set; }

        public int DepartmentId { get;set; }
        public string? DepartmentName { get; set; }
        public int LocationId { get; set; }
        public string? LocationName { get; set; }
        public string? BudgetAvailable { get; set; }
        public decimal? BudgetAmount { get; set; }
        public decimal? TotalEquipmentCost { get; set; }
        public decimal? ProjectCost { get; set; }
        public decimal? SCEHCost { get; set; }
        public string? BeneficiaryDepartment { get; set; }
        public string? BeneficiaryLocation { get; set; }
        public string? WaitingPeriod { get; set; }
        public int RequestStatusId { get; set; }
        public int? WorkflowId { get; set; }
        public string? RequesterUserName { get; set; }
        public int? EquipmentId { get; set; }
        public string? EquipmentName { get; set; }
        public string? Make { get; set; }
        public string? Model { get; set; }
        public decimal? EquipmentCost { get; set; }
        public long? WorkflowApprovalHistoryId { get; set; }
        public long? TransactionId { get; set; }
        public int? StepId { get; set; }
        public string? ApproverUserId { get; set; }
        public string? ApproverName { get; set; }
        public string? ApproverRole { get; set; }
        public int? ApproverRoleId { get; set; }
        public int? ApproverDepartmentId { get; set; }
        public string? ApproverDepartment { get; set; }
        public int? ApproverLocationId { get; set; }
        public string? ApproverLocation { get; set; }
        public int? FromStatusId { get; set; }
        public int? ToStatusId { get; set; }
        public int? ApprovalStatusId { get; set; }
        public bool? ApprovalAction { get; set; }
        public string? ApproverRemarks { get; set; }
        public DateTime? ApprovalActionDate { get; set; }
        public DateTime? ApprovalCreatedDate { get; set; }
    }
}
