using System.ComponentModel.Design;
using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.SponsoringCompanyDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.SponsoringCompanyValidation;

namespace RideAboveClouds.RAC.Application.Services
{
    public class SponsoringCompanyService : ISponsoringCompanyService
    {
        private readonly ISponsoringCompanyRepository _sponsoringCompanyRepository;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IIdentityServiceIdentity _identityServiceIdentity;

        public SponsoringCompanyService(ISponsoringCompanyRepository sponsoringCompanyRepository, IMapper mapper
            , IUserRepository userRepository, IUserServiceIdentity userServiceIdentity
            , IIdentityServiceIdentity identityServiceIdentity)
        {
            _sponsoringCompanyRepository = sponsoringCompanyRepository;
            _mapper = mapper;
            _userRepository = userRepository;
            _userServiceIdentity = userServiceIdentity;
            _identityServiceIdentity = identityServiceIdentity;
        }

        public async Task AcceptAccountAsync(int companyId, bool isActive)
        {
            var company = await _sponsoringCompanyRepository.GetCompanyWithDetailsByIdAsync(companyId);

            if (company is null)
                throw new NotFoundException("This Company was not found.", companyId);

            await _identityServiceIdentity.ChangeIsActiveForUser(company.CompanyActor.ApplicationUserId, isActive);
        }

        public async Task DeleteCompanyAsync(int companyId)
        {
            var company = await _sponsoringCompanyRepository.GetCompanyWithDetailsByIdAsync(companyId);

            if (company is null)
                throw new NotFoundException("This Company was not found.", companyId);

            await _sponsoringCompanyRepository.DeleteAsync(company);
            await _userServiceIdentity.DeleteUserAsync(company.CompanyActor.ApplicationUserId);
            await _userRepository.DeleteAsync(company.CompanyActor);
        }

        public async Task<List<SponsoringCompanyDto>> GetAllCompaniesAsync()
        {
            var companies = await _sponsoringCompanyRepository.GetAllCompaniesWithDetailsAsync();

            var companiesDto = _mapper.Map<List<SponsoringCompanyDto>>(companies);

            foreach (var com in companiesDto)
            {
                int id = com.CompanyActor.Id;
                int ex = com.CompanyActor.ExperianceYears;
                string appId = com.CompanyActor.ApplicationUserId;
                com.CompanyActor = await _userServiceIdentity.GetUserByIdAsync(com.CompanyActor.ApplicationUserId);
                com.CompanyActor.Id = id;
                com.CompanyActor.ApplicationUserId = appId;
                com.CompanyActor.ExperianceYears = ex;
            }

            return companiesDto;
        }

        public async Task<SponsoringCompanyDto> GetCompanyByApplicationUserId(string applicationUserId)
        {
            var company = await _sponsoringCompanyRepository.GetCompanyByApplicationUserIdAsync(applicationUserId);

            if (company is null)
                throw new NotFoundException("This Company was not found.", applicationUserId);

            var companyDto = _mapper.Map<SponsoringCompanyDto>(company);

            companyDto.CompanyActor = await _userServiceIdentity.GetUserByIdAsync(applicationUserId);
            companyDto.CompanyActor.Id = company.Id;
            companyDto.CompanyActor.ApplicationUserId = applicationUserId;
            companyDto.CompanyActor.ExperianceYears = company.CompanyActor.ExperianceYears;

            return companyDto;
        }

        public async Task<SponsoringCompanyDto> GetCompanyByIdAsync(int companyId)
        {
            var company = await _sponsoringCompanyRepository.GetCompanyWithDetailsByIdAsync(companyId);

            if (company is null)
                throw new NotFoundException("This Company was not found.", companyId);

            var companyDto = _mapper.Map<SponsoringCompanyDto>(company);

            companyDto.CompanyActor = await _userServiceIdentity.GetUserByIdAsync(companyDto.CompanyActor.ApplicationUserId);

            return companyDto;
        }

        public async Task<SponsoringCompanyDto> GetCompanyByUserIdAsync(int userId)
        {
            var company = await _sponsoringCompanyRepository.GetCompanyWithDetailsByUserIdAsync(userId);

            if (company is null)
                throw new NotFoundException("This Company was not found.", userId);

            var companyDto = _mapper.Map<SponsoringCompanyDto>(company);

            companyDto.CompanyActor = await _userServiceIdentity.GetUserByIdAsync(company.CompanyActor.ApplicationUserId);
            companyDto.CompanyActor.Id = company.Id;
            companyDto.CompanyActor.ApplicationUserId = company.CompanyActor.ApplicationUserId;
            companyDto.CompanyActor.ExperianceYears = company.CompanyActor.ExperianceYears;

            return companyDto;
        }

        public async Task UpdateCompanyAsync(UpdateSponsoringCompanyDto companyDto)
        {
            var companyValidator = new UpdateSponsoringCompanyDtoValidator(_sponsoringCompanyRepository);
            var validationResult = await companyValidator.ValidateAsync(companyDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var company = await _sponsoringCompanyRepository.GetCompanyWithDetailsByIdAsync(companyDto.Id);
            var user = await _userServiceIdentity.GetUserByIdAsync(company.CompanyActor.ApplicationUserId);

            if (companyDto.CompanyActor.PhotoUrl is null)
                companyDto.CompanyActor.PhotoUrl = user.PhotoUrl; 

            if (string.IsNullOrWhiteSpace(companyDto.CompanyActor.Password))
                companyDto.CompanyActor.Password = user.Password;

            company.CompanyName = companyDto.CompanyName;
            company.Address = companyDto.Address;
            company.EmailOfficial = companyDto.EmailOfficial;
            company.OfficialNumber = companyDto.OfficialNumber;
            company.TaxNumber = companyDto.TaxNumber;
            company.CommercialRegistrationNumber = companyDto.CommercialRegistrationNumber;

            user.FirstName = companyDto.CompanyActor.FirstName;
            user.LastName = companyDto.CompanyActor.LastName;
            user.DisplayName = companyDto.CompanyActor.DisplayName;
            user.Email = companyDto.CompanyActor.Email;
            user.UserName = companyDto.CompanyActor.UserName;
            user.PhoneNumber = companyDto.CompanyActor.PhoneNumber;
            user.NationalId = companyDto.CompanyActor.NationalId;
            user.GovernorateId = companyDto.CompanyActor.GovernorateId;
            user.PhotoUrl = companyDto.CompanyActor.PhotoUrl;
            user.ExperianceYears = companyDto.CompanyActor.ExperianceYears;

            var updateUserDto = _mapper.Map<UpdateUserDto>(user);

            await _sponsoringCompanyRepository.UpdateAsync(company);
            await _userServiceIdentity.UpdateUserAsync(updateUserDto, user.ApplicationUserId);
            await _userRepository.UpdateAsync(company.CompanyActor);
        }
    }
}