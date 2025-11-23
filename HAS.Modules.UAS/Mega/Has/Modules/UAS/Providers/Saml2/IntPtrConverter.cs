using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mega.Has.Modules.UAS.Providers.Saml2
{
	// Token: 0x02000079 RID: 121
	internal class IntPtrConverter : JsonConverter<IntPtr>
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x00010FDC File Offset: 0x0000F1DC
		public override IntPtr Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return IntPtr.Parse(reader.GetString());
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00010FE9 File Offset: 0x0000F1E9
		public override void Write(Utf8JsonWriter writer, IntPtr handle, JsonSerializerOptions options)
		{
		}
	}
}
