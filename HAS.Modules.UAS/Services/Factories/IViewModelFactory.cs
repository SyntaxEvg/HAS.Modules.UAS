using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using HAS.Modules.UAS.ViewModels;
using Mega.Has.Modules.UAS.ViewModels;

namespace HAS.Modules.UAS.Services.Factories
{
    public interface IViewModelFactory
    {
        Task<LoggedOutViewModel> BuildLoggedOutViewModelAsync(string logoutId);

        Task<(string error, LoginViewModel viewModel)> BuildLoginViewModelAsync(
            string returnUrl,
            string environmentId,
            bool hideModuleName = false);

        Task<LostPasswordViewModel> BuildLostPasswordViewModel();

        Task<MappingViewModel> BuildMappingViewModelAsync(
            string environmentId,
            string userName,
            string returnUrl,
            string provider,
            string claimForRoles,
            IEnumerable<Claim> claims);
    }
}