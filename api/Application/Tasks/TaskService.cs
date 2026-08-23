using System.Collections.Generic;
using Bps.Api.Domain.Entities;

namespace Bps.Api.Application.Tasks
{
    public class TaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<TaskItem> GetAll()
        {
            return _repository.GetAll();
        }

        public TaskItem Get(int id)
        {
            return _repository.Get(id);
        }

        public TaskItem Create(TaskInput input)
        {
            return _repository.Create(input);
        }

        public TaskItem Update(int id, TaskInput input)
        {
            return _repository.Update(id, input) ? _repository.Get(id) : null;
        }

        public bool Delete(int id)
        {
            return _repository.Delete(id);
        }
    }
}
