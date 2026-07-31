using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models
{
    public class LawyerSpecialization:BaseEntity
    {

        public Guid LawyerId { get; set; }

        public Lawyer Lawyer { get; set; }


        public Guid SpecializationId { get; set; }

        public Specialization Specialization { get; set; }

    }
}
