using System.Collections.Generic;
using System.Threading.Tasks;
using IdentityServer4.EntityFramework.Entities;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;

namespace Mega.Has.Modules.UAS.Services
{
    public interface IClientService
    {
        Task<IEnumerable<Client>> GetClients();

        Task SaveClient(ClientInputViewModel model, IdentityServer4.Models.Client client);

        Task<Client> GetClientByClientId(string clientId);

        Task<Client> GetClientById(string id);

        Task Delete(string clientId);
    }
}