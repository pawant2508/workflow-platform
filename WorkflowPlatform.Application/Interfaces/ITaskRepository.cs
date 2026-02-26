using System;
using System.Collections.Generic;
using System.Text;
using WorkflowPlatform.Domain.Entities;

namespace WorkflowPlatform.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task AddAsync(TaskItem task);
        Task<List<TaskItem>> GetAllAsync();
    }
}
