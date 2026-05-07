using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.TrackDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations;
using RideAboveClouds.RAC.Application.Validations.TrackValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class TrackService : ITrackService
    {
        private readonly ITrackRepository _trackRepository;
        private readonly IMapper _mapper;
        private readonly IUserServiceIdentity _userServiceIdentity;

        public TrackService(ITrackRepository trackRepository, IMapper mapper, IUserServiceIdentity userServiceIdentity)
        {
            _trackRepository = trackRepository;
            _mapper = mapper;
            _userServiceIdentity = userServiceIdentity;
        }

        public async Task<int> AddTrackAsync(TrackDto track)
        {
            var trackValidator = new CreateTrackVlidator();
            var validationResult = await trackValidator.ValidateAsync(track);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            if (await _userServiceIdentity.GetIsActiveStatus(_userServiceIdentity.UserId) == false || 
                    await _userServiceIdentity.GetBannedStatus(_userServiceIdentity.UserId) == true)
                throw new BadRequestException("You can't create Track because your account is not active or you are banned.");

            var trackDomainModel = _mapper.Map<Track>(track);

            await _trackRepository.CreateAsync(trackDomainModel);

            return trackDomainModel.Id;
        }

        public async Task DeleteTrackAsync(int trackId)
        {
            var track = await _trackRepository.GetByIdAsync(trackId);

            if (track is null)
                throw new NotFoundException("This trip not found.", trackId);

            await _trackRepository.DeleteAsync(track);
        }

        public async Task<List<TrackDto>> GetllTracksAsync()
        {
            var tracks = await _trackRepository.GetAllAsync();
            
            var tracksDto = _mapper.Map<List<TrackDto>>(tracks);

            return tracksDto;
        }

        public async Task<TrackDto> GetTrackByIdAsync(int trackId)
        {
            var track = await _trackRepository.GetByIdAsync(trackId);

            var trackDto = _mapper.Map<TrackDto>(track);

            return trackDto;
        }

        public async Task UpdateTrackAsync(UpdateTrackDto track)
        {
            var t = await _trackRepository.GetByIdAsync(track.Id);
            if (t is null)
                throw new NotFoundException("This track not found.", track.Id);

            var trackValidator = new UpdateTrackValidator();
            var validationResult = await trackValidator.ValidateAsync(track);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var trackDomainModel = _mapper.Map<Track>(track);

            await _trackRepository.UpdateAsync(trackDomainModel);
        }
    }
}
