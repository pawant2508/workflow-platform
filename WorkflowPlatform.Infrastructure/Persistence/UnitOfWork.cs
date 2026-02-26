using System;
using System.Collections.Generic;
using System.Text;
using WorkflowPlatform.Application.Interfaces;

namespace WorkflowPlatform.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public ITaskRepository Tasks { get; }

        public UnitOfWork(AppDbContext context, ITaskRepository taskRepository)
        {
            _context = context;
            Tasks = taskRepository;
        }

        public Task<int> SaveChangesAsync()
            => _context.SaveChangesAsync();
    }
}