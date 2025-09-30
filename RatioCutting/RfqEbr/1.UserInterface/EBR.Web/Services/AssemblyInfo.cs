using System;
using System.Reflection;

namespace EBR.Web.Services
{

	public class AssemblyInfo
	{
		private static readonly Assembly Assembly = Assembly.GetExecutingAssembly();

		public static string ProductTitle
		{
			get { return GetAttributeValue<AssemblyTitleAttribute>(a => a.Title); }
		}
		public static string Version
		{
			get
			{
				string result = string.Empty;
				Version version = Assembly.GetName().Version;
				if (version != null)
					return version.ToString();
				else
					return "1.0.0.0";
			}
		}
		public static string Description
		{
			get { return GetAttributeValue<AssemblyDescriptionAttribute>(a => a.Description); }
		}
		public static string Product
		{
			get { return GetAttributeValue<AssemblyProductAttribute>(a => a.Product); }
		}
		public static string Copyright
		{
			get { return GetAttributeValue<AssemblyCopyrightAttribute>(a => a.Copyright); }
		}
		public static string Company
		{
			get { return GetAttributeValue<AssemblyCompanyAttribute>(a => a.Company); }
		}

		protected static string GetAttributeValue<TAttr>(Func<TAttr, string> resolveFunc, string defaultResult = null) where TAttr : Attribute
		{
			object[] attributes = Assembly.GetCustomAttributes(typeof(TAttr), false);
			if (attributes.Length > 0)
				return resolveFunc((TAttr)attributes[0]);
			else
				return defaultResult;
		}
	}
}