using System.Collections.Generic;
using Bps.Api.Domain.Entities;

namespace Bps.Api.Application.Tasks
{
    public interface ITaskRepository
    {
        IEnumerable<TaskItem> GetAll();
        TaskItem Get(int id);
        TaskItem Create(TaskInput input);
        bool Update(int id, TaskInput input);
        bool Delete(int id);
    }
}
