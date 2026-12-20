using System;
using System.Collections.Generic;
using System.Text;
using Entity;
using Zxcvbn;

namespace Service
{
    public class PasswordService : IPasswordService
    {
        private const int EmptyPasswordScore = 0;

        public int Post(string password)
        {
            if (string.IsNullOrEmpty(password))
                return EmptyPasswordScore;

            return Zxcvbn.Core.EvaluatePassword(password).Score;
        }
    }
}
