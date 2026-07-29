using ApplicationCore.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationCore.Contracts.Services
{
    public interface IAccountService
    {
        Task<UserInfoModel> ValidateUser(string email, string password);
        Task<bool> RegisterUser(RegisterModel model);
    }
}
