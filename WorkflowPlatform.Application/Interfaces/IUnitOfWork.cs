using System;
using System.Collections.Generic;
using System.Text;

namespace WorkflowPlatform.Application.Interfaces
{
    public interface IUnitOfWork
    {
        ITaskRepository Tasks { get; }
        IUserRepository Users { get; }
        Task<int> SaveChangesAsync();
    }
}
