using Capital_Item_Justification.Data;
using Capital_Item_Justification.Models;
using Capital_Item_Justification.ViewModels;

namespace Capital_Item_Justification.Services.Interfaces
{
    public interface IWorkflowService
    {
        Task<bool> SubmitCIJAsync(CIJMainViewModel model);
        Task<List<MyApprovalViewModel>> GetMyApprovalAsync(ApplicationUser user, List<string> roleIds);
        Task<ApprovalDetailViewModel?> GetApprovalDetailAsync(int approvalId, int cijId);
        Task<bool?> ApproveRequestAsync(ApproveRejectViewModel vm);
        Task<List<RequestTrackingViewModel>> TrackRequsterRequestAsync(string userId, int? cijId, int? statusId);
        Task<ApprovalRequestDetailsViewModel?> GetRequestDetailsAsync(int approvalId, int cijId);
        Task<List<RoleViewModel>> GetRoleToSendQueryAsync(int approvalId, int cijId);
        Task<List<UpcomingRequestsViewModel>> GetOtherRoleRequestsAsync();
        Task<List<UpcomingRequestsViewModel>> GetHODAndPDTrackRequestsAsync(string userId, string workingRoleName, int? workingDepartmentId, int? workingLocationId);
    }
}
