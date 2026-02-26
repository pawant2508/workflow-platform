using System;
using System.Collections.Generic;
using System.Text;
using WorkflowPlatform.Domain.Enums;
using TaskStatus = WorkflowPlatform.Domain.Enums.TaskStatus;

namespace WorkflowPlatform.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public TaskStatus Status { get; private set; }
        public TaskPriority Priority { get; private set; }
        public DateTime DueDate { get; private set; }

        public Guid AssignedToId { get; private set; }
        public Guid CreatedById { get; private set; }

        public TaskItem(string title, string description, TaskPriority priority, DateTime dueDate)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            Priority = priority;
            DueDate = dueDate;
            Status = TaskStatus.Pending;
        }

        public void MarkInProgress() => Status = TaskStatus.InProgress;
        public void MarkCompleted() => Status = TaskStatus.Completed;
    }
}
