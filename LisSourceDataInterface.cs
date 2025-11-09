using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Text.RegularExpressions;
using log4net;


namespace LisInterfaceProgram
{

	class LisSourceDataInterface
	{
		DataConnectionDataContext TjDataConnection;   //配置LINQ连接
		DataConnectionDataContext LisDataConnection;
		private static readonly SqlConnection sqlConnection = new SqlConnection();//数据库连接
		InterfaceService interfaceService = new InterfaceService();
		MedicalInformation medicalInformation = new MedicalInformation();
		ILog log = LogManager.GetLogger("LisInterface.Logging");//获取一个日志记录器
																//PublicDataConnection publicData = new PublicDataConnection();
		string Sfsh = string.Empty, Sfdz = string.Empty, Flag = "0";//是否审核,是否有对照
		int Rowcount = 0;
		string tjjyly;

		#region 获取体检信息
		public void GetLisMedicalData()
		{
			try
			{
				//连接体检数据库
				//new SqlConnection(ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString);
				sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
				//连接公用数据库
				TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);
				//连接检验数据库
				sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.LisConnectionString"].ConnectionString;
				//连接公用数据库
				LisDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);
				//判断数据库是否打开  
				if (!TjDataConnection.DatabaseExists() || !LisDataConnection.DatabaseExists())
				{
					interfaceService.Tips = "Failed to connect to the database... Please try again";
					interfaceService.Text = "Waring";
					interfaceService.ShowDialog();
					this.TjDataConnection.Connection.Dispose();
					return;
				}

				// Get the source of the physical examination data
				IQueryable<v_GetMedicalInformation> v_GetMedicals = from v_getmedicals in TjDataConnection.v_GetMedicalInformation
																		//where v_getmedicals.TJBH == "201710190002"
																	orderby v_getmedicals.TJBH descending
																	select v_getmedicals;

				//获取体检记录get the rows of the medical
				if (v_GetMedicals.Count() <= 0)
				{
					return;
				}

