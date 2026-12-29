using Microsoft.EntityFrameworkCore;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.BusinessObjects;
using ComputerRepairService.Application.Dtos;
using System.Collections.ObjectModel;

namespace ComputerRepairService.Application.Services
{
    public class DashboardService : BusinessService
    {
        public DashboardService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        public ObservableCollection<CardModel> GetCards()
        {
            //generation of card contents
            return new ObservableCollection<CardModel>()
            {
                new CardModel { Description = "Total Amount of Schedules", Value = GetActiveSchedules().ToString(), Title = "Schedules" },
                new CardModel { Description = "Total Completed Repairs", Value = GetCompletedJobs().ToString(), Title = "Completed Jobs" },
                new CardModel { Description = "Total Amount of Customers", Value = GetActiveCustomers().ToString(), Title = "Customers" },
                new CardModel { Description = "Total Amount of Employees", Value = GetActiveEmployees().ToString(), Title = "Employees" },
                new CardModel { Description = "Total Amount of Suppliers", Value = GetActiveSuppliers().ToString(), Title = "Suppliers" },
                new CardModel { Description = "Admitted, Pending Repairs etc.", Value = GetRepairsToComplete().ToString(), Title = "Repairs To Complete" },
            };
        }
        public int GetActiveSchedules()
        {
            return Read<Schedule>().Count(item => item.IsActive);
        }
        public int GetCompletedJobs()
        {
            return Read<RepairJob>().Count(item => item.JobStatusNavigation.StatusName == "Finished");
        }
        public int GetActiveCustomers()
        {
            return Set<Customer>().Where(item => item.IsActive).Count();
        }
        public int GetActiveEmployees()
        {
            return Set<Employee>().Where(item => item.IsActive).Count();
        }
        public int GetActiveSuppliers()
        {
            return Set<Supplier>().Where(item => item.IsActive).Count();
        }
        public int GetRepairsToComplete()
        {
            //list to hold valid statuses to return
            List<string> validStatuses = new List<string>()
            {
                "Admitted",
                "Part Complementation",
                "Pending"
            };
            //return statuses defined in array
            return Set<RepairJob>()
                .Where(item => item.IsActive && validStatuses.Contains(item.JobStatusNavigation.StatusName)).Count();
        }
        public List<ChartDto> GetRepairsInTime()
        {
            var dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
            var dateFrom = DateTime.Today.AddMonths(-6);

            return Read<Schedule>()
                .Where(item => item.IsActive && item.EndDate >= dateFrom && item.EndDate <= dateTo)
                .AsEnumerable()
                .GroupBy(item => item.EndDate!.Value.ToString("yyyy-MM"))
                .Select(group => new ChartDto
                {
                    Label = group.Key,
                    Value = group.Count()
                })
                .OrderBy(item => item.Label)
                .ToList();
        }

        /// <summary>Average feedback rating per month over the last 6 months.</summary>
        public List<ChartDto> GetAvgFeedbackValueInTime()
        {
            var dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
            var dateFrom = DateTime.Today.AddMonths(-6);

            return Read<Feedback>()
                .Where(item => item.IsActive && item.DateCreated >= dateFrom && item.DateCreated <= dateTo)
                .GroupBy(item => new { item.DateCreated.Year, item.DateCreated.Month })
                .Select(group => new
                {
                    group.Key.Year,
                    group.Key.Month,
                    Average = Math.Round(group.Average(feedback => feedback.Rating), 2)
                })
                .AsEnumerable()
                .Select(item => new ChartDto
                {
                    Label = $"{item.Year:D4}-{item.Month:D2}",
                    Value = item.Average
                })
                .OrderBy(item => item.Label)
                .ToList();
        }

        /// <summary>Total invoice value per month over the last 6 months.</summary>
        public List<ChartDto> GetInvoiceValuesInTime()
        {
            var dateTo = DateTime.Today.AddDays(1).AddTicks(-1);
            var dateFrom = DateTime.Today.AddMonths(-6);

            return Read<Invoice>()
                .Where(item => item.IsActive && item.DateCreated >= dateFrom && item.DateCreated <= dateTo)
                .GroupBy(item => new { item.DateCreated.Year, item.DateCreated.Month })
                .Select(group => new
                {
                    group.Key.Year,
                    group.Key.Month,
                    Total = group.Sum(invoice => invoice.TotalCost)
                })
                .AsEnumerable()
                .Select(item => new ChartDto
                {
                    Label = $"{item.Year:D4}-{item.Month:D2}",
                    Value = (double)item.Total
                })
                .OrderBy(item => item.Label)
                .ToList();
        }
    }
}

