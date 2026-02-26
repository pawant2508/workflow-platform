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

        public IUserRepository Users { get; }

        public UnitOfWork(
            AppDbContext context,
            ITaskRepository taskRepository,
            IUserRepository userRepository)
        {
            _context = context;
            Tasks = taskRepository;
            Users = userRepository;
        }

        public Task<int> SaveChangesAsync()
            => _context.SaveChangesAsync();
    }
}