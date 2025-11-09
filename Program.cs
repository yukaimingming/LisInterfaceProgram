using System;
using System.Configuration;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LisInterfaceProgram
{
	static class Program
	{

		/// <summary>
		/// 应用程序的主入口点。
		/// </summary>
		[STAThread]
		static void Main ()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			//Application.Run(new DatabaseSetup());
			log4net.Config.XmlConfigurator.Configure();


			
			//new test().Writelog();
			//new test().SaveXml();

			//=============================================
			// Author:kaiming yu
			// CreateDate:2020-12-11 14:37:57
			// Description:	接收检验影像结果接口 
			//=============================================	
			//创建线程池 
			Parallel.Invoke(LisInterface, PacsInterface);
		}

		//是否启用LIS接口配置
		public static void LisInterface ()
		{
			string IfEnableLis = ConfigurationManager.AppSettings["EnabledLis"];
			if (IfEnableLis.Equals("Y")) new LisSourceDataInterface().GetLisMedicalData();
			
		}

		//是否启用PACS接口配置
		public static void PacsInterface ()
		{
			string IfEnablePacs = ConfigurationManager.AppSettings["EnabledPacs"];
			if (IfEnablePacs.Equals("Y")) new PacsSourceDataInterface().GetPacsMedicalData();
		}

	}
}
