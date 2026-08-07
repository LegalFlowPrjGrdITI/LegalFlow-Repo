using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Laywer.query.GetAllLawyers
{
    public class GetAllLawyersResponse
    {
        public Guid Id { get; set; }

        public string FullName { get; set; }


        public string Address { get; set; }

        public int ExperinceYears { get; set; }

        public string PhoneNumber { get; set; }

        public string Bio { get; set; }
        public decimal Rate { get; set; }

        public bool Avilability { get; set; }




        public List<string> Specialties { get; set; } = new();
    }
}
