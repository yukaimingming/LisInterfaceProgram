using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using log4net;
namespace LisInterfaceProgram
{
	class ProjectSummary
	{
		DataConnectionDataContext TjDataConnection;
		private static readonly SqlConnection sqlConnection = new SqlConnection();//数据库连接
																				  //PublicDataConnection publicData = new PublicDataConnection();
		InterfaceService interfaceService = new InterfaceService();
		LisMedicalRecords medicalRecords = new LisMedicalRecords();//体检记录表实体类
		ILog log = LogManager.GetLogger("LisInterface.Logging");//获取一个日志记录器

		#region  项目小结
		public string ProjectSumary(string Medicalnumber, string Department, string Itemcode)
		{
			string Xjtemp = string.Empty;
			string Xj = string.Empty;  //小结
			string Qtxj = string.Empty;
			string Cbzd = string.Empty;
			string Tjjg = string.Empty;  //结果 
			int Range;      //范围
			decimal tjjg;   //结果
			decimal ckxx = 0;   //参考下限
			decimal cksx = 0;   //参考上限
			string xjlx = string.Empty;  //小结类型
			string kslx = string.Empty; //科室类型

			try
			{
				sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
				//连接公用数据库
				TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);
				//判断数据库是否打开  
				if (!TjDataConnection.DatabaseExists())
				{
					interfaceService.Tips = "Failed to connect to the database... Please try again";
					interfaceService.Text = "Waring";
					interfaceService.ShowDialog();
					this.TjDataConnection.Connection.Dispose();
					return "";
				}

				IQueryable<TJ_KSDM> tJ_KSDMs = from tj_ks in TjDataConnection.TJ_KSDM
											   where tj_ks.KSBM == Department
											   select tj_ks;

				foreach (TJ_KSDM tJ_KSDM in tJ_KSDMs)
				{
					xjlx = Convert.ToString(tJ_KSDM.XJLX);
					kslx = Convert.ToString(tJ_KSDM.KSLX);
				}

				if (xjlx.Equals(2))
					return "";

				var tJ_TJJLMXBs = from tj_tjjlmxb in TjDataConnection.TJ_TJJLMXB
								  join tj_xm in TjDataConnection.TJ_XMDM on tj_tjjlmxb.XMBH equals tj_xm.XMBH
								  where tj_tjjlmxb.TJBH == Medicalnumber && tj_tjjlmxb.KSBM == Department && tj_tjjlmxb.ZHBH == Itemcode && tj_tjjlmxb.SFZH != '1'
								  orderby tj_tjjlmxb.KSBM descending
								  select new { tj_tjjlmxb, tj_xm };


				if (tJ_TJJLMXBs.Count() <= 0)
				{
					return "";
				}

				int CompleteCount = 0;
				string sfxj;
				int xh = 0;


				foreach (var tj_tjjl in tJ_TJJLMXBs)
				{
					Xjtemp = string.Empty;
					//Xj = string.Empty;  //小结
					//Qtxj = string.Empty;
					//Cbzd = string.Empty;
					//Tjjg = string.Empty;  //结果 
					//xjlx = string.Empty;  //小结类型
					//kslx = string.Empty; //科室类型


					medicalRecords.tjjg = tj_tjjl.tj_tjjlmxb.JG;  //体检结果
					medicalRecords.xmbh = tj_tjjl.tj_tjjlmxb.XMBH; //项目编号
					medicalRecords.xmmc = tj_tjjl.tj_tjjlmxb.XMMC; //项目名称
					medicalRecords.mrjg = tj_tjjl.tj_xm.MRJG;    //默认结果
					medicalRecords.szlx = Convert.ToString(tj_tjjl.tj_xm.SZLX); //数值类型
					medicalRecords.cklb = tj_tjjl.tj_xm.CKLB;     //参考类别
					medicalRecords.pgts = tj_tjjl.tj_xm.PGTS;       //偏高提示
					medicalRecords.pdts = tj_tjjl.tj_xm.PDTS;       //偏底提示
					medicalRecords.ycts = tj_tjjl.tj_tjjlmxb.YCTS;    //异常提示
					medicalRecords.cksx = (decimal)tj_tjjl.tj_xm.CKSX;   //参考上限
					medicalRecords.ckxx = (decimal)tj_tjjl.tj_xm.CKXX;        //参考下限
					medicalRecords.zdxj = Convert.ToString(tj_tjjl.tj_xm.ZDXJ);  //自动小结
					medicalRecords.xmlx = Convert.ToString(tj_tjjl.tj_xm.XMLX); //项目类型
					medicalRecords.xmdw = tj_tjjl.tj_xm.XMDW;
					medicalRecords.ckfw = tj_tjjl.tj_tjjlmxb.CKFW;


					//查询常见结果表
					string Describe = string.Empty;

					IQueryable<TJ_XMJG> tJ_XMJGs = from tjxmjg in TjDataConnection.TJ_XMJG
												   where tjxmjg.XMBH == medicalRecords.xmbh && tjxmjg.JG.IndexOf(medicalRecords.tjjg) != -1
												   select tjxmjg;

					if (tJ_XMJGs.Count() > 0)
					{
						foreach (TJ_XMJG tJ_XMJG in tJ_XMJGs)
						{
							Describe = tJ_XMJG.MS;
						}
						if (!string.IsNullOrWhiteSpace(Describe))
						{
							medicalRecords.tjjg = Describe;
						}
					}


					if (string.IsNullOrWhiteSpace(medicalRecords.tjjg))
						continue;
					if (string.IsNullOrWhiteSpace(medicalRecords.xmmc))
						medicalRecords.xmmc = string.Empty;
					if (string.IsNullOrWhiteSpace(medicalRecords.mrjg))
						medicalRecords.mrjg = string.Empty;
					if (string.IsNullOrWhiteSpace(medicalRecords.szlx))
						medicalRecords.szlx = string.Empty;
					if (string.IsNullOrWhiteSpace(medicalRecords.cklb))
						medicalRecords.cklb = string.Empty;
					if (string.IsNullOrWhiteSpace(medicalRecords.pgts))
						medicalRecords.pgts = string.Empty;
					if (string.IsNullOrWhiteSpace(medicalRecords.pdts))
						medicalRecords.pdts = string.Empty;
					if (string.IsNullOrWhiteSpace(medicalRecords.xmmc))
						medicalRecords.xmmc = "未知项目:" + medicalRecords.xmbh;
					if (string.IsNullOrWhiteSpace(medicalRecords.zdxj))
						medicalRecords.zdxj = "1";
					if (string.IsNullOrWhiteSpace(medicalRecords.xmlx))
						medicalRecords.xmlx = "0";
					if (medicalRecords.zdxj.Equals("0"))
						continue;
					if (medicalRecords.tjjg.Equals("未检") || medicalRecords.tjjg.Equals("/"))
						CompleteCount++;

					IQueryable<TJ_TJJLMXB> tJJLMXBs = from tjjlmxb in TjDataConnection.TJ_TJJLMXB
													  where tjjlmxb.TJBH == Medicalnumber && tjjlmxb.XMBH == medicalRecords.xmbh
													  select tjjlmxb;

					//如果是确定的正常，就不去比较
					if (string.IsNullOrWhiteSpace(medicalRecords.tjjg) || medicalRecords.tjjg.Equals("未检") || medicalRecords.tjjg.Equals("正常") || medicalRecords.tjjg.Equals("未见异常") || medicalRecords.tjjg.Equals("未见明显异常") || medicalRecords.tjjg.Equals("阴性") || medicalRecords.tjjg.Equals(medicalRecords.mrjg) || medicalRecords.tjjg.Equals("-"))
					{

						foreach (TJ_TJJLMXB tjitem in tJJLMXBs)
						{
							tjitem.YCBZ = '0';
						}
						try
						{
							TjDataConnection.SubmitChanges();
							continue;
						}
						catch (Exception ex)
						{
							interfaceService.Tips = "更新体检记录明细失败" + ex.Message;
							interfaceService.Text = "警告";
							interfaceService.ShowDialog();
							this.TjDataConnection.Connection.Dispose();
							return "";
						}
					}

					//判断类型
					switch (medicalRecords.szlx.ToUpper())
					{
						//字符串类型
						case "C":
							sfxj = string.Empty;

							foreach (TJ_XMJG tJ_XMJG in tJ_XMJGs)
							{
								sfxj = Convert.ToString(tJ_XMJG.SFXJ);
							}

							if (string.IsNullOrWhiteSpace(sfxj) || sfxj.Equals("1"))
							{

								foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
								{
									tJ_TJJLMXB.YCBZ = '1';

								}
								try
								{
									TjDataConnection.SubmitChanges();
									xh++;
									Xjtemp = medicalRecords.xmmc + "：" + medicalRecords.tjjg + "；";
								}
								catch (Exception ex)
								{
									interfaceService.Tips = "更新体检记录明细失败" + ex.Message;
									interfaceService.Text = "警告";
									interfaceService.ShowDialog();
									this.TjDataConnection.Connection.Dispose();
									return "";
								}
							}
							break;

						//数值类型
						case "N":
							Tjjg = medicalRecords.tjjg;
							if (!PublicDataConnection.IsNumeric(Tjjg))
							{
								Range = Tjjg.IndexOf("<");
								if (Range > 0)
								{
									Tjjg = Tjjg.Substring(Range + 1).Trim();
									Tjjg = Convert.ToString((Convert.ToDouble(Tjjg) - 0.0001));
								}

								Range = Tjjg.IndexOf(">");
								if (Range > 0)
								{
									Tjjg = Tjjg.Substring(Range + 1).Trim();
									Tjjg = Convert.ToString((Convert.ToDouble(Tjjg) + 0.0001));
								}

								Range = Tjjg.IndexOf("-");
								if (Range > 0)
								{
									string start = Tjjg.Substring(1, Range + 1);
									string end = Tjjg.Substring(Range + 1);
									//String(Double(ls_start) + (Double(ls_end) - Double(ls_start) - 0.00001))
									Tjjg = Convert.ToString((Convert.ToDouble(start) + Convert.ToDouble(end) - (Convert.ToDouble(start) - 0.0001)));
								}
							}

							//任是汉字时
							if (!PublicDataConnection.IsNumeric(Tjjg))
							{
								sfxj = string.Empty;

								foreach (TJ_XMJG tJ_XMJG in tJ_XMJGs)
								{
									sfxj = Convert.ToString(tJ_XMJG.SFXJ);
								}

								//IQueryable<TJ_TJJLMXB> tjjl = from tjjlmxb in TjDataConnection.TJ_TJJLMXB
								//								  where tjjlmxb.TJBH == Medicalnumber && tjjlmxb.XMBH == medicalRecords.xmbh
								//								  select tjjlmxb;

								if (string.IsNullOrWhiteSpace(sfxj) || sfxj.Equals("1"))
								{

									foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
									{
										tJ_TJJLMXB.YCBZ = '1';
										tJ_TJJLMXB.YCTS = "";
									}
									try
									{
										TjDataConnection.SubmitChanges();
										xh++;
										Xjtemp = medicalRecords.xmmc + medicalRecords.tjjg + ";";
									}
									catch (Exception ex)
									{
										interfaceService.Tips = "更新体检记录明细失败" + ex.Message;
										interfaceService.Text = "警告";
										interfaceService.ShowDialog();
										this.TjDataConnection.Connection.Dispose();
										return "";
									}
								}
								else
								{
									foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
									{
										tJ_TJJLMXB.YCBZ = '0';
										tJ_TJJLMXB.YCTS = "";
										TjDataConnection.SubmitChanges();
										continue;
									}
								}
							}
							else
							{
								tjjg = Convert.ToDecimal(Tjjg);
								if (string.IsNullOrWhiteSpace(tjjg.ToString()))
									tjjg = 0;
								switch (medicalRecords.cklb)
								{
									case "X-Y":
										if (tjjg < medicalRecords.ckxx)
										{
											xh += 1;
											Xjtemp = medicalRecords.xmmc + medicalRecords.pdts + "；";
											foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
											{
												tJ_TJJLMXB.YCBZ = '1';
												tJ_TJJLMXB.YCTS = medicalRecords.pdts;
												TjDataConnection.SubmitChanges();
											}
										}
										else if (tjjg > medicalRecords.cksx)
										{
											xh += 1;
											Xjtemp = medicalRecords.xmmc + medicalRecords.pgts + "；";
											foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
											{
												tJ_TJJLMXB.YCBZ = '1';
												tJ_TJJLMXB.YCTS = medicalRecords.pgts;
												TjDataConnection.SubmitChanges();
											}
										}
										else
										{
											if (Department.Equals("41"))
											{
												medicalRecords.ycts = "阴性";
											}
											else
											{
												medicalRecords.ycts = "";
											}

											foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
											{
												tJ_TJJLMXB.YCBZ = '0';
												tJ_TJJLMXB.YCTS = medicalRecords.ycts;
												TjDataConnection.SubmitChanges();
												continue;
											}
										}
										break;
									case ">X":
										Range = medicalRecords.ckfw.IndexOf(">");
										if (Range > 0)
										{
											ckxx = Convert.ToDecimal(medicalRecords.ckfw.Substring(Range + 1, medicalRecords.ckfw.Length));
											if (PublicDataConnection.IsNumeric(ckxx.ToString()))
											{
												medicalRecords.ckxx = Convert.ToDecimal(ckxx);
											}
										}

										if (tjjg <= ckxx)
										{
											xh += 1;
											Xjtemp = medicalRecords.xmmc + medicalRecords.pdts + "；";
											foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
											{
												tJ_TJJLMXB.YCBZ = '1';
												tJ_TJJLMXB.YCTS = medicalRecords.pdts;
												TjDataConnection.SubmitChanges();
												continue;
											}
										}
										else
										{
											if (Department.Equals("41"))
											{
												medicalRecords.ycts = "阴性";
											}
											else
											{
												medicalRecords.ycts = "";
											}

											foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
											{
												tJ_TJJLMXB.YCBZ = '0';
												tJ_TJJLMXB.YCTS = medicalRecords.ycts;
												TjDataConnection.SubmitChanges();
												continue;
											}
										}
										break;

									case "<Y":
										Range = medicalRecords.ckfw.IndexOf("<");
										if (Range > 0)
										{
											cksx = Convert.ToDecimal(medicalRecords.ckfw.Substring(Range + 1, medicalRecords.ckfw.Length));
											if (PublicDataConnection.IsNumeric(cksx.ToString()))
											{
												medicalRecords.cksx = Convert.ToDecimal(cksx);
											}
										}

										if (tjjg >= cksx)
										{
											xh += 1;
											Xjtemp = medicalRecords.xmmc + medicalRecords.pgts + "；";
											foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
											{
												tJ_TJJLMXB.YCBZ = '1';
												tJ_TJJLMXB.YCTS = medicalRecords.pgts;
												TjDataConnection.SubmitChanges();
												continue;
											}
										}
										else
										{
											if (Department.Equals("41"))
											{
												medicalRecords.ycts = "阴性";
											}
											else
											{
												medicalRecords.ycts = "";
											}

											foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
											{
												tJ_TJJLMXB.YCBZ = '0';
												tJ_TJJLMXB.YCTS = medicalRecords.ycts;
												TjDataConnection.SubmitChanges();
												continue;
											}
										}
										break;
									case "其它":
										if (string.IsNullOrWhiteSpace(medicalRecords.ycts) || medicalRecords.ycts.Equals("未见异常") || medicalRecords.ycts.Equals("正常"))
										{
											foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
											{
												tJ_TJJLMXB.YCBZ = '0';
												tJ_TJJLMXB.YCTS = "未见异常";
												TjDataConnection.SubmitChanges();
												continue;
											}
										}
										else
										{
											xh += 1;
											Xjtemp = medicalRecords.xmmc + medicalRecords.pgts + "；";
											foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXBs)
											{
												tJ_TJJLMXB.YCBZ = '1';
												tJ_TJJLMXB.YCTS = medicalRecords.ycts;
												TjDataConnection.SubmitChanges();
											}
										}
										break;
								}
							}
							break;
					}

					switch (medicalRecords.xmlx)
					{
						case "0":
							Xj = Xj + Xjtemp;
							break;
						case "1":
							Qtxj += medicalRecords.xmmc + "：" + medicalRecords.tjjg + "。" + "\r\n";
							break;
						case "2":
							Cbzd += medicalRecords.xmmc + "：" + medicalRecords.tjjg + "。" + "\r\n";
							break;
					}
				}

