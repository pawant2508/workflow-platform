using System;
using System.Collections.Generic;
using System.Text;
using WorkflowPlatform.Domain.Entities;

namespace WorkflowPlatform.Application.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<User?> GetByEmailAsync(string email);
    }
}