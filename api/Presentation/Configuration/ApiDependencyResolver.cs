using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Dependencies;
using Bps.Api.Application.Tasks;
using Bps.Api.Infrastructure.Persistence;
using Bps.Api.Presentation.Controllers;

namespace Bps.Api.Presentation.Configuration
{
    public sealed class ApiDependencyResolver : IDependencyResolver
    {
        private readonly TaskService _taskService;

        public ApiDependencyResolver()
            : this(new TaskService(new TaskRepository()))
        {
        }

        public ApiDependencyResolver(TaskService taskService)
        {
            _taskService = taskService;
        }

        public IDependencyScope BeginScope()
        {
            return this;
        }

        public object GetService(Type serviceType)
        {
            if (serviceType == typeof(TaskService)) return _taskService;
            if (serviceType == typeof(TasksController)) return new TasksController(_taskService);
            if (serviceType == typeof(HealthController)) return new HealthController();
            return null;
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            return GetService(serviceType) == null
                ? Enumerable.Empty<object>()
                : new[] { GetService(serviceType) };
        }

        public void Dispose()
        {
        }
    }
}
