using Magic.Application.Service.FinancesAllocation.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.FinancesAllocation
{
    public interface IFinancesIncomeExpenditureService
    {
        Task<dynamic> getFinancesIncomeExpenditure([FromQuery] getFinancesIncomeExpenditureInput input);
        Task<IActionResult> ExportIncomeExpenditure([FromQuery] getFinancesIncomeExpenditureInput input);
        Task ImportIncomeExpenditure(IFormFile file);
        Task<dynamic> IncomeExpenditureStatement([FromQuery] IncomeExpenditureStatementInput input);
        Task<dynamic> StatementDetails([FromQuery] StatementDetailsInput input);
        Task<IActionResult> ExportIncomeExpenditure([FromQuery] IncomeExpenditureStatementInput input);
        Task<dynamic> DeleteInExpRecords([FromQuery] DeleteInExpRecordsInput input);
        Task<IActionResult> ExportDeleteIncomeExpenditure([FromQuery] IncomeExpenditureStatementInput input);
        Task<dynamic> StatementPrint(StatementPrintInput input);
    }
}
