using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using MoneyTracker.Application.Auth.Commands.CreateToken;
using MoneyTracker.Application.Auth.Commands.GenerateRefreshToken;
using MoneyTracker.Application.DTOs.UserDTOs;
using MoneyTracker.Application.RepositoryContracts;
using MoneyTracker.Domain.Entities.Identity;

namespace MoneyTracker.Application.Auth.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthUserResponseDTO>
    {
        private readonly IAuthRepository _userRepo;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public RegisterCommandHandler(IAuthRepository userRepo, IMapper mapper, IMediator mediator)
        {
            _userRepo = userRepo;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<AuthUserResponseDTO> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new KeyNotFoundException(nameof(request));
            }
            User? userName = await _userRepo.Get(u => u.UserName == request.registerDto.FullName);
            if(userName != null)
            {
                throw new ArgumentException("user name already exists");
            }
            User? userEmail= await _userRepo.Get(u => u.Email == request.registerDto.Email);
            if(userEmail != null)
            {
                throw new ArgumentException("User Email already exists");
            }
            //User userToDb = _mapper.Map<User>(request.registerDto);
            User userToDb = new User();
            userToDb.Gender = request.registerDto.Gender;
            userToDb.Email = request.registerDto.Email;
            userToDb.UserName = request.registerDto.FullName;
            userToDb.PhoneNumber = request.registerDto.PhoneNumber;
            userToDb.Address = request.registerDto.Address;
            userToDb.Country = request.registerDto.Country;
            userToDb.BirthDate = request.registerDto.BirthDate;
            userToDb.Role = request.registerDto.Role;
            var hashedPassword = new PasswordHasher<User>().HashPassword(userToDb, request.registerDto.Password);
            userToDb.PasswordHash = hashedPassword;
            User userInDb = await _userRepo.Create(userToDb);

            AuthUserResponseDTO authUser = new AuthUserResponseDTO();

            var Token = await _mediator.Send(new CreateTokenCommand(userInDb));
            var refreshToken = await _mediator.Send(new GenerateRefreshTokenCommand());
            userInDb.RefreshTokens?.Add(refreshToken);
            await _userRepo.Update(userInDb);
            //var authModel = new AuthUserResponseDTO
            //{
            //  IsAuthenticated = true,
            //  UserName = userInDb.UserName,
            //  Email = userInDb.Email,
            //};
            return new AuthUserResponseDTO
            {
                IsAuthenticated = true,
                Email = userInDb.Email,
                UserName = userInDb.UserName,
                Roles = new List<string> { userInDb.Role.ToString() },
                Token = Token,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiration = refreshToken.ExpiresOn
            };
        }
    }
}
