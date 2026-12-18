using Magic.Application.Service.FinancesAllocation.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.FinancesAllocation
{
    public interface IFinancialDetailsService
    {
        Task AddFinancialDetails(AddFinancialDetailsInput input);
        Task DeleteFinancialDetails(DeleteFinancialDetailsInput input);
        Task<dynamic> GetFinancialDetails([FromQuery] GetFinancialDetailsInput input);
        Task<dynamic> FinancialSummary(FinancialSummaryInput input);
        Task<dynamic> GetClassFinances(GetClassFinancesInput input);
        Task<dynamic> AmountOwingList(AmountOwingListInput input);
        Task Reconciliation(ReconciliationInput input);
        Task SupplementaryPayment(SupplementaryPaymentInput input);
        Task<dynamic> CountReconciliation(CountReconciliationInput input);
    }
}