				if (tJ_TJJLMXBs.Count().Equals(CompleteCount))
					return "未检";

				//if (kslx.Equals("1") || kslx.Equals("2"))
				//{
				//	if (Xj.IndexOf("；")>0)
				//	{
				//		Xj = Xj.Substring(Xj.Length - 2) + "。";
				//	}
				//}

				if (kslx.Equals("1") && !string.IsNullOrWhiteSpace(kslx))
				{
					Xj = Xj + "\r\n";
				}

				Xj = Qtxj + Xj + Cbzd;
				if (string.IsNullOrWhiteSpace(Xj))
				{
					IQueryable<TJ_KSDM> tJ_KSDMs1 = from tjks in TjDataConnection.TJ_KSDM
													where tjks.KSBM == Department
													select tjks;
					foreach (TJ_KSDM tJ_KSDM in tJ_KSDMs1)
					{
						Xj = tJ_KSDM.XJXX;
					}
					if (string.IsNullOrWhiteSpace(Xj))
						Xj = "";
				}

				return Xj;

			}
			catch (Exception ex)
			{
				log.Info("[Interface:PACS 获取体检信息失败]:" + ex.Message);
				return "";
			}
			finally
			{
				this.TjDataConnection.Connection.Dispose();
				this.TjDataConnection.Connection.Close();
			}
		}
		#endregion
	}
}
