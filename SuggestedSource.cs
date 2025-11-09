using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace LisInterfaceProgram
{
	class SuggestedSource
	{
		DataConnectionDataContext TjDataConnection;
		private static readonly SqlConnection sqlConnection = new SqlConnection();//数据库连接
																				  //PublicDataConnection publicData = new PublicDataConnection();
		InterfaceService interfaceService = new InterfaceService();
		ILog log = LogManager.GetLogger("LisInterface.Logging");//获取一个日志记录器

		#region 获取小结建议内容
		public string GetSuggestions(string Medicalnumber, string Department, string Itemcode, string Summary)
		{
			string jbmc = string.Empty;
			string xmjy = string.Empty;
			string jbbh = string.Empty;
			string name = string.Empty;
			int i;
			int jlxh;


			sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
			//连接公用数据库
			TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);
			//判断数据库是否打开  
			if (!TjDataConnection.DatabaseExists())
			{
				interfaceService.Tips = "Failed to connect to the database... Please try again";
				interfaceService.Text = "警告";
				interfaceService.ShowDialog();
				this.TjDataConnection.Connection.Dispose();
				return "";
			}

			IQueryable<TJ_JBQK> tJ_JBQKs = from tjjbqk in TjDataConnection.TJ_JBQK
										   where tjjbqk.TJBH == Medicalnumber && tjjbqk.KSBM == Department && tjjbqk.ZHBH == Itemcode
										   select tjjbqk;
			try
			{

				if (tJ_JBQKs.Count() > 0)
				{
					try
					{
						TjDataConnection.TJ_JBQK.DeleteOnSubmit(tJ_JBQKs.First());
						TjDataConnection.SubmitChanges();
					}
					catch (Exception ex)
					{
						interfaceService.Tips = ex.Message;
						interfaceService.Text = "警告";
						interfaceService.ShowDialog();
						this.TjDataConnection.Connection.Dispose();
						return "";
					}
				}


				IQueryable<TJ_SUGGESTION> tJ_SUGGESTIONs = from suggestions in TjDataConnection.TJ_SUGGESTION
														   where suggestions.KSBM == Department
														   select suggestions;

				foreach (TJ_SUGGESTION tJ_SUGGESTION in tJ_SUGGESTIONs)
				{
					jbmc = tJ_SUGGESTION.MC;
					//xmjy = tJ_SUGGESTION.JYNR;
					jbbh = tJ_SUGGESTION.JBBH;

					//JyIndex = Summary.Contains(jbmc);

					if (name.IndexOf(jbmc) > 0)
						continue;

					//匹配疾病名称
					if (Summary.Contains(jbmc))
					{
						name = name + "," + jbmc;
						i = CheckDiseaseCode(jbbh, jbmc, out string jbxx, Medicalnumber);   //判断疾病编号是否存在

						if (i > 0)
						{
							//获取疾病表最大值
							jlxh = GetJbqkId();

							if (jlxh.Equals(-1))
							{
								interfaceService.Tips = "获取主键最大值时系统出现异常，请与管理员联系！";
								interfaceService.Text = "警告";
								interfaceService.ShowDialog();
								return "";
							}

							//并非疾病或异常而只用于统计,所以不给建议
							if (i.Equals(9))
							{
								TJ_JBQK tJ_JBQK = new TJ_JBQK
								{
									JLXH = jlxh,
									TJBH = Medicalnumber,
									JBBM = jbbh,
									JBMC = jbmc,
									KSBM = Department,
									SFJB = '9',
									JYNR = jbxx,
									ZHBH = Itemcode,
								};

								TjDataConnection.TJ_JBQK.InsertOnSubmit(tJ_JBQK);
								TjDataConnection.SubmitChanges();

								if (TjDataConnection.TJ_JBQK.Count<TJ_JBQK>() > 0)
								{
									log.Info("Interface:更新疾病情况成功:" + Medicalnumber);
								}
							}
							else
							{
								TJ_JBQK tJ_JBQK = new TJ_JBQK
								{
									JLXH = jlxh,
									TJBH = Medicalnumber,
									JBBM = jbbh,
									JBMC = jbmc,
									KSBM = Department,
									SFJB = Convert.ToChar(Convert.ToString(i)),
									JYNR = jbxx,
									ZHBH = Itemcode,
								};

								//获取建议
								xmjy += "[" + jbmc + "]" + "\r\n" + jbxx + "\r\n" + "\r\n";


								TjDataConnection.TJ_JBQK.InsertOnSubmit(tJ_JBQK);
								TjDataConnection.SubmitChanges();

								if (TjDataConnection.TJ_JBQK.Count<TJ_JBQK>() > 0)
								{
									log.Info("[Interface:更新疾病情况成功]" + Medicalnumber);
								}
							}

						}

					}

				}
				return xmjy;
			}
			catch (Exception ex)
			{
				log.Debug("[Interface:更新诊断建议失败]" + ex.Message);
				return "";
			}
		}
		#endregion

		#region 检查疾病编号是否有效返回-1 无效，1 疾病 2异常 3提示 9其它  
		public int CheckDiseaseCode(string jbbh, string jbmc, out string jbxx, string tjbh)
		{

			string sfjb = string.Empty;
			jbxx = string.Empty;

			IQueryable<TJ_SUGGESTION> sUGGESTIONs = from sugges in TjDataConnection.TJ_SUGGESTION
													where sugges.JBBH == jbbh
													select sugges;

			if (sUGGESTIONs.Count() <= 0)
				return -1;

			//检查是否已经有该疾病
			IQueryable<TJ_JBQK> jbqk = from tjjbqk in TjDataConnection.TJ_JBQK
									   where tjjbqk.JBBM == jbbh && tjjbqk.TJBH == tjbh
									   select tjjbqk;

			if (jbqk.Count() > 0)
				return -1;

			foreach (TJ_SUGGESTION tJ_SUGGESTION in sUGGESTIONs)
			{
				jbmc = tJ_SUGGESTION.MC;
				jbxx = tJ_SUGGESTION.JYNR;
				sfjb = Convert.ToString(tJ_SUGGESTION.SFJB);
			}

			if (string.IsNullOrWhiteSpace(jbmc))
				jbmc = string.Empty;
			if (string.IsNullOrWhiteSpace(jbxx))
				jbxx = string.Empty;
			if (string.IsNullOrWhiteSpace(sfjb))
				sfjb = "2";   //异常

			return Convert.ToInt32(sfjb);
		}
		#endregion

		#region 获取疾病编号 
		public int GetJbqkId()
		{
			int Jlxh = 0;
			int Value = 0;
			int ll_Retry = 0;

		//查询最大ID
		lable:
			var tJ_JBQKs = (from tjjbqk in TjDataConnection.TJ_JBQK
							select new { Jlxh = tjjbqk.JLXH }).Max(a => a.Jlxh);

			Jlxh = Convert.ToInt32(tJ_JBQKs);

			if (Jlxh > 0)
			{
				Value = Jlxh + 1;
				return Value;
			}
			else
			{
				if (string.IsNullOrWhiteSpace(Jlxh.ToString()))
				{
					Value = 1;
				}
				else
				{
					ll_Retry++;
					if (ll_Retry >= 3)
					{
						this.TjDataConnection.Connection.Dispose();
						return -1;
					}
					else
					{
						this.TjDataConnection.Connection.Dispose();
						goto lable;
					}
				}
			}
			return Jlxh;
		}
		#endregion
	}
}
