using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mega.Has.Modules.UAS.Hopex
{
	// Token: 0x02000099 RID: 153
	public class PasswordGenerator
	{
		// Token: 0x0600066B RID: 1643 RVA: 0x00016460 File Offset: 0x00014660
		public string Generate(IEnumerable<string> contextualWords = null, int length = 20)
		{
			if (contextualWords == null)
			{
				contextualWords = new List<string>();
			}
			PasswordValidator passwordValidator = new PasswordValidator();
			int num = 0;
			string text;
			do
			{
				text = this.GenerateNewPassword(length);
				num++;
			}
			while (!passwordValidator.Validate(text, contextualWords, null).Item1 && num < 100);
			return text;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x000164A4 File Offset: 0x000146A4
		private string GenerateNewPassword(int length)
		{
			string text = "abcdefghijklmnopqrstuvwxyz";
			string text2 = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
			string text3 = "0123456789";
			string text4 = "%!/.-_";
			Random rand = new Random();
			StringBuilder stringBuilder = new StringBuilder();
			while (stringBuilder.Length < length)
			{
				if (stringBuilder.Length % 10 == 0)
				{
					stringBuilder.Append(this.GetRandomCharFromString(ref text4, rand));
				}
				else if (stringBuilder.Length % 3 == 0)
				{
					stringBuilder.Append(this.GetRandomCharFromString(ref text, rand));
				}
				else if (stringBuilder.Length % 2 == 0)
				{
					stringBuilder.Append(this.GetRandomCharFromString(ref text2, rand));
				}
				else
				{
					stringBuilder.Append(this.GetRandomCharFromString(ref text3, rand));
				}
			}
			string text5 = stringBuilder.ToString();
			return string.Join<char>("", text5.OrderBy((char p) => rand.Next()));
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001659C File Offset: 0x0001479C
		private char GetRandomCharFromString(ref string str, Random rand)
		{
			int num = Convert.ToInt32(Math.Ceiling((double)(rand.Next() % str.Length)));
			char c = str[num];
			str = str.Remove(num, 1);
			return c;
		}
	}
}
