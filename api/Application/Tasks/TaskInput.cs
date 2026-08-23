using System.ComponentModel.DataAnnotations;

namespace Bps.Api.Application.Tasks
{
    public class TaskInput
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }
        public bool IsComplete { get; set; }
    }
}
