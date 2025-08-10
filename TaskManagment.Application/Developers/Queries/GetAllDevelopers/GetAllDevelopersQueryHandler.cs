using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Application.Developers.Queries.GetAllDevelopers
{
    public class GetAllDevelopersQueryHandler : IRequestHandler<GetAllDevelopersQuery, List<GetAllDevelopersDto>>
    {
        private readonly IMapper _mapper;
        private readonly IDeveloperRepository _developerRepository;
        private readonly ILogger<GetAllDevelopersQueryHandler> _logger;

        public GetAllDevelopersQueryHandler(IDeveloperRepository developerRepository, IMapper mapper, ILogger<GetAllDevelopersQueryHandler> logger)
        {
            _developerRepository = developerRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<List<GetAllDevelopersDto>> Handle(GetAllDevelopersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var developers = await _developerRepository.GetAllDevelopersAsync();

                var data = developers.Select(developers => new GetAllDevelopersDto
                {
                    Id = developers.Id,
                    FirstName = developers.FirstName,
                    LastName = developers.LastName,
                    UserName = developers.UserName,
                    Password = developers.Password,
                    Email = developers.Email,
                    State = developers.Address.State,
                    Street = developers.Address.Street,
                    Country = developers.Address.Country,
                    City = developers.Address.City,
                    ZipCode= developers.Address.ZipCode
                }).ToList();

                return data;
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "An error occurred while getting all developers");
                throw;
            }
        }
    }
}
