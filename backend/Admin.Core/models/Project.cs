using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.models
{
    public class Project
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTimeOffset StartDate { get; set; }

        public DateTimeOffset? EndDate { get; set; }

        public byte Status { get; set; }
      
        public int CreatedByUserId { get; set; }

        public User CreatedBy { get; set; }

        public ICollection<Task> Tasks { get; set; }
            = new List<Task>();

        public ICollection<ProjectMember> Members { get; set; }
      = new List<ProjectMember>();

    }
}