				foreach (v_GetMedicalInformation v_Get in v_GetMedicals)
				{
					medicalInformation.Medicalnumber = v_Get.TJBH;
					log.Info("[Interface:LIS 正在接收体检编号]:" + medicalInformation.Medicalnumber + " 姓名：" + medicalInformation.Detailname);

					//查询检验结果视图
					//标准LIS接口
					IQueryable<VI_TJ_RESULT> vI_TJ_RESULTs = from vi_tj_result in LisDataConnection.VI_TJ_RESULT
															 where vi_tj_result.TJBH == medicalInformation.Medicalnumber
															 select vi_tj_result;

					//瑞美LIS视图接口
					//IQueryable<v_tj_jyjgb> vI_TJ_RESULTs = from vi_tj_result in LisDataConnection.v_tj_jyjgb
					//									   where vi_tj_result.DJLSH == medicalInformation.Medicalnumber
					//										 select vi_tj_result;

					if (vI_TJ_RESULTs.Count() <= 0)
					{
						continue;
					}

					//查询项目
					GetInspectionInformation(medicalInformation.Medicalnumber);
				}
				log.Debug("[Interface:LIS 待完成接收体检人数]:" + v_GetMedicals.Count());
			}
			catch (Exception ex)
			{
				interfaceService.Tips = ex.Message;
				interfaceService.Text = "Waring";
				interfaceService.ShowDialog();
				log.Info("[Interface:LIS 获取体检信息失败]:" + ex.Message+ex.StackTrace);
				this.TjDataConnection.Connection.Dispose();
				return;
			}
			finally
			{
				this.TjDataConnection.Connection.Dispose();
				this.LisDataConnection.Connection.Dispose();
				this.TjDataConnection.Connection.Close();
				this.LisDataConnection.Connection.Close();
			}
		}
		#endregion

		#region	获取未小结项目
		public void GetInspectionInformation(string Medicalnumber)
		{
			try
			{
				//获取检验项目
				IQueryable<v_GetProjectInformation> v_GetProjects = from v_getprojects in TjDataConnection.v_GetProjectInformation
																	where v_getprojects.TJBH == Medicalnumber
																	orderby v_getprojects.KSBM ascending
																	select v_getprojects;

				foreach (v_GetProjectInformation v_Get in v_GetProjects)
				{
					medicalInformation.Department = v_Get.KSBM; //科室
					medicalInformation.Itemcode = v_Get.ZHBH;//组合编码
					medicalInformation.Projectname = v_Get.XMMC;//组合名称

					//接收结果 
					ReceiveTheResults(Medicalnumber, medicalInformation.Department, medicalInformation.Itemcode);

				}
			}
			catch (Exception ex)
			{
				interfaceService.Tips = ex.Message;
				interfaceService.Text = "Waring";
				interfaceService.ShowDialog();
				this.TjDataConnection.Connection.Dispose();
				return;
			}
		}
		#endregion

		#region 获取LIS信息项目编码、科室信息
		public string ReceiveTheResults(string Medicalnumber, string Department, string ItemCode)
		{
			//int RowCount = 0;

			//获取体检记录明细
			IQueryable<TJ_TJJLMXB> tJJLMXBs = from V_Getdetails in TjDataConnection.TJ_TJJLMXB
											  where V_Getdetails.TJBH == Medicalnumber && V_Getdetails.KSBM == Department && V_Getdetails.ZHBH == ItemCode && V_Getdetails.SFZH == '0'
											  orderby V_Getdetails.ZHSX ascending
											  select V_Getdetails;

			foreach (TJ_TJJLMXB v_GetMedical in tJJLMXBs)
			{
				medicalInformation.Itemnumber = v_GetMedical.XMBH; //明细编码
				medicalInformation.Detailname = v_GetMedical.XMMC;  //明细名称
				medicalInformation.Itemcode = v_GetMedical.ZHBH;   //组合编码


				//查找在哪个仪器上的检验项目
				IQueryable<LIS_JYXM> lisjyxm = from v_controls in TjDataConnection.LIS_JYXM
											   where v_controls.TJXMBH == medicalInformation.Itemnumber && v_controls.FLAG == "1"
											   select v_controls;


				//IEnumerable<v_ControlProject> v_Controls = dataConnection.ExecuteQuery<v_ControlProject>(" SELECT LIS_JYXM.ID,LIS_JYXM.TJXMBH,LIS_JYXM.YQID,LIS_JYXM.YQMC,LIS_JYXM.XMXH,LIS_JYXM.XMDM,LIS_JYXM.XMMC,LIS_JYXM.XMDW,LIS_JYXM.FLAG FROM LIS_JYXM  WHERE (LIS_JYXM.TJXMBH ={0}) and ( LIS_JYXM.FLAG ={1}) ", medicalInformation.Itemnumber1, "1");
				if (lisjyxm.Count() <= 0)
				{
					Sfdz = "N";
					continue;
				}


				//获取项目对照信息
				foreach (LIS_JYXM v_Control in lisjyxm)
				{
					Sfsh = "Y";
					medicalInformation.ControlCode = v_Control.XMDM;//lis编码

					//查找对照是否存在视图
					if (medicalInformation.ControlCode.IndexOf('\\') > 0)
					{
						foreach (var Controlcode in medicalInformation.ControlCode.Split('\\'))
						{
							if (!string.IsNullOrWhiteSpace(Controlcode))
								medicalInformation.ControlCode = Controlcode;

							//检验结果视图
							var vI_TJ_RESULT = from vi_tj_result in LisDataConnection.VI_TJ_RESULT
																	where vi_tj_result.TJBH == Medicalnumber && vi_tj_result.XMXH.Contains(medicalInformation.ControlCode)
																	select vi_tj_result;


							//foreach (VI_TJ_RESULT v_lisresult in vI_TJ_RESULT)
							//{
							//	if (medicalInformation.ControlCode.Equals(v_lisresult.XMXH))
							//	{
							//		goto ToLisRsults;
							//	}
							//}
							if (vI_TJ_RESULT.Count() > 0)
							{
								goto ToLisRsults;
							}
						}
					}
					else
					{
						//检验结果视图
						var vI_TJ_RESULT = from vi_tj_result in LisDataConnection.VI_TJ_RESULT
																where vi_tj_result.TJBH == Medicalnumber && vi_tj_result.XMXH.Contains(medicalInformation.ControlCode)
																select vi_tj_result;



						foreach (VI_TJ_RESULT v_lisresult in vI_TJ_RESULT)
						{
							if (medicalInformation.ControlCode.Equals(v_lisresult.XMXH))
							{
								goto ToLisRsults;
							}
						}
					}

				ToLisRsults:
					//检验结果视图
					IQueryable<VI_TJ_RESULT> vI_TJ_RESULTs = from vi_tj_result in LisDataConnection.VI_TJ_RESULT
															 where vi_tj_result.TJBH == Medicalnumber && vi_tj_result.XMXH == medicalInformation.ControlCode
															 select vi_tj_result;
					//取检验结果
					foreach (VI_TJ_RESULT v_lisresult in vI_TJ_RESULTs)
					{
						medicalInformation.Results = v_lisresult.XMJG;//项目结果 
						medicalInformation.Range = v_lisresult.CKZ; //参考范围
						medicalInformation.Projectunit = v_lisresult.XMDW;    //单位
						medicalInformation.Tips = v_lisresult.GDBJ;    //高低提示

						//高低值转换
						//if (medicalInformation.Tips.Equals("2"))
						//if (medicalInformation.Tips.Equals("1"))
						//	medicalInformation.Tips = "↓";
						//if (medicalInformation.Tips.Equals("↑"))
						//	medicalInformation.Tips = "偏高";
						//if (medicalInformation.Tips.Equals("↓"))
						//	medicalInformation.Tips = "偏低";

						switch (medicalInformation.Tips.Trim())
						{
							case "2":
								medicalInformation.Tips = "偏高";
								break;
							case "1":
								medicalInformation.Tips = "偏低";
								break;
							case "↑":
								medicalInformation.Tips = "偏高";
								break;
							case "↓":
								medicalInformation.Tips = "偏低";
								break;
							case "PP":
								medicalInformation.Tips = medicalInformation.Results;
								break;
							case "P":
								medicalInformation.Tips = medicalInformation.Results;
								break;
							case "Q":
								medicalInformation.Tips = medicalInformation.Results;
								break;
							case "L":
								medicalInformation.Tips = "偏低";
								break;
							case "LL":
								medicalInformation.Tips = "非常低";
								break;
							case "HH":
								medicalInformation.Tips = "非常高";
								break;
							case "H":
								medicalInformation.Tips = "偏高";
								break;
							case "M":
							case "N":
								medicalInformation.Tips = string.Empty;
								break;
						}

						//参考值特殊符号判断 
						int RangeCount = 0;
						if (!string.IsNullOrWhiteSpace(medicalInformation.Range))
						{
							//判断下是否有带括号"("的参考值信息
							RangeCount = medicalInformation.Range.IndexOf("(");
							if (RangeCount > 0)
							{
								medicalInformation.Range = medicalInformation.Range.Replace("(", "");
							}
							else
							{
								RangeCount = medicalInformation.Range.IndexOf("（");
								if (RangeCount > 0)
								{
									medicalInformation.Range = medicalInformation.Range.Replace("（", "");
								}
							}
						}
						//参考范围
						string Range = "";
						//0.1-2
						RangeCount = medicalInformation.Range.IndexOf("-");
						if (RangeCount > 0)
						{
							string Lowvalue = medicalInformation.Range.Split('-')[0]; //最低值
							string Highvalue = medicalInformation.Range.Split('-')[1]; //最高值
							Range = UpdateRange(medicalInformation.Itemnumber, Lowvalue, Highvalue, medicalInformation.Projectunit);  //更新参考范围
						}

						RangeCount = medicalInformation.Range.IndexOf("～");
						if (RangeCount > 0)
						{
							string Lowvalue = medicalInformation.Range.Split('～')[0]; //最低值
							string Highvalue = medicalInformation.Range.Split('～')[1]; //最高值
							Range = UpdateRange(medicalInformation.Itemnumber, Lowvalue, Highvalue, medicalInformation.Projectunit); //更新参考范围
						}

						//异常标志
						string ExceptionFlag = "0";
						if (!string.IsNullOrWhiteSpace(medicalInformation.Tips))
						{
							ExceptionFlag = "1";
						}

						//获取体检记录明细
						IQueryable<TJ_TJJLMXB> tJJLMXB = from V_Getdetails in TjDataConnection.TJ_TJJLMXB
														 where V_Getdetails.TJBH == Medicalnumber && V_Getdetails.KSBM == Department && V_Getdetails.ZHBH == ItemCode && V_Getdetails.SFZH == '0' && V_Getdetails.XMBH == medicalInformation.Itemnumber
														 orderby V_Getdetails.ZHSX ascending
														 select V_Getdetails;


						if (tJJLMXB.Count() > 0)
						{
							foreach (TJ_TJJLMXB tJ_TJJLMXB in tJJLMXB)
							{
								tJ_TJJLMXB.JG = medicalInformation.Results;  //结果 
								tJ_TJJLMXB.XMDW = medicalInformation.Projectunit;    //项目单位
								tJ_TJJLMXB.YCTS = medicalInformation.Tips;   //异常提示
								tJ_TJJLMXB.CKFW = medicalInformation.Range;  //参考范围
								tJ_TJJLMXB.YCBZ = Convert.ToChar(ExceptionFlag);  //异常标志
								medicalInformation.InspectionDate = (DateTime)v_lisresult.SHRQ; //检验日期
								medicalInformation.ReviewDoctor = v_lisresult.JYYS;//审核医生
								medicalInformation.ApprovalDate = (DateTime)v_lisresult.SHRQ; //审核日期
							}
							// Submit the changes to the database.
							try
							{
								if (TjDataConnection.TJ_TJJLMXB.Count<TJ_TJJLMXB>() > 0)
								{
									TjDataConnection.SubmitChanges();
									//log.Info("[Interface:LIS Update Results Success]：" + medicalInformation.Medicalnumber + "/" + medicalInformation.Detailname);
									//return str_flag;
								}
							}
							catch (Exception ex)
							{
								interfaceService.Tips = "更新体检记录表失败" + ex.Message;
								interfaceService.Text = "Waring";
								interfaceService.ShowDialog();
								return Flag;
								// Provide for exceptions.
							}
						}

						//更新检查医生
						//更新体检记录明细表
						IEnumerable<TJ_TJJLMXB> tJ_TJJLMXBs = from tj_jlmx in TjDataConnection.TJ_TJJLMXB
															  where tj_jlmx.TJBH == Medicalnumber && tj_jlmx.XMBH == medicalInformation.Itemcode
															  select tj_jlmx;
						if (tJ_TJJLMXBs.Count() > 0)
						{
							foreach (TJ_TJJLMXB tjjlmxb in tJ_TJJLMXBs)
							{
								tjjlmxb.JCYS = v_lisresult.JYYS; //检验医生(编号)
							}
							try
							{
								TjDataConnection.SubmitChanges();
								if (TjDataConnection.TJ_TJJLMXB.Count<TJ_TJJLMXB>() > 0)
								{
									log.Info("[Interface:LIS 完成接收体检人员]:" + medicalInformation.Medicalnumber + " 项目:" + medicalInformation.Detailname + "[Success]");
									Rowcount++;
								}

								//log.Info("[Interface:LIS Update Results Success]：" + medicalInformation.Medicalnumber + "/" + medicalInformation.Detailname);
								//return str_flag;
							}
							catch (Exception ex)
							{
								interfaceService.Tips = "更新体检记录表失败" + ex.Message;
								interfaceService.Text = "Waring";
								interfaceService.ShowDialog();
								return Flag;
								// Provide for exceptions.
							}

						}
					}
				}
			}

			//没有初始化对照
			if (Sfdz.Equals("N"))
			{
				Flag = "3";
				return Flag;
			}
			//LIS中没有审核
			if (Sfsh.Equals("N"))
			{
				Flag = "3";
				return Flag;
			}
			//科室检验项目没有完全接收到，有部分没有接收到时 
			//若接收到0项数据时，不小结，只要多于0项时才小结
			if (Rowcount <= 0)
			{
				Flag = "3";
				return Flag;
			}
			if (tJJLMXBs.Count() > Rowcount && Rowcount > 0)
			{
				Flag = "2";
			}
			if (tJJLMXBs.Count() == Rowcount)
			{
				Flag = "1";
			}

			if (Flag.Equals("1"))
			{
				//小结
				medicalInformation.Summary = new ProjectSummary().ProjectSumary(Medicalnumber, Department, ItemCode);

				// 体检建议来源
				IQueryable<TJ_XMDM> tJ_XMDMs = from tjxmdm in TjDataConnection.TJ_XMDM
											   where tjxmdm.XMBH == ItemCode
											   select tjxmdm;

				foreach (TJ_XMDM tJ_XMDM in tJ_XMDMs)
				{
					tjjyly = Convert.ToString(tJ_XMDM.XMJYLY);
				}

				if (tjjyly.Equals("1"))
				{
					//获取疾病建议
					medicalInformation.Suggestions = new SuggestedSource().GetSuggestions(Medicalnumber, Department, ItemCode, medicalInformation.Summary);
				}

				IQueryable<TJ_TJXJ> tjxj = from tjxjb in TjDataConnection.TJ_TJXJ
										   where tjxjb.TJBH == medicalInformation.Medicalnumber && tjxjb.KSBM == Department && tjxjb.ZHBH == ItemCode
										   select tjxjb;

				if (tjxj.Count() > 0)
				{

					foreach (TJ_TJXJ tjxjb in tjxj)
					{
						tjxjb.JSBZ = '1';
						tjxjb.XJ = medicalInformation.Summary;  //小结 
						tjxjb.JY = medicalInformation.Suggestions;     //建议内容
						tjxjb.XJYS = medicalInformation.ReviewDoctor;   //小结 医生
						tjxjb.XJRQ = medicalInformation.ApprovalDate;   //检查日期
						tjxjb.SHYS = medicalInformation.ReviewDoctor;   //审核医生
						tjxjb.SHRQ = medicalInformation.ApprovalDate;    //审核日期
					}
					try
					{
						TjDataConnection.SubmitChanges();
						if (TjDataConnection.TJ_TJXJ.Count<TJ_TJXJ>() > 0)
						{
							log.Info("[Interface:LIS 更新小结成功]:" + Medicalnumber);
						}
					}
					catch (Exception)
					{
						Flag = "3";
						return Flag;
					}
				}
				//更新体检状态
				new UpdateStatus().UpdateTjStatus(medicalInformation.Medicalnumber);
				//更新科室中各组合的结果
				new UpdateStatus().UpdateDepartmentResults(medicalInformation.Medicalnumber, medicalInformation.Department);

			}

			return Flag;
		}
		#endregion

		#region 更新参考范围
		public string UpdateRange(string Itemnumber, string Lowvalue, string Highvalue, string Unit)
		{
			string Szlx = string.Empty; //数值类型
			string Cklb = string.Empty;   //参考类别
			double Ckxx;    //参考下限
			double Cksx;   //参考上限
			string Pgts = string.Empty;    //偏高提示
			string Pdts = string.Empty;   //偏低提示
			string Mrjg = string.Empty; //默认结果
			string Range = string.Empty; //参考范围
			try
			{
				if (string.IsNullOrWhiteSpace(Lowvalue))
				{
					return "";
				}

				if (PublicDataConnection.IsNumeric(Lowvalue.Substring(1)) && PublicDataConnection.IsNumeric(Highvalue.Substring(1)))
				{
					Szlx = "N";
					Cklb = "X-Y";
					Ckxx = Convert.ToDouble(Lowvalue);
					Cksx = Convert.ToDouble(Highvalue);
					Pgts = "↑";
					Pdts = "↓";
					Mrjg = null;
					Range = Lowvalue + '-' + Highvalue;
				}
				else if (Lowvalue.Substring(1) == "<")
				{
					Szlx = "N";
					Cklb = "<Y";
					Ckxx = Convert.ToDouble(0);
					Cksx = Convert.ToDouble(Lowvalue.Substring(2));
					Pgts = "↑";
					//Pdts = "↓";
					Mrjg = null;
					Range = Lowvalue;

				}
				else if (Lowvalue.Substring(1) == ">")
				{
					Szlx = "N";
					Cklb = ">X";
					Ckxx = Convert.ToDouble(Lowvalue.Substring(2));
					Cksx = Convert.ToDouble(0);
					//Pgts = "↑";
					Pdts = "↓";
					Mrjg = null;
					Range = Lowvalue;
				}
				else
				{
					Szlx = "C";
					Cklb = "字符串";
					Ckxx = Convert.ToDouble(0);
					Cksx = Convert.ToDouble(0);
					Pgts = null;
					Pdts = null;
					Mrjg = Lowvalue;
					Range = "";
				}

				IQueryable<TJ_XMDM> tJ_XMDMs = from tj_xm in TjDataConnection.TJ_XMDM
											   where tj_xm.XMBH == Itemnumber
											   select tj_xm;

				if (tJ_XMDMs.Count() > 0)
				{
					foreach (TJ_XMDM tJ_XMDM in tJ_XMDMs)
					{
						tJ_XMDM.SZLX = Convert.ToChar(Szlx);
						tJ_XMDM.MRJG = Mrjg;
						tJ_XMDM.CKLB = Cklb;
						tJ_XMDM.CKSX = Convert.ToDecimal(Cksx);
						tJ_XMDM.CKXX = Convert.ToDecimal(Ckxx);
						//tJ_XMDM.PGTS = Pgts;
						//tJ_XMDM.PDTS = Pdts;
						tJ_XMDM.XMDW = Unit;
					}
					try
					{
						TjDataConnection.SubmitChanges(); //提交更新

						if (TjDataConnection.TJ_XMDM.Count<TJ_XMDM>() > 0)
						{
							log.Info("[Interface:更新参考范围]:" + Itemnumber);
						}

					}
					catch (Exception ex)
					{
						interfaceService.Tips = "更新参考范围失败" + ex.Message;
						interfaceService.Text = "Warning";
						interfaceService.ShowDialog();
						this.TjDataConnection.Connection.Dispose();
						return "";
					}
				}
			}
			catch (Exception ex)
			{
				interfaceService.Tips = ex.Message;
				interfaceService.Text = "Warning";
				interfaceService.ShowDialog();
				return "";
			}

			return Range;
		}
		#endregion

	}
}
