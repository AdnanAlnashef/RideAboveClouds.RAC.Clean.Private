using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.ProccesPaymentDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.ProccesPaymentValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class ProccesPaymentService : IProccesPaymentService
    {
        private readonly IProccesPaymentRepository _proccesPaymentRepository;
        private readonly IMapper _mapper;

        public ProccesPaymentService(IProccesPaymentRepository proccesPaymentRepository, IMapper mapper)
        {
            _proccesPaymentRepository = proccesPaymentRepository;
            _mapper = mapper;
        }

        public async Task<int> AddProccesPaymentAsync(CreateProccesPaymentDto procDto)
        {
            var procDtoValidator = new CreateProccesPaymentDtoValidator();
            var validationResult = await procDtoValidator.ValidateAsync(procDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var procDomain = _mapper.Map<ProccesPayment>(procDto);

            procDomain.Status = true;

            int id = await _proccesPaymentRepository.CreateAsync(procDomain);

            return id;
        }

        public async Task<List<ProccesPaymentDto>> GetAllProccessPaymentsAsync()
        {
            var procsDomain = await _proccesPaymentRepository.GetAllProccesPaymentsWithDetailsAsync();

            var procsDto = _mapper.Map<List<ProccesPaymentDto>>(procsDomain);

            return procsDto;
        }

        public async Task<ProccesPaymentDto> GetProccesPaymentByIdAsync(int procId)
        {
            var procDomain = await _proccesPaymentRepository.GetProccesPaymentByIdWithDetailsAsync(procId);

            var procDto = _mapper.Map<ProccesPaymentDto>(procDomain);

            return procDto;
        }
    }
}
