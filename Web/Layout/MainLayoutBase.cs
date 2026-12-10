using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Web.Manager;

namespace Web.Layout
{
    public class MainLayoutBase : LayoutComponentBase
    {
        [Inject]
        private NavigationManager _navigationManager { get; set; }

        [Inject]
        private IAuthManager _authManager { get; set; }

        protected ErrorBoundary? PageErrorBoundary { get; set; }

        protected override void OnParametersSet()
        {
            // Body changes on navigation: leave the error state so the next page can render.
            PageErrorBoundary?.Recover();
        }

        public void ReloadPage()
        {
            _navigationManager.Refresh(forceReload: true);
        }

        public async Task Logout()
        {
            await _authManager.RemoveLocalUser();
            _navigationManager.Refresh();
        }

        public async Task NavigateToLogin()
        {
            _navigationManager.NavigateTo("./login");
        }

        public void NavigateToDepartment()
        {
            _navigationManager.NavigateTo("./department");
        }
    }
}
