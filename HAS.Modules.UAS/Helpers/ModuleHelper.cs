using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Mega.Extensions.Packages;
using Mega.Has.Commons;
using Serilog;

namespace HAS.Modules.UAS.Helpers
{
	// Token: 0x020000CA RID: 202
	public class ModuleHelper
	{
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x0001922B File Offset: 0x0001742B
		public static Dictionary<string, ModuleManifest> Modules { get; } = new Dictionary<string, ModuleManifest>();

		// Token: 0x0600084B RID: 2123 RVA: 0x00019234 File Offset: 0x00017434
		public static string GetCurrentModuleId(string returnUrl)
		{
			if (!string.IsNullOrWhiteSpace(returnUrl))
			{
				int num = returnUrl.IndexOf('?');
				if (num > 0)
				{
					return HttpUtility.ParseQueryString(returnUrl.Substring(num + 1)).Get("client_id");
				}
			}
			return null;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00019274 File Offset: 0x00017474
		public static async Task<string> GetModuleFriendlyName(IClusterAdminClient clusterAdminClient, string returnUrl)
		{
			string text;
			if (returnUrl == null)
			{
				text = null;
			}
			else
			{
				string text2 = "client_id=([^&]*)";
				Match match = Regex.Match(returnUrl, text2);
				if (!match.Success)
				{
					text = null;
				}
				else
				{
					string moduleId = match.Groups[1].Value;
					ModuleManifest module = null;
					if (!ModuleHelper.Modules.TryGetValue(moduleId, out module))
					{
						try
						{
							IEnumerable<ModuleInformation> enumerable = await clusterAdminClient.GetNodeModulesAsync();
							Dictionary<string, ModuleManifest> dictionary = enumerable.ToDictionary((ModuleInformation m) => m.Description.Id, (ModuleInformation m) => m.Description);
							ModuleHelper.Modules.Clear();
							foreach (KeyValuePair<string, ModuleManifest> keyValuePair in dictionary)
							{
								ModuleHelper.Modules.Add(keyValuePair.Key, keyValuePair.Value);
							}
							ModuleHelper.Modules.TryGetValue(moduleId, out module);
						}
						catch (Exception ex)
						{
							Log.Logger.Error(ex, "HopexCustomFileProvider failed");
							ModuleHelper.Modules.Clear();
						}
					}
					ModuleManifest moduleManifest = module;
					text = ((moduleManifest != null) ? moduleManifest.Name : null) ?? moduleId;
				}
			}
			return text;
		}
	}
}
