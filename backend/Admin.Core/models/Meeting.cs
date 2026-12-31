using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.models
{
    public  class Meeting
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTimeOffset AppointmentDate { get; set; }

        public bool IsCompeleted { get; set; }
        public ICollection<UserMeetings> UserMeetings { get; set; } = new HashSet<UserMeetings>();
    }
}
