using LegalFlow.Core.Features.Lawyers.Queries.GetLawyerSummaries;
using LegalFlow.Entities.Models;
using LegalFlow.Infrastructure.Filters.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Lawyers.Specifications;


  public class FilterStatus {

    public LegalFlow.Entities.Enums.CaseStatus? Status { get; set; }
    public String? Search { get; set; }

}


public class CaseStatusSearchSpecification : BaseSpecification<Case>
    {
        public CaseStatusSearchSpecification(FilterStatus filter)
        {
            //AddCriteria(caseData =>
            //    
            //    (!filter.Status.HasValue ||
            //        caseData.Status==filter.Status) 
            //);


        AddCriteria(c =>
          (!filter.Status.HasValue || c.Status == filter.Status)

          &&

          (string.IsNullOrWhiteSpace(filter.Search)
              || c.Number.Contains(filter.Search)
              || c.Title.Contains(filter.Search)
              || (c.Description != null && c.Description.Contains(filter.Search))
              || c.Type.Contains(filter.Search)
              || (c.RiskLevel != null && c.RiskLevel.Contains(filter.Search))
              //|| (c.ClientName != null && c.ClientName.Contains(filter.Search))
              || (c.Notes != null && c.Notes.Contains(filter.Search))
          )
      );


    }
    }

