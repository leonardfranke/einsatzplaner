using BlazorBootstrap;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Web.Manager;
using Web.Services;

namespace Web.Views
{
    public class HelperCheckboxBase : ComponentBase
    {
        [CascadingParameter]
        public Modal Modal { get; set; }

        [Parameter]
        public Action ValueChangedCallback { get; set; }

        [Parameter]
        public Models.Event Event{ private get; set; }

        [Parameter]
        public Models.Requirement Helper { get; set; }

        [Parameter]
        public Models.Member Member { private get; set; }

        [Parameter]
        public Models.Role Role { private get; set; }

        public bool IsPreselectedOrAvailable => IsPreselected || IsAvailable;

        public bool IsFill => Helper.FillMembers.Contains(currentUserId);

        public bool IsEntered { get => IsPlayerLocked || IsPreselectedOrAvailable; set { } }

        public bool IsEventInFuture => Event.EventDate.ToUniversalTime() >= DateTime.UtcNow;

        public bool IsMemberPermitted => Role != null && (Role.IsFree || (Member != null && Role.MemberIds?.Contains(Member.Id) == true));

        public bool IsPlayerLocked => Helper.LockedMembers.Contains(currentUserId);

        public Color BackgroundColor {
            get 
            {
                if (IsPlayerLocked)
                    return Color.Error;
                else if (IsPreselected)
                    return Color.Warning;
                else if (IsAvailable)
                    return Color.Success;
                else
                    return Color.Default;
            }}

        public Color UncheckedColor
        {
            get
            {
                if (IsFill)
                    return Color.Warning;
                else
                    return Color.Default;
            }
        }

        [Inject]
        private IAuthManager _authManager { get; set; }

        [Inject]
        private IRequirementService _helperService { get; set; }

        private bool IsPreselected => Helper.PreselectedMembers.Contains(currentUserId);
        private bool IsAvailable => Helper.AvailableMembers.Contains(currentUserId);

        private string currentUserId;

        protected override async Task OnInitializedAsync()
        {
            currentUserId = (await _authManager.GetLocalUser())?.Id;
        }

        protected Task<bool> SetIsAvailable(bool setHelping)
        {
            if(setHelping)
            {
                Helper.AvailableMembers.Add(currentUserId);
            }
            else
            {
                Helper.PreselectedMembers.Remove(currentUserId);
                Helper.AvailableMembers.Remove(currentUserId);
            }
            StateHasChanged();
            return _helperService.SetIsAvailable(Event.DepartmentId, Event.Id, Helper.RoleId, currentUserId, setHelping);
        }

        public Task ChangeHelpingEvent()
        {
            ValueChangedCallback?.Invoke();
            return SetIsAvailable(!IsPreselectedOrAvailable);         
        }
    }
}
