using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;
using Microsoft.EntityFrameworkCore;
namespace ComputerRepairService.Application.Services
{
    public class FeedbackService : BaseService<FeedbackDto, Feedback>
    {
        public FeedbackService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        public DateTime? DateCreatedFrom { get; set; }
        public DateTime? DateCreatedTo { get; set; }
        public override void AddOrUpdateModel(Feedback model)
        {
            if (model.Id == default)
            {
                model.IsActive = true;
                model.DateCreated = DateTime.Now;
                Repository<Feedback>().Add(model);
            }
            else
            {
                UpdateModel(model);
            }

            UnitOfWork.SaveChanges();
        }

        public override void DeleteModel(FeedbackDto model)
        {
            Feedback feedback = Set<Feedback>().First(item => item.Id == model.Id);
            feedback.IsActive = false;
            feedback.DateEdited = DateTime.Now;
            feedback.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override Feedback GetModel(int id)
        {
            return Set<Feedback>().First(item => item.Id == id);
        }

        public override List<FeedbackDto> GetModels()
        {
            IQueryable<Feedback> feedbacks = Set<Feedback>().Include(item => item.Job).ThenInclude(item => item.Customer).Where(item => item.IsActive);
            if (!string.IsNullOrEmpty(SearchInput))
            {
                var search = SearchInput;
                var jobId = int.TryParse(search, out var parsedJobId) ? parsedJobId : (int?)null;
                var rating = double.TryParse(search, out var parsedRating) ? parsedRating : (double?)null;
                switch (SearchProperty)
                {
                    case nameof(Feedback.Job.Id):
                        feedbacks = feedbacks.Where(item => jobId.HasValue && item.JobId == jobId.Value);
                        break;
                    case nameof(Feedback.Rating):
                        feedbacks = feedbacks.Where(item => rating.HasValue && item.Rating == rating.Value);
                        break;
                    case nameof(Feedback.FeedbackText):
                        feedbacks = feedbacks.Where(item => item.FeedbackText != null && item.FeedbackText.Contains(search));
                        break;
                }
            }
            if (DateCreatedFrom != null)
            {
                feedbacks = feedbacks.Where(item => item.DateCreated >= DateCreatedFrom);
            }
            if (DateCreatedTo != null)
            {
                var endOfDay = DateCreatedTo.Value.Date.AddDays(1).AddTicks(-1);
                feedbacks = feedbacks.Where(item => item.DateCreated <= endOfDay);
            }
            IQueryable<FeedbackDto> feedbackDtos = feedbacks.Select(item => new FeedbackDto()
            {
                Id = item.Id,
                JobId = item.JobId,
                Customer = item.Job.Customer.FirstName + " " + item.Job.Customer.Surname,
                IssueDescription = item.Job.IssueDescription,
                FeedbackText = item.FeedbackText,
                Rating = item.Rating,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,

            });
            switch (OrderProperty)
            {
                case nameof(FeedbackDto.Customer):
                    feedbackDtos = OrderAscending ? feedbackDtos.OrderBy(item => item.Customer) : feedbackDtos.OrderByDescending(item => item.Customer);
                    break;
                case nameof(Feedback.Job.Id):
                    feedbackDtos = OrderAscending ? feedbackDtos.OrderBy(item => item.JobId) : feedbackDtos.OrderByDescending(item => item.JobId);
                    break;
                case nameof(Feedback.Rating):
                    feedbackDtos = OrderAscending ? feedbackDtos.OrderBy(item => item.Rating) : feedbackDtos.OrderByDescending(item => item.Rating);
                    break;
                case nameof(Feedback.DateCreated):
                    feedbackDtos = OrderAscending ? feedbackDtos.OrderBy(item => item.DateCreated) : feedbackDtos.OrderByDescending(item => item.DateCreated);
                    break;
            }
            return feedbackDtos.ToList();
        }

        public override Feedback CreateModel()
        {
            return new Feedback()
            {
                IsActive = true,
                DateCreated = DateTime.Now,
            };
        }

        public override void UpdateModel(Feedback model)
        {
            model.DateEdited = DateTime.Now;
            Repository<Feedback>().Update(model);
            UnitOfWork.SaveChanges();
        }

        public override List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Feedback.Job.Id),
                    DisplayName = "Job ID"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Feedback.Rating),
                    DisplayName = "Rating"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Feedback.FeedbackText),
                    DisplayName = "Feedback Text"
                }
            };
        }

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>
            {
                new SearchComboBoxDto()
                {
                    //this one is get from dto
                    DisplayName = "Customer",
                    PropertyTitle = nameof(FeedbackDto.Customer),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Job ID",
                    PropertyTitle = nameof(Feedback.Job.Id),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Rating",
                    PropertyTitle = nameof(Feedback.Rating),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Date Created",
                    PropertyTitle = nameof(Feedback.DateCreated),
                },

            };
        }
    }
}
