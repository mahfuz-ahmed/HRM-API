using ErrorOr;
using HRM.Domain.Models.Entity.ATSModule;
using MediatR;
using HRM.Application.IRepository.ATS;

namespace HRM.Application.ATS.Commands
{
    public record CreateJobPostingCommand(JobPosting JobPosting) : IRequest<ErrorOr<JobPosting>>;

    public class CreateJobPostingCommandHandler : IRequestHandler<CreateJobPostingCommand, ErrorOr<JobPosting>>
    {
        private readonly IJobPostingRepository _repository;

        public CreateJobPostingCommandHandler(IJobPostingRepository repository)
        {
            _repository = repository;
        }

        public async Task<ErrorOr<JobPosting>> Handle(CreateJobPostingCommand request, CancellationToken cancellationToken)
        {
            await _repository.AddAsync(request.JobPosting);
            return request.JobPosting;
        }
    }
}

