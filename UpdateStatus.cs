using log4net;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LisInterfaceProgram
{
	class UpdateStatus
	{
		private static readonly SqlConnection sqlConnection = new SqlConnection();//数据库连接
		DataConnectionDataContext TjDataConnection;
		InterfaceService interfaceService = new InterfaceService();
		//PublicDataConnection publicData = new PublicDataConnection();
		ILog log = LogManager.GetLogger("LisInterface.Logging");//获取一个日志记录器

		#region 更新体检状态体检号
		public int UpdateTjStatus(string Medicalnumber)
		{
			try
			{
				string Jsbz = "";
				int Count = 0;
				int Dj = 0;
				int Complete = 0; //完成标志 
				string Sumover = "";
				string Dybj = "";
				int Sh = 0;
				int Zj = 0;
				int dy = 0;
				int zt = 0;

				sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
				//连接公用数据库
				TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);
				//判断数据库是否打开  
				if (!TjDataConnection.DatabaseExists())
				{
					interfaceService.Tips = "Failed to connect to the database... Please try again";
					interfaceService.Text = "警告";
					interfaceService.ShowDialog();
					this.TjDataConnection.Connection.Dispose();//释放对象
					return 0;
				}


				//查询体检状态
				IQueryable<TJ_TJXJ> tJ_TJXJs = from tj_xj in TjDataConnection.TJ_TJXJ
											   where tj_xj.TJBH == Medicalnumber
											   select tj_xj;


				IQueryable<TJ_TJDJB> tJ_tjdjb = from tjdjb in TjDataConnection.TJ_TJDJB
												where tjdjb.TJBH == Medicalnumber
												select tjdjb;


				foreach (TJ_TJXJ tjxj in tJ_TJXJs)
				{
					//小结标志
					Jsbz = Convert.ToString(tjxj.JSBZ);
					if (Jsbz.Equals("1") || Jsbz.Equals("2"))
					{
						Count++;
						Dj = 1;
					}
				}

				if (tJ_TJXJs.Count() == Count)
				{
					Complete = 1;
				}

				foreach (TJ_TJDJB tjdj in tJ_tjdjb)
				{
					Sumover = Convert.ToString(tjdj.SUMOVER);
					Dybj = tjdj.DYBJ;
				}

				if (string.IsNullOrWhiteSpace(Dybj))
					Dybj = "";

				switch (Sumover)
				{
					case "9":
						Sh = 0;
						Zj = 1;
						break;
					case "1":
						Sh = 1;
						Zj = 1;
						break;
				}

				if (Dybj.Equals("1"))
				{
					dy = 1;
				}

				if (dy.Equals(1))
				{
					zt = 5;
				}
				else
				{
					zt = Dj + Complete + Zj + Sh + dy;
				}

				if (tJ_tjdjb.Count() > 0)
				{
					foreach (TJ_TJDJB tjdjb in tJ_tjdjb)
					{
						tjdjb.TJZT = zt;
					}
					try
					{
						TjDataConnection.SubmitChanges();
						if (TjDataConnection.TJ_TJDJB.Count<TJ_TJDJB>() > 0)
						{
							log.Debug("[Interface:LIS 更新状态成功]");
						}
					}
					catch (Exception ex)
					{
						interfaceService.Tips = ex.Message;
						interfaceService.Text = "警告";
						interfaceService.ShowDialog();
						log.Debug("[Interface:LIS 更新状态失败]:" + ex);
						return 0;
					}
				}
				return zt;
			}
			catch (Exception ex)
			{
				log.Debug("[Interface:LIS 更新状态失败]:" + ex);
				return 0;
			}
			finally
			{
				this.TjDataConnection.Connection.Dispose();
				this.TjDataConnection.Connection.Close();
			}
		}
		#endregion

		#region 更新科室中各组合的结果
		public int UpdateDepartmentResults(string Medicalnumber, string DerpartCode)
		{
			string zhbh = "";
			string jcys = "";
			DateTime jcrq;

			sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
			//连接公用数据库
			TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);
			//判断数据库是否打开  
			if (!TjDataConnection.DatabaseExists())
			{
				interfaceService.Tips = "Failed to connect to the database... Please try again";
				interfaceService.Text = "警告";
				interfaceService.ShowDialog();
				this.TjDataConnection.Connection.Dispose();//释放对象
				return 0;
			}


			var tjzhbh = from tjmxb in TjDataConnection.TJ_TJJLMXB
						 join tjxj in TjDataConnection.TJ_TJXJ on
						 tjmxb.TJBH equals tjxj.TJBH
						 where tjmxb.SFZH == '1' && tjmxb.KSBM == tjxj.KSBM && tjxj.JSBZ == '1' && tjmxb.TJBH == Medicalnumber && tjmxb.KSBM == DerpartCode
						 select new
						 {
							 tjmxb.ZHBH,
							 tjmxb.JCYS,
							 tjmxb.JCRQ
						 };

			foreach (var mx in tjzhbh)
			{
				zhbh = mx.ZHBH;
				jcys = mx.JCYS;
				jcrq = (DateTime)mx.JCRQ;
			}


			var tjjlmxb = from tjjlmx in TjDataConnection.TJ_TJJLMXB
						  where tjjlmx.TJBH == Medicalnumber && !tjjlmx.JG.Contains("未检") && tjjlmx.JG != null &&
						  !(from tjxm in TjDataConnection.TJ_XMDM
							join tjzhmx in TjDataConnection.TJ_ZHMX on tjxm.XMBH equals tjzhmx.ZHBH
							where tjzhmx.ZHBH == DerpartCode
							select tjxm.XMBH).Contains(tjjlmx.XMBH)
						  select tjjlmx;

			IQueryable<TJ_TJJLMXB> tjjlmbs = from tjmxb in TjDataConnection.TJ_TJJLMXB
											 where tjmxb.TJBH == Medicalnumber && tjmxb.ZHBH == zhbh
											 && tjmxb.SFZH == '1'
											 select tjmxb;

			if (tjjlmxb.Count() >= 1)
			{
				foreach (TJ_TJJLMXB tJ_TJJLMXB in tjjlmbs)
				{
					tJ_TJJLMXB.JG = "已检";
				}
				TjDataConnection.SubmitChanges();
			}
			else
			{
				foreach (TJ_TJJLMXB tJ_TJJLMXB in tjjlmbs)
				{
					tJ_TJJLMXB.JG = "未检";
				}
				TjDataConnection.SubmitChanges();
			}
			return 1;
		}
		#endregion

	}
}
