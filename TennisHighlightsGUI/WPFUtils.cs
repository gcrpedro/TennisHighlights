using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media.Imaging;

namespace TennisHighlightsGUI
{
	// Token: 0x02000017 RID: 23
	public static class WPFUtils
	{
		// Token: 0x0600010B RID: 267 RVA: 0x000052CC File Offset: 0x000034CC
		public static BitmapImage BitmapToImageSource(Bitmap bitmap)
		{
			BitmapImage bitmapImage2;
			using (MemoryStream memory = new MemoryStream())
			{
				bitmap.Save(memory, ImageFormat.Bmp);
				memory.Position = 0L;
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.StreamSource = memory;
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.EndInit();
				bitmapImage2 = bitmapImage;
			}
			return bitmapImage2;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005330 File Offset: 0x00003530
		public static void ExecuteOnUIThread(this Action action)
		{
			Application application = Application.Current;
			if (application == null)
			{
				return;
			}
			application.Dispatcher.Invoke(delegate
			{
				action();
			});
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000536C File Offset: 0x0000356C
		public static string GetDescription<T>(this T enumerationValue) where T : struct
		{
			Type type = enumerationValue.GetType();
			if (!type.IsEnum)
			{
				throw new ArgumentException("EnumerationValue must be of Enum type", "enumerationValue");
			}
			MemberInfo[] memberInfo = type.GetMember(enumerationValue.ToString());
			if (memberInfo != null && memberInfo.Length != 0)
			{
				object[] attrs = memberInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
				if (attrs != null && attrs.Length != 0)
				{
					return ((DescriptionAttribute)attrs[0]).Description;
				}
			}
			return enumerationValue.ToString();
		}
	}
}
