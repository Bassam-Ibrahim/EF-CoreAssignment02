using System;
using System.Collections.Generic;
using System.Text;

namespace EF_CoreAssignment02.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }

        public string Bio { get; set; }

        public string Website { get; set; }

        public string Logo { get; set; }

        public int OrganizerId { get; set; }

        public Organizer Organizer { get; set; }
    }
}
