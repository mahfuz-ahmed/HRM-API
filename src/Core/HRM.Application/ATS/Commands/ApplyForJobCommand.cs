using ErrorOr;
using HRM.Domain.Models.Entity.ATSModule;
using MediatR;
using HRM.Application.IRepository.ATS;

namespace HRM.Application.ATS.Commands
{
    public record ApplyForJobCommand(Candidate Candidate) : IRequest<ErrorOr<Candidate>>;

    public class ApplyForJobCommandHandler : IRequestHandler<ApplyForJobCommand, ErrorOr<Candidate>>
    {
        private readonly ICandidateRepository _repository;

        public ApplyForJobCommandHandler(ICandidateRepository repository)
        {
            _repository = repository;
        }

        public async Task<ErrorOr<Candidate>> Handle(ApplyForJobCommand request, CancellationToken cancellationToken)
        {
            request.Candidate.Status = CandidateStatus.Applied;
            await _repository.AddAsync(request.Candidate);
            return request.Candidate;
        }
    }
}

