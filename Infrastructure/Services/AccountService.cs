using ApplicationCore.Contracts.Repositories;
using ApplicationCore.Contracts.Services;
using ApplicationCore.Entities;
using ApplicationCore.Models;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services
{
    public class AccountService : IAccountService
    {
        public readonly IUserRepository _userRepository;

        public AccountService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<bool> RegisterUser(RegisterModel model)
        {
            var user = await _userRepository.GetUserByEmail(model.Email);
            Console.WriteLine(user);
            if (user != null)
            {
                throw new Exception("Duplicated Email. Please log in.");
            }
            var salt = GetRandomSalt();
            var hashedPassowrd = GetHashedPassword(model.Password, salt);

            var newUser = new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Salt = salt,
                DateOfBirth = model.DateOfBirth,
                HashedPassword = hashedPassowrd
            };

            await _userRepository.Add(newUser);
            return true;
        }

        private string GetRandomSalt()
        {
            byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);
            return Convert.ToBase64String(salt);
        }

        private string GetHashedPassword(string password, string salt)
        {
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: Convert.FromBase64String(salt),
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 100000,
                numBytesRequested: 256 / 8
                ));
            return hashed;
        }

        public async Task<UserInfoModel> ValidateUser(string email, string password)
        {
            var user = await _userRepository.GetUserByEmail(email);

            if(user == null)
            {
                throw new Exception("Email does not exisit");
            }

            var hashedPassowrd = GetHashedPassword(password, user.Salt);

            if (user.HashedPassword.Equals(hashedPassowrd))
            {
                var userInfo = new UserInfoModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    DateOfBirth = user.DateOfBirth.GetValueOrDefault(),
                };
                return userInfo;
            } else
            {
                throw new Exception("Invalid Credentials: Email & Password does not match");
            }

        }

    }
}
