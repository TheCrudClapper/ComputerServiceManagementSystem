using Microsoft.EntityFrameworkCore;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.BusinessObjects;

namespace ComputerRepairService.Application.Services
{
    public class RaportService : BusinessService
    {
        public RaportService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool IsAll { get; set; }

        public RaportDto GetRaportDto()
        {

            IQueryable<RepairJob> repairJobs = Read<RepairJob>().Where(item => item.IsActive);
            IQueryable<Invoice> invoices = Read<Invoice>().Where(item => item.IsActive);
            IQueryable<Feedback> feedback = Read<Feedback>().Where(item => item.IsActive);
            IQueryable<PartOrder> partOrders = Read<PartOrder>().Where(item => item.IsActive);
            IQueryable<Employee> employee = Read<Employee>().Where(item => item.IsActive);
            IQueryable<Customer> customers = Read<Customer>().Where(item => item.IsActive);
            IQueryable<Schedule> schedules = Read<Schedule>().Where(item => item.IsActive);
            if (!IsAll)
            {
                if (DateFrom != null)
                {
                    repairJobs = repairJobs.Where(item => item.DateCreated >= DateFrom);
                    invoices = invoices.Where(item => item.DateCreated >= DateFrom);
                    feedback = feedback.Where(item => item.DateCreated >= DateFrom);
                    partOrders = partOrders.Where(item => item.DateCreated >= DateFrom);
                    employee = employee.Where(item => item.DateCreated >= DateFrom);
                    customers = customers.Where(item => item.DateCreated >= DateFrom);
                    schedules = schedules.Where(item => item.DateCreated >= DateFrom);
                }

                if (DateTo != null)
                {
                    var endOfDay = DateTo.Value.Date.AddDays(1).AddTicks(-1);
                    repairJobs = repairJobs.Where(item => item.DateCreated <= endOfDay);
                    invoices = invoices.Where(item => item.DateCreated <= endOfDay);
                    feedback = feedback.Where(item => item.DateCreated <= endOfDay);
                    partOrders = partOrders.Where(item => item.DateCreated <= endOfDay);
                    employee = employee.Where(item => item.DateCreated <= endOfDay);
                    customers = customers.Where(item => item.DateCreated <= endOfDay);
                    schedules = schedules.Where(item => item.DateCreated <= endOfDay);
                }
            }

            var finishedRepairs = repairJobs.Count(item => item.JobStatusNavigation.StatusName == "Finished");

            return new RaportDto
            {
                TotalCustomers = customers.Count(),
                TotalEmployees = employee.Count(),
                TotalInvoices = invoices.Count(),
                ActiveRepairs = repairJobs.Count() - finishedRepairs,
                TotalOrderedParts = partOrders.Sum(item => item.QuantityOrdered),
                AverageInvoiceValue = invoices.Any() ? invoices.Average(item => item.TotalCost) : 0,
                TotalInvoiceValue = invoices.Sum(item => item.TotalCost),
                TotalPaidInvoices = invoices.Count(item => item.PaymentStatus == "Completed"),
                AverageRating = feedback.Any() ? feedback.Average(item => item.Rating) : 0,
                TotalScheduledJobs = schedules.Count(),
            };
        }
    }
}
