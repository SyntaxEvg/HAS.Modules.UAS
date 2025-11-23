using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Threading.Tasks;
using IdentityServer4.Models;
using Mega.Has.Modules.UAS.ViewModels;
using Mega.Has.WebSite;
using Mega.Has.WebSite.LoginWorkflow;
using Mega.Has.WebSite.LoginWorkflow.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using Serilog;

namespace HAS.Modules.UAS.Helpers
{
	// Token: 0x020000C9 RID: 201
	public class MappingHelper
	{
        // Token: 0x06000846 RID: 2118 RVA: 0x00019104 File Offset: 0x00017304
        public static async Task<bool> TryValidateUserData(IHopexSSPClient hopex, MappingInputViewModel model, IEnumerable<Claim> claims)
        {
            bool flag;
            if (!MappingHelper.AssertUsernameInReturnUrlHasNotBeenChanged(model))
            {
                Log.Information("Cannot validate login request, state has been changed by the user");
                flag = false;
            }
            else
            {
                try
                {
                    GetPersonGroupsArgs getPersonGroupsArgs = new GetPersonGroupsArgs
                    {
                        EnvironmentId = model.EnvironmentId,
                        UserName = model.UserName,
                        Provider = model.Provider,
                        ClaimForRoles = model.ClaimForRoles
                    };
                    GetPersonGroupsResult getPersonGroupsResult = await hopex.GetPersonGroups(getPersonGroupsArgs, claims);
                    GetPersonGroupsResult getPersonGroupsResult2 = getPersonGroupsResult;
                    if (getPersonGroupsResult2 != null)
                    {
                        IEnumerable<string> enumerable = new string[] { getPersonGroupsResult2.AssignableElementId };
                        IEnumerable<PersonGroup> personGroups = getPersonGroupsResult2.PersonGroups;
                        if (personGroups != null && personGroups.Any<PersonGroup>())
                        {
                            enumerable = enumerable.Concat(getPersonGroupsResult2.PersonGroups.Select((PersonGroup p) => p.Id));
                        }
                        if (!enumerable.Contains(model.AssignableElementId))
                        {
                            Log.Information($"Login refused because assignable element id {model.AssignableElementId} is not in the list of assignable ids [{string.Join(", ", enumerable)}]");
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error<Exception>("An exception occurred during the validation of the request's data. A forbidden change must have been made.", ex);
                    return false;
                }
                flag = true;
            }
            return flag;
        }
        public static bool AssertUsernameInReturnUrlHasNotBeenChanged(MappingInputViewModel model)
		{
			int num = ((model.ReturnUrl == null) ? 0 : model.ReturnUrl.IndexOf('?'));
			string text = model.ReturnUrl.Substring(num);
			Dictionary<string, StringValues> dictionary = QueryHelpers.ParseNullableQuery(text);
			StringValues stringValues;
			if (!dictionary.TryGetValue("queryState", out stringValues))
			{
				return false;
			}
			string text2 = stringValues.ToString();
			Dictionary<string, StringValues> dictionary2 = QueryHelpers.ParseNullableQuery("queryState=" + HashExtensions.Sha512(model.UserName + "43B27958-F2E0-47FF-9816-C95EF617089B"));
			StringValues stringValues2;
			if (dictionary2.TryGetValue("queryState", out stringValues2))
			{
				string text3 = stringValues2.ToString();
				return text2.Equals(text3);
			}
			return false;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00019207 File Offset: 0x00017407
		public static string GetQueryState(string username)
		{
			return "&queryState=" + HashExtensions.Sha512(username + "43B27958-F2E0-47FF-9816-C95EF617089B");
		}

		// Token: 0x040005AB RID: 1451
		private const string _privateKey = "43B27958-F2E0-47FF-9816-C95EF617089B";

		// Token: 0x040005AC RID: 1452
		private const string _queryState = "queryState";
	}
}
