using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Threading.Tasks;
using Management.Data.Model;

namespace Management.Data.Manager
{
    public interface IActiveDirectoryManager
    {
        Task<List<User>> LoadCreatedAfter(TimeSpan timeSpan);

        Task<List<User>> LoadUpdatedAfter(TimeSpan timeSpan);
    }
}