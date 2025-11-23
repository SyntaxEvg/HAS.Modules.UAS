using System;
using System.Collections.Generic;
using Easy_Password_Validator;
using Easy_Password_Validator.Models;
using Mega.Has.Modules.UAS.Models;

namespace Mega.Has.Modules.UAS.Hopex
{
    public class PasswordValidator
    {
        public (bool pass, int score) Validate(string password, IEnumerable<string> contextualWords = null, UasSettings options = null)
        {
            if (string.IsNullOrEmpty(password))
            {
                return (false, 0);
            }
            if (options == null)
            {
                options = new UasSettings();
            }
            PasswordRequirements requirements = new PasswordRequirements
            {
                RequireDigit = options.RequireDigit,
                RequireLowercase = options.RequireLowercase,
                RequireUppercase = options.RequireUppercase,
                RequirePunctuation = options.RequireNonAlphanumeric,
                MinUniqueCharacters = options.RequiredUniqueChars,
                MinLength = options.RequiredLength,
                ExitOnFailure = true,
                MaxNeighboringCharacter = 5
            };
            PasswordValidatorService passwordValidator = new PasswordValidatorService(requirements, null, false);
            if (contextualWords != null)
            {
                passwordValidator.AddTest(new TestReservedWords(contextualWords));
            }
            return (passwordValidator.TestAndScore(password, null, null), passwordValidator.Score);
        }
    }
}