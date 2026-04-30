using HRM.Domain.Models.Entity.CompanyModule;
using MediatR;
namespace HRM.Application
{
    public class HolidaysGetDataQueryHandler : IRequestHandler<HolidaysGetDataQuery, Holidays>
    {
        public readonly IHolidaysRepository _holidaysRepository;

        public HolidaysGetDataQueryHandler(IHolidaysRepository holidaysRepository)
        {
            _holidaysRepository = holidaysRepository;
        }
        public async Task<Holidays> Handle(HolidaysGetDataQuery query, CancellationToken cancellationToken)
        {
            return await _holidaysRepository.HolidaysGetDataAsync(query.Id);
        }
    }

    public class HolidaysGetAllDataQueryHandler : IRequestHandler<HolidaysGetAllDataQuery, IEnumerable<Holidays>>
    {
        public readonly IHolidaysRepository _holidaysRepository;

        public HolidaysGetAllDataQueryHandler(IHolidaysRepository holidaysRepository)
        {
            _holidaysRepository = holidaysRepository;
        }

        public async Task<IEnumerable<Holidays>> Handle(HolidaysGetAllDataQuery query, CancellationToken cancellationToken)
        {
            return await _holidaysRepository.HolidaysGetAllDataAsync();
        }
    }
}


