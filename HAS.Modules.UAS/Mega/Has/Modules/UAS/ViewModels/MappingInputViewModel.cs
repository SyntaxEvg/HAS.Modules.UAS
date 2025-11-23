using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Mega.Has.WebSite.LoginWorkflow;

namespace Mega.Has.Modules.UAS.ViewModels
{
    public class MappingInputViewModel : GlobalViewModel
    {
        public string Login { get; set; }

        public string WorkspaceMessage { get; set; }

        public string ReturnUrl { get; set; }

        [Required]
        [Display(Name = "Profile")]
        public string ProfileId { get; set; }

        [Required]
        [Display(Name = "Repository")]
        public string RepositoryId { get; set; }

        [Display(Name = "Provider")]
        public string Provider { get; set; }

        [Display(Name = "Environment")]
        public string EnvironmentId { get; set; }

        [Display(Name = "User")]
        public string UserId { get; set; }

        [Display(Name = "UserName")]
        public string UserName { get; set; }

        public string AssignableElementId { get; set; }

        public string DataLanguageId { get; set; }

        public string GuiLanguageId { get; set; }

        public bool WasAcceptedPolicy { get; set; }

        public GetPersonGroupsResult PersonGroups { get; set; }

        public string ClaimForRoles { get; set; }

        public string Person { get; set; }

        internal List<Claim> CreateClaims()
        {
            var claims = new List<Claim>();

            AddClaim("Provider", Provider);
            AddClaim("has.assignableElementId", AssignableElementId);
            AddClaim("has.environmentId", EnvironmentId);
            AddClaim("has.login", Login);
            AddClaim("has.userId", UserId);
            AddClaim("has.profileId", ProfileId);
            AddClaim("has.repositoryid", RepositoryId);
            AddClaim("has.dataLanguageId", DataLanguageId);
            AddClaim("has.guiLanguageId", GuiLanguageId);

            return claims;

            void AddClaim(string name, string value)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    claims.Add(new Claim(name, value));
                }
            }
        }
    }
}