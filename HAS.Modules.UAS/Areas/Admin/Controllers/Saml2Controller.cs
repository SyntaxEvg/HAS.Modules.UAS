using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HAS.Server.Commons;
using Mega.Has.Commons;
using Mega.Has.Commons.Messaging;
using Mega.Has.Commons.Security;
using Mega.Has.Modules.UAS.Areas.Admin.ViewModels;
using Mega.Has.Modules.UAS.Models;
using Mega.Has.Modules.UAS.Providers.Saml2;
using Mega.Has.Modules.UAS.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HAS.Modules.UAS.Areas.Admin.Controllers
{
    [global::Microsoft.AspNetCore.Mvc.Area("Admin")]
    [global::Microsoft.AspNetCore.Authorization.Authorize(Policy = "Administrator")]
    public class Saml2Controller : global::HAS.Modules.UAS.Areas.Admin.Controllers.BaseController
    {
        public Saml2Controller(global::Mega.Has.Modules.UAS.Stores.ApplicationDbContext context, global::System.IServiceProvider services, global::Mega.Has.Commons.Messaging.IEventManager eventManager)
        {
            this._context = context;
            this._services = services;
            this._eventManager = eventManager;
            this._signingBehaviors = new global::System.Collections.Generic.List<global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
            {
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("IfIdpWantAuthnRequestsSigned ", "IfIdpWantAuthnRequestsSigned"),
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Always ", "Always"),
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Never  ", "Never ")
            };
            this._signinAlgorithms = new global::System.Collections.Generic.List<global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
            {
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("SHA256", "SHA256"),
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("SHA512", "SHA512")
            };
            this._certificateUses = new global::System.Collections.Generic.List<global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
            {
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Both", "Both"),
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Signing ", "Signing"),
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Encryption ", "Encryption")
            };
            this._contactTypes = new global::System.Collections.Generic.List<global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
            {
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Technical", "Technical"),
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Support ", "Support"),
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Administrative ", "Administrative"),
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Billing ", "Billing"),
                new global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem("Other ", "Other")
            };
        }

        public async global::System.Threading.Tasks.Task<global::Microsoft.AspNetCore.Mvc.IActionResult> Index()
        {
            global::System.Collections.Generic.List<global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel> list = new global::System.Collections.Generic.List<global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel>();
            global::System.Collections.Generic.List<global::Mega.Has.Modules.UAS.Models.ExternalProvider> providers = await this._context.ExternalProviders.Where((global::Mega.Has.Modules.UAS.Models.ExternalProvider e) => e.Type == "Saml2Config").ToListAsync(default(global::System.Threading.CancellationToken));

            foreach (global::Mega.Has.Modules.UAS.Models.ExternalProvider provider in providers)
            {
                global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config config = provider.GetConfiguration<global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config>();
                global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel configViewModel = new global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel
                {
                    Enabled = provider.Enabled,
                    DisplayName = provider.DisplayName,
                    ClaimForRoles = config.ClaimForRoles,
                    Id = provider.Id
                };
                global::Mega.Has.Commons.IClusterConfiguration clusterConfiguration = this._services.GetRequiredService<global::Mega.Has.Commons.IClusterConfiguration>();
                global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel = configViewModel;
                string text;
                if (clusterConfiguration == null)
                {
                    text = null;
                }
                else
                {
                    global::Mega.Has.Commons.IClusterSettings runtimeClusterSettings = clusterConfiguration.RuntimeClusterSettings;
                    text = ((runtimeClusterSettings != null) ? runtimeClusterSettings.PublicAddress : null);
                }
                saml2ConfigViewModel.PublicOrigin = text;
                configViewModel.CertificateUses = this._certificateUses;
                configViewModel.SigninAlgorithms = this._signinAlgorithms;
                configViewModel.SigningBehaviors = this._signingBehaviors;
                configViewModel.EntityId = config.EntityId;
                configViewModel.MetadataLocation = config.MetadataLocation;
                configViewModel.AllowUnsolicitedAuthnResponse = config.AllowUnsolicitedAuthnResponse;
                configViewModel.WantAssertionSigned = config.WantAssertionSigned;
                configViewModel.WantAuthnRequestsSigned = config.WantAuthnRequestsSigned;
                configViewModel.AuthenticateRequestSigningBehavior = config.AuthenticateRequestSigningBehavior;
                configViewModel.CertificateName = config.CertificateName;
                configViewModel.MinIncomingSigningAlgorithm = config.MinIncomingSigningAlgorithm;
                configViewModel.OutboundSigningAlgorithm = config.OutboundSigningAlgorithm;
                configViewModel.CertificateUse = config.CertificateUse;
                global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel2 = configViewModel;
                global::Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson contactPerson = config.ContactPerson;
                saml2ConfigViewModel2.ContactEmail = ((contactPerson != null) ? contactPerson.Email : null);
                global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel3 = configViewModel;
                global::Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson contactPerson2 = config.ContactPerson;
                saml2ConfigViewModel3.ContactType = ((contactPerson2 != null) ? contactPerson2.Type : null) ?? "Other";
                global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel4 = configViewModel;
                global::Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization organization = config.Organization;
                saml2ConfigViewModel4.OrganizationEmail = ((organization != null) ? organization.Email : null);
                global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel5 = configViewModel;
                global::Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization organization2 = config.Organization;
                saml2ConfigViewModel5.OrganizationName = ((organization2 != null) ? organization2.Name : null);
                global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel6 = configViewModel;
                global::Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization organization3 = config.Organization;
                saml2ConfigViewModel6.OrganizationUrl = ((organization3 != null) ? organization3.Url : null);
                configViewModel.ClaimForRoles = config.ClaimForRoles;
                configViewModel.ClaimForSub = config.ClaimForSub;
                configViewModel.ModulePath = config.ModulePath;
                configViewModel.GroupsAuthorized = config.GroupsAuthorized;
                configViewModel.OutboundSigningAlgorithm = config.OutboundSigningAlgorithm;
                list.Add(configViewModel);
            }
            return this.View(list);
        }

        public global::Microsoft.AspNetCore.Mvc.IActionResult Edit(int? id)
        {
            global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel vm = new global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel
            {
                CertificateUses = this._certificateUses,
                SigninAlgorithms = this._signinAlgorithms,
                SigningBehaviors = this._signingBehaviors,
                ContactTypes = this._contactTypes
            };
            global::Mega.Has.Commons.Security.ICryptoService clusterConfig = this._services.GetRequiredService<global::Mega.Has.Commons.Security.ICryptoService>();
            global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel = vm;
            string text;
            if (clusterConfig == null)
            {
                text = null;
            }
            else
            {
                global::Mega.Has.Commons.IClusterConfiguration configuration = clusterConfig.Configuration;
                if (configuration == null)
                {
                    text = null;
                }
                else
                {
                    global::Mega.Has.Commons.IClusterSettings runtimeClusterSettings = configuration.RuntimeClusterSettings;
                    text = ((runtimeClusterSettings != null) ? runtimeClusterSettings.PublicAddress : null);
                }
            }
            saml2ConfigViewModel.PublicOrigin = text;
            if (id == null)
            {
                return this.View(vm);
            }
            global::Mega.Has.Modules.UAS.Models.ExternalProvider provider = this._context.ExternalProviders.FirstOrDefault((global::Mega.Has.Modules.UAS.Models.ExternalProvider x) => (int?)x.Id == id);
            if (provider == null)
            {
                return this.View(vm);
            }
            global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config config = provider.GetConfiguration<global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config>();
            vm.Id = provider.Id;
            vm.Enabled = provider.Enabled;
            vm.DisplayName = config.DisplayName;
            vm.CertificateUses = this._certificateUses;
            vm.SigninAlgorithms = this._signinAlgorithms;
            vm.SigningBehaviors = this._signingBehaviors;
            vm.EntityId = config.EntityId;
            vm.MetadataLocation = config.MetadataLocation;
            vm.AllowUnsolicitedAuthnResponse = config.AllowUnsolicitedAuthnResponse;
            vm.WantAssertionSigned = config.WantAssertionSigned;
            vm.WantAuthnRequestsSigned = config.WantAuthnRequestsSigned;
            vm.AuthenticateRequestSigningBehavior = config.AuthenticateRequestSigningBehavior;
            vm.CertificateName = config.CertificateName;
            vm.MinIncomingSigningAlgorithm = config.MinIncomingSigningAlgorithm;
            vm.OutboundSigningAlgorithm = config.OutboundSigningAlgorithm.ToUpper();
            vm.CertificateUse = config.CertificateUse;
            global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel3 = vm;
            global::Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson contactPerson = config.ContactPerson;
            saml2ConfigViewModel3.ContactEmail = ((contactPerson != null) ? contactPerson.Email : null);
            global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel4 = vm;
            global::Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson contactPerson2 = config.ContactPerson;
            saml2ConfigViewModel4.ContactType = ((contactPerson2 != null) ? contactPerson2.Type : null) ?? "Other";
            global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel5 = vm;
            global::Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization organization = config.Organization;
            saml2ConfigViewModel5.OrganizationEmail = ((organization != null) ? organization.Email : null);
            global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel6 = vm;
            global::Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization organization2 = config.Organization;
            saml2ConfigViewModel6.OrganizationName = ((organization2 != null) ? organization2.Name : null);
            global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel saml2ConfigViewModel7 = vm;
            global::Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization organization3 = config.Organization;
            saml2ConfigViewModel7.OrganizationUrl = ((organization3 != null) ? organization3.Url : null);
            vm.ClaimForRoles = config.ClaimForRoles;
            vm.ClaimForSub = config.ClaimForSub;
            vm.ModulePath = config.ModulePath;
            vm.GroupsAuthorized = config.GroupsAuthorized;
            return this.View(vm);
        }

        [global::Microsoft.AspNetCore.Mvc.HttpPost]
        public async global::System.Threading.Tasks.Task<global::Microsoft.AspNetCore.Mvc.IActionResult> Edit(global::Mega.Has.Modules.UAS.Areas.Admin.ViewModels.Saml2ConfigViewModel vm)
        {
            vm.CertificateUses = this._certificateUses;
            vm.SigninAlgorithms = this._signinAlgorithms;
            vm.SigningBehaviors = this._signingBehaviors;
            vm.ContactTypes = this._contactTypes;
            global::Microsoft.AspNetCore.Mvc.IActionResult actionResult;
            if (vm.Enabled && !base.ModelState.IsValid)
            {
                actionResult = this.View(vm);
            }
            else
            {
                global::Mega.Has.Modules.UAS.Models.ExternalProvider provider;
                global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config config;
                if (vm.Id == 0)
                {
                    if (this._context.ExternalProviders.FirstOrDefault((global::Mega.Has.Modules.UAS.Models.ExternalProvider e) => e.DisplayName == vm.DisplayName) != null)
                    {
                        base.ModelState.AddModelError("DisplayName", "Duplicate display name");
                        return this.View(vm);
                    }
                    provider = new global::Mega.Has.Modules.UAS.Models.ExternalProvider
                    {
                        Id = vm.Id,
                        AuthenticationScheme = "Saml2",
                        IconName = "saml2",
                        Type = "Saml2Config"
                    };
                    this._context.ExternalProviders.Add(provider);
                    config = new global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config();
                }
                else
                {
                    if (this._context.ExternalProviders.FirstOrDefault((global::Mega.Has.Modules.UAS.Models.ExternalProvider e) => e.DisplayName == vm.DisplayName && e.Id != vm.Id) != null)
                    {
                        base.ModelState.AddModelError("DisplayName", "Duplicate display name");
                        return this.View(vm);
                    }
                    provider = this._context.ExternalProviders.FirstOrDefault((global::Mega.Has.Modules.UAS.Models.ExternalProvider x) => x.Id == vm.Id);
                    config = provider.GetConfiguration<global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config>();
                }
                config.ModulePath = vm.ModulePath;
                global::System.Linq.IQueryable<global::Mega.Has.Modules.UAS.Models.ExternalProvider> entities = this._context.ExternalProviders.Where((global::Mega.Has.Modules.UAS.Models.ExternalProvider e) => e.Type == "Saml2Config" && e.Id != vm.Id);
                foreach (global::Mega.Has.Modules.UAS.Models.ExternalProvider externalProvider in entities)
                {
                    global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config Conf = externalProvider.GetConfiguration<global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config>();
                    if (Conf.ModulePath == config.ModulePath)
                    {
                        base.ModelState.AddModelError("ModulePath", "Duplicate ModulePath");
                        return this.View(vm);
                    }
                }
                provider.Enabled = vm.Enabled;
                config.DisplayName = (provider.DisplayName = vm.DisplayName);
                config.ClaimForRoles = vm.ClaimForRoles;
                config.DisplayName = vm.DisplayName;
                config.EntityId = vm.EntityId;
                config.MetadataLocation = vm.MetadataLocation;
                config.AllowUnsolicitedAuthnResponse = vm.AllowUnsolicitedAuthnResponse;
                config.WantAssertionSigned = vm.WantAssertionSigned;
                config.WantAuthnRequestsSigned = vm.WantAuthnRequestsSigned;
                config.AuthenticateRequestSigningBehavior = vm.AuthenticateRequestSigningBehavior;
                config.CertificateName = vm.CertificateName;
                config.MinIncomingSigningAlgorithm = vm.MinIncomingSigningAlgorithm.ToLower();
                config.OutboundSigningAlgorithm = vm.OutboundSigningAlgorithm;
                config.CertificateUse = vm.CertificateUse;
                config.ClaimForRoles = vm.ClaimForRoles;
                config.ClaimForSub = vm.ClaimForSub;
                config.GroupsAuthorized = vm.GroupsAuthorized;
                if (!string.IsNullOrEmpty(config.CertificateName))
                {
                    try
                    {
                        await this._eventManager.Notify("CHECK_CERTIFICATE", new global::HAS.Server.Commons.CheckCertificateEvent
                        {
                            friendlyName = config.CertificateName,
                            Thumbprint = null
                        }, global::Mega.Has.Commons.Messaging.EventScope.Cluster);
                    }
                    catch (global::System.Exception ex)
                    {
                        base.ModelState.AddModelError("CertificateName", ex.Message);
                        return this.View(vm);
                    }
                }
                if (string.IsNullOrEmpty(config.ClaimForSub))
                {
                    base.ModelState.AddModelError("ClaimForSub", "ClaimForSub Is Mandatory");
                    actionResult = this.View(vm);
                }
                else
                {
                    if (!string.IsNullOrEmpty(vm.ContactEmail))
                    {
                        if (!this._context.ContactPerson.Any())
                        {
                            config.ContactPerson = new global::Mega.Has.Modules.UAS.Providers.Saml2.ContactPerson
                            {
                                Email = vm.ContactEmail,
                                Type = (vm.ContactType ?? "Other")
                            };
                        }
                        else
                        {
                            config.ContactPerson = this._context.ContactPerson.FirstOrDefault();
                            if (config.ContactPerson != null)
                            {
                                config.ContactPerson.Email = vm.ContactEmail;
                                config.ContactPerson.Type = vm.ContactType ?? "Other";
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(vm.OrganizationName))
                    {
                        if (!this._context.Organization.Any())
                        {
                            config.Organization = new global::Mega.Has.Modules.UAS.Providers.Saml2.UasOrganization
                            {
                                DisplayName = vm.OrganizationName,
                                Name = vm.OrganizationName,
                                Email = vm.OrganizationEmail,
                                Language = "en-US",
                                Url = vm.OrganizationUrl
                            };
                        }
                        else
                        {
                            config.Organization = this._context.Organization.FirstOrDefault();
                            if (config.Organization != null)
                            {
                                config.Organization.DisplayName = vm.OrganizationName;
                                config.Organization.Name = vm.OrganizationName;
                                config.Organization.Email = vm.OrganizationEmail;
                                config.Organization.Language = "en-US";
                                config.Organization.Url = vm.OrganizationUrl;
                            }
                        }
                    }
                    provider.SetConfiguration<global::Mega.Has.Modules.UAS.Providers.Saml2.Saml2Config>(config);
                    this._context.SaveChanges();
                    global::Mega.Has.Commons.Messaging.IEventManager eventManager = this._services.GetRequiredService<global::Mega.Has.Commons.Messaging.IEventManager>();
                    if (eventManager != null)
                    {
                        eventManager.Notify("RESTART", "*", global::Mega.Has.Commons.Messaging.EventScope.Cluster);
                    }
                    actionResult = this.Redirect("/console/restart");
                }
            }
            return actionResult;
        }

        public async global::System.Threading.Tasks.Task<global::Microsoft.AspNetCore.Mvc.IActionResult> Delete(int id)
        {
            global::Mega.Has.Modules.UAS.Models.ExternalProvider provider = this._context.ExternalProviders.FirstOrDefault((global::Mega.Has.Modules.UAS.Models.ExternalProvider x) => x.Id == id);
            if (provider != null)
            {
                this._context.ExternalProviders.Remove(provider);
                await this._context.SaveChangesAsync(default(global::System.Threading.CancellationToken));
            }
            return this.Redirect("/Admin/Saml2");
        }

        private readonly global::Mega.Has.Modules.UAS.Stores.ApplicationDbContext _context;

        private readonly global::System.IServiceProvider _services;

        private readonly global::Mega.Has.Commons.Messaging.IEventManager _eventManager;

        private readonly global::System.Collections.Generic.List<global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> _signingBehaviors;

        private readonly global::System.Collections.Generic.List<global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> _signinAlgorithms;

        private readonly global::System.Collections.Generic.List<global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> _certificateUses;

        private readonly global::System.Collections.Generic.List<global::Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> _contactTypes;
    }
}