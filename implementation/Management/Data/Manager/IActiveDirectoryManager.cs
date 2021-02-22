using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Threading.Tasks;
using Management.Data.Model;

namespace Management.Data.Manager
{
    public interface IActiveDirectoryManager
    {
        Task<UserPrincipal> Load(string userName);
        Task<List<UserPrincipal>> Find(string keyword);
    }
}