using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entites;
using eCommerce.Core.RepositoryContract;
using eCommerce.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.Services
{
    internal class UsersService : IUsersService
    {
        private readonly IUsersRepository _userRepository;
        private readonly IMapper _mapper;

        public UsersService(IUsersRepository userRepository, IMapper mapper)
        {

            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
        {
            ApplicationUser? user = await _userRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);
            //throw new NotImplementedException();
            if (user == null)
            {
                return null;
            }

            //return new AuthenticationResponse(user.UserID, user.Email, user.PersonName,
            //  user.Gender, "token", Success: true);

            return _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "token" };

        }

        public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
        {
            ApplicationUser user = new ApplicationUser()
            {
                PersonName = registerRequest.PersonName,
                Email = registerRequest.Email,
                Password    = registerRequest.Password,
                Gender = registerRequest.Gender.ToString()
            };
            ApplicationUser registerUser = await _userRepository.AddUser(user);
            if (registerUser == null)
            {
                return null;
            }
            //return new AuthenticationResponse
            //    (
            //     registerUser.UserID,
            //     registerUser.Email,
            //     registerUser.PersonName,
            //     registerUser.Gender, "token", Success:
            //    true);

            return _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "token" };

        }
    }
}
