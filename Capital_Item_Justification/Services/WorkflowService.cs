using Capital_Item_Justification.Models;
using Capital_Item_Justification.Repository.Interfaces;
using Capital_Item_Justification.Services.Interfaces;
using Capital_Item_Justification.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Capital_Item_Justification.Services
{
    public class WorkflowService : IWorkflowService
    {
        private readonly IWorkflowRepository _repository;
        public WorkflowService(IWorkflowRepository repository)
        {
            _repository = repository;
        }
        public async Task<bool> SubmitCIJAsync(CIJMainViewModel model)
        {
            return await _repository.SubmitCIJAsync(model);
        }

        public async Task<List<MyApprovalViewModel>> GetMyApprovalAsync(ApplicationUser user, List<string> roleIds)
        {
            return await _repository.GetMyApprovalAsync(user, roleIds);
        }
        public async Task<ApprovalDetailViewModel?> GetApprovalDetailAsync(int approvalId, int cijId)
        {
            return await _repository.GetApprovalDetailAsync(approvalId, cijId);
        }
        public async Task<bool?> ApproveRequestAsync(ApproveRejectViewModel vm)
        {
            return await _repository.ApproveRequestAsync(vm);
        }
        public async Task<List<RequestTrackingViewModel>> TrackRequsterRequestAsync(string userId, int? cijId, int? statusId)
        {
            return await _repository.TrackRequsterRequestAsync(userId, cijId, statusId);
        }
        public async Task<ApprovalRequestDetailsViewModel?> GetRequestDetailsAsync(int approvalId, int cijId)
        {
            return await _repository.GetRequestDetailsAsync(approvalId, cijId);
        }
        public async Task<List<RoleViewModel>> GetRoleToSendQueryAsync(int approvalId, int cijId)
        {
            return await _repository.GetRoleToSendQueryAsync(approvalId, cijId);
        }
        public async Task<List<UpcomingRequestsViewModel>> GetOtherRoleRequestsAsync()
        {
            return await _repository.GetOtherRoleRequestsAsync();
        }
        public async Task<List<UpcomingRequestsViewModel>> GetHODAndPDTrackRequestsAsync(string userId, string workingRoleName, int? workingDepartmentId, int? workingLocationId)
        {
            return await _repository.GetHODAndPDTrackRequestsAsync(userId, workingRoleName, workingDepartmentId, workingLocationId);
        }

    }
}
