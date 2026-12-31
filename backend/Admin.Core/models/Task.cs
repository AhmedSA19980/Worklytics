using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.models
{
    public  class Task
    {

      
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public int CreatedByUserId { get; set; }

        // Optional project
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public byte Status {  get; set; } 

        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset CompletedAt { get; set; }

       
        
       public ICollection<string> Departments { get; set; } = new HashSet<string>();


        public ICollection<TaskAssignment> Assignments { get; set; } = new HashSet<TaskAssignment>();
        public TaskAssignment UserTask { get; set; }

    }
}
