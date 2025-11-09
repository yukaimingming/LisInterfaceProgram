using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using log4net;
using PdfiumViewer;

namespace LisInterfaceProgram
{
    //定义委托，它定义了可以代表的方法的类型
    public delegate void DelGetPicture(string tjbh, string xmbh, string tplj);
    class PacsSourceDataInterface
    {
        DataConnectionDataContext TjDataConnection;   //配置LINQ连接
        DataConnectionDataContext PacsDataConnection;   //配置LINQ连接
        private static readonly SqlConnection sqlConnection = new SqlConnection();//数据库连接
        InterfaceService interfaceService = new InterfaceService();
        ILog log = LogManager.GetLogger("LisInterface.Logging");//获取一个日志记录器
        MedicalInformation medicalInformation = new MedicalInformation();
        PacsMedicalRecords pacsMedical = new PacsMedicalRecords();
        //PublicDataConnection publicData = new PublicDataConnection();
        string Sfsh = string.Empty;
        string Flag = "0";//是否审核,是否有对照
        string tjjyly; //建议来源

        //注意此方法，它接受一个DelGetPicture类型的参数，该参数是返回值为空，参数为string类型的方法
        public static void GetPitureDeletegate(string tjbh, string xmbh, string tplj, DelGetPicture delGetPicture)
        {
            delGetPicture(tjbh, xmbh, tplj);
        }

        #region 获取体检信息
        public void GetPacsMedicalData()
        {
            try
            {
                //连接体检数据库
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
                //连接公用数据库
                TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);
                //连接检验数据库
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.PacsConnectionString"].ConnectionString;
                //连接公用数据库
                PacsDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);
                //判断数据库是否打开  
                if (!TjDataConnection.DatabaseExists() || !PacsDataConnection.DatabaseExists())
                {
                    interfaceService.Tips = "Failed to connect to the database... Please try again";
                    interfaceService.Text = "Waring";
                    interfaceService.ShowDialog();
                    //databaseSetup.ShowDialog();
                    this.TjDataConnection.Connection.Dispose();
                    return;
                }

                // Get the source of the physical examination data(获取体检未小结体检人员)
                IQueryable<v_GetPacsMedicalInformation> v_GetPacs = from v_pacsinfo in TjDataConnection.v_GetPacsMedicalInformation
                                                                        //where v_pacsinfo.TJBH == "201710190002"
                                                                    orderby v_pacsinfo.TJBH descending
                                                                    select v_pacsinfo;

                //获取体检记录get the rows of the medical
                if (v_GetPacs.Count() <= 0)
                {
                    return;
                }

                foreach (v_GetPacsMedicalInformation v_Get in v_GetPacs)
                {
                    medicalInformation.Medicalnumber = v_Get.TJBH;
                    //log.Info("[Interface:PACS 正在接收体检编号]:" + medicalInformation.Medicalnumber + " 姓名：" + medicalInformation.Detailname);

                    //查询PACS结果视图
                    IQueryable<TJ_PACSJGB> pacsRESULTs = from pacstj_result in TjDataConnection.TJ_PACSJGB
                                                         where pacstj_result.TJBH == medicalInformation.Medicalnumber
                                                         select pacstj_result;

                    if (pacsRESULTs.Count() <= 0)
                    {
                        continue;
                    }

                    //查询项目
                    GetInspectionInformation(medicalInformation.Medicalnumber);
                }
                log.Debug("[Interface:PACS 待完成接收体检人数]:" + v_GetPacs.Count());

            }
            catch (Exception ex)
            {
                interfaceService.Tips = ex.Message;
                interfaceService.Text = "Waring";
                interfaceService.ShowDialog();
                log.Info("[Interface:PACS 获取体检信息失败]:" + ex.Message);
                this.TjDataConnection.Connection.Dispose();
                return;
            }
            finally
            {
                this.TjDataConnection.Connection.Dispose();
                this.PacsDataConnection.Connection.Dispose();
                this.PacsDataConnection.Connection.Close();
                this.TjDataConnection.Connection.Close();
            }
        }
        #endregion

        #region	获取未小结项目(pacs)
        public void GetInspectionInformation(string Medicalnumber)
        {
            try
            {
                //根据枚举列举结果来源
                foreach (int jgly in Enum.GetValues(typeof(Ejgly)))
                {
                    //取未小结的科室和来源关联小结表和科室表	
                    IQueryable<v_GetPacsProjectInformation> v_GetPacsProjects = from PacsProjects in TjDataConnection.v_GetPacsProjectInformation
                                                                                where PacsProjects.TJBH == Medicalnumber && Convert.ToString(PacsProjects.JGLY).Contains(Convert.ToString(jgly))
                                                                                select PacsProjects;

                    if (v_GetPacsProjects.Count() <= 0)
                        continue;

                    foreach (v_GetPacsProjectInformation v_GetPacs in v_GetPacsProjects)
                    {
                        medicalInformation.Department = v_GetPacs.KSBM; //科室
                        medicalInformation.Itemcode = v_GetPacs.ZHBH;//组合编码
                        medicalInformation.Projectname = v_GetPacs.XMMC;//组合名称

                        //接收结果 
                        ReceiveTheResults(Medicalnumber, medicalInformation.Department, medicalInformation.Itemcode);

                    }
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

        #region 获取pacs结果 
        public string ReceiveTheResults(string Medicalnumber, string Department, string ItemCode)
        {
            try
            {
                IQueryable<TJ_PACSJGB> tjpacsjgb = from pacsjgb in TjDataConnection.TJ_PACSJGB
                                                   where pacsjgb.TJBH == Medicalnumber
                                                   select pacsjgb;

                foreach (TJ_PACSJGB tJ_PACSJGB in tjpacsjgb)
                {
                    pacsMedical.TJBH = tJ_PACSJGB.TJBH;
                    pacsMedical.XMBH = tJ_PACSJGB.XMBH; //项目编号
                    pacsMedical.JCSJ = tJ_PACSJGB.JCSJ.Trim(); //检查所见
                    pacsMedical.JCJL = tJ_PACSJGB.JCJL.Trim();  //结论
                    pacsMedical.XMMC = tJ_PACSJGB.XMMC;   //项目名称
                    pacsMedical.JCYS = tJ_PACSJGB.JCYS;   //检查医生
                    pacsMedical.JCRQ = (DateTime)tJ_PACSJGB.JCRQ;   //报告日期
                    pacsMedical.TPZT = Convert.ToString(tJ_PACSJGB.TPZT); //图片状态
                    pacsMedical.TPLJ = tJ_PACSJGB.TPLJ;   //图片路径

                    if (!pacsMedical.XMBH.Equals(ItemCode))
                        continue;

                    Sfsh = "Y";

                    if (string.IsNullOrWhiteSpace(pacsMedical.TPLJ))
                    {
                        pacsMedical.TPZT = "0";
                    }

                    //先判断是http还是ftp路径
                    if (pacsMedical.TPLJ.IndexOf("ftp:") > 0 || pacsMedical.TPLJ.IndexOf("FTP:") > 0 || pacsMedical.TPLJ.IndexOf("http:") > 0)
                    {
                        if (pacsMedical.XMBH.IndexOf(";") <= 0)
                        {
                            //处理一个部位单张或多张图片
                            GetPitureDeletegate(pacsMedical.TJBH, pacsMedical.XMBH, pacsMedical.TPLJ, GetPacsPicture);
                            //GetPacsPicture(pacsMedical.TJBH, pacsMedical.XMBH, pacsMedical.TPLJ);
                        }
                        else
                        {
                            //处理合并部位单张图片
                            GetPitureDeletegate(pacsMedical.TJBH, pacsMedical.XMBH, pacsMedical.TPLJ, GetPacsPhoto);
                            //GetPacsPhoto(pacsMedical.TJBH, pacsMedical.XMBH, pacsMedical.TPLJ);
                        }
                    }
                    //else
                    //{
                    //	//处理FTP图片
                    //	if (pacsMedical.XMBH.IndexOf(";") <= 0)
                    //	{
                    //		//处理一个部位单张或多张图片
                    //		GetPitureDeletegate(pacsMedical.TJBH, pacsMedical.XMBH, pacsMedical.TPLJ, GetPacsPicture);
                    //		//GetPacsPicture(pacsMedical.TJBH, pacsMedical.XMBH, pacsMedical.TPLJ);
                    //	}
                    //	else
                    //	{
                    //		//处理合并部位单张图片
                    //		GetPitureDeletegate(pacsMedical.TJBH, pacsMedical.XMBH, pacsMedical.TPLJ, GetPacsPhoto);
                    //		//GetPacsPhoto(pacsMedical.TJBH, pacsMedical.XMBH, pacsMedical.TPLJ);
                    //	}
                    //}


                    //更新体检记录明细表
                    IEnumerable<TJ_TJJLMXB> tJ_TJJLMXBs = from tj_jlmx in TjDataConnection.TJ_TJJLMXB
                                                          where tj_jlmx.TJBH == Medicalnumber && tj_jlmx.ZHBH == ItemCode && tj_jlmx.SFZH == '0'
                                                          select tj_jlmx;

                    if (tJ_TJJLMXBs.Count() > 0)
                    {
                        foreach (TJ_TJJLMXB tJ_TJJLMXB in tJ_TJJLMXBs)
                        {
                            tJ_TJJLMXB.JG = pacsMedical.JCSJ;
                            tJ_TJJLMXB.JCYS = pacsMedical.JCYS;
                            tJ_TJJLMXB.JCRQ = pacsMedical.JCRQ;
                        }
                        // Submit the changes to the database.
                        try
                        {
                            TjDataConnection.SubmitChanges();
                            log.Info("[Interface:PACS 更新体检记录明细成功]:" + Medicalnumber);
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

                    //判断是否合并项目
                    if (pacsMedical.XMBH.IndexOf(",") > 0 || pacsMedical.XMBH.IndexOf(";") > 0 || pacsMedical.XMBH.IndexOf("/") > 0)
                    {
                        IQueryable<TJ_TJXJ> tj_xjb = from tjxjb in TjDataConnection.TJ_TJXJ
                                                     where tjxjb.TJBH == Medicalnumber && tjxjb.ZHBH == pacsMedical.XMBH
                                                     select tjxjb;

                        foreach (TJ_TJXJ tjxjb in tj_xjb)
                        {
                            tjxjb.XJ = pacsMedical.JCJL;
                            tjxjb.JCSJ = pacsMedical.JCSJ;
                            tjxjb.XJYS = pacsMedical.JCYS;
                            tjxjb.XJRQ = pacsMedical.JCRQ;
                            tjxjb.JSBZ = '1';
                            tjxjb.TPZT = Convert.ToChar(pacsMedical.TPZT);
                            tjxjb.HBXM = pacsMedical.XMBH;  //合并编码
                            tjxjb.JCQKFZSM = pacsMedical.XMMC; //合并项目名称
                        }
                        try
                        {
                            TjDataConnection.SubmitChanges();
                            Flag = "1";
                            log.Info("[Interface:PACS 更新小结表成功]:" + Medicalnumber);

                        }
                        catch (Exception ex)
                        {
                            interfaceService.Tips = "更新小结表失败（合并项目）" + ex.Message;
                            interfaceService.Text = "Waring";
                            interfaceService.ShowDialog();
                            //this.TjDataConnection.Transaction.Rollback();
                            return Flag;
                        }
                    }
                    else
                    {
                        IQueryable<TJ_TJXJ> tj_xjb = from tjxjb in TjDataConnection.TJ_TJXJ
                                                     where tjxjb.TJBH == Medicalnumber && tjxjb.ZHBH == pacsMedical.XMBH
                                                     select tjxjb;

                        foreach (TJ_TJXJ tjxjb in tj_xjb)
                        {
                            tjxjb.XJ = pacsMedical.JCJL;
                            tjxjb.JCSJ = pacsMedical.JCSJ;
                            tjxjb.XJYS = pacsMedical.JCYS;
                            tjxjb.XJRQ = pacsMedical.JCRQ;
                            tjxjb.JSBZ = '1';
                            tjxjb.TPZT = Convert.ToChar(pacsMedical.TPZT);
                            tjxjb.HBXM = pacsMedical.XMBH;  //合并编码
                            tjxjb.JCQKFZSM = pacsMedical.XMMC; //合并项目名称
                            tjxjb.XJRQ = pacsMedical.JCRQ;
                        }
                        try
                        {
                            TjDataConnection.SubmitChanges();
                            Flag = "1";
                            log.Info("[Interface:PACS 更新小结表成功]:" + Medicalnumber);

                        }
                        catch (Exception ex)
                        {
                            interfaceService.Tips = "更新小结表失败" + ex.Message;
                            interfaceService.Text = "Waring";
                            interfaceService.ShowDialog();
                            return Flag;
                        }
                    }

                    //更新体检记录明细表
                    IEnumerable<TJ_TJJLMXB> tJTJJLMXB = from tj_jlmx in TjDataConnection.TJ_TJJLMXB
                                                        where tj_jlmx.TJBH == Medicalnumber && tj_jlmx.ZHBH == ItemCode && tj_jlmx.KSBM == Department
                                                        select tj_jlmx;

                    if (tJTJJLMXB.Count() > 0)
                    {
                        foreach (TJ_TJJLMXB tJ_TJJLMXB in tJTJJLMXB)
                        {
                            tJ_TJJLMXB.JCYS = pacsMedical.JCYS;
                            tJ_TJJLMXB.JCRQ = pacsMedical.JCRQ;
                        }
                        try
                        {
                            TjDataConnection.SubmitChanges();
                            log.Info("[Interface:PACS 更新体检记录明细成功]:" + Medicalnumber);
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

                    //LIS中没有审核
                    if (Sfsh.Equals("N"))
                    {
                        Flag = "3";
                        return Flag;
                    }

                    if (Flag.Equals("1"))
                    {

                        //小结
                        medicalInformation.Summary = pacsMedical.JCJL;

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
                            //建议
                            medicalInformation.Suggestions = new SuggestedSource().GetSuggestions(Medicalnumber, Department, ItemCode, medicalInformation.Summary);
                        }

                        IQueryable<TJ_TJXJ> tjxj = from tjxjb in TjDataConnection.TJ_TJXJ
                                                   where tjxjb.TJBH == medicalInformation.Medicalnumber && tjxjb.KSBM == Department && tjxjb.ZHBH == ItemCode
                                                   select tjxjb;


                        foreach (TJ_TJXJ tjxjb in tjxj)
                        {
                            tjxjb.JSBZ = '1';
                            tjxjb.XJ = medicalInformation.Summary;  //小结 
                            tjxjb.JY = medicalInformation.Suggestions;     //建议内容
                            tjxjb.XJYS = pacsMedical.JCYS;   //小结 医生
                            tjxjb.CZY = pacsMedical.JCYS; //操作人员
                            tjxjb.XJRQ = pacsMedical.JCRQ;   //检查日期
                            tjxjb.SHYS = pacsMedical.JCYS;   //审核医生
                            tjxjb.SHRQ = pacsMedical.JCRQ;    //审核日期
                            tjxjb.TPZT = Convert.ToChar(pacsMedical.TPZT);
                        }
                        try
                        {
                            TjDataConnection.SubmitChanges();
                            if (TjDataConnection.TJ_TJXJ.Count<TJ_TJXJ>() > 0)
                            {
                                log.Info("[Interface:PACS 更新小结成功]:" + Medicalnumber);
                            }
                        }
                        catch (Exception)
                        {
                            Flag = "3";
                            return Flag;
                        }
                        log.Info("[Interface:PACS 完成接收体检人员]:" + medicalInformation.Medicalnumber + " 接收部位名称：" + pacsMedical.XMMC + "[Success]");
                        //更新体检状态
                        new UpdateStatus().UpdateTjStatus(medicalInformation.Medicalnumber);
                        //更新科室中各组合的结果
                        new UpdateStatus().UpdateDepartmentResults(medicalInformation.Medicalnumber, medicalInformation.Department);
                    }
                }
            }
            catch (Exception ex)
            {
                interfaceService.Tips = ex.Message;
                interfaceService.Text = "Waring";
                interfaceService.ShowDialog();
                return Flag;
            }
            return Flag;
        }
        #endregion

        #region	科室结果来源
        public enum Ejgly
        {
            //0-录入
            //1-接收自LIS
            //2-接受自B超
            //3-接收自放射
            //4-接收自心电图
            //5-接收自内镜
            //6-其他方式
            接受自B超 = 2, 接收自放射 = 3, 接收自心电图 = 4
        }
        #endregion

        #region HTTP下载图片到本机路径
        public bool DownloadPicture(string PictureUrl, string SavePath, int TimeOut = -1)
        {
            bool value = false;
            WebResponse response = null;
            Stream stream = null;
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(PictureUrl);
                if (TimeOut != -1)
                    request.Timeout = TimeOut;
                response = request.GetResponse();
                stream = response.GetResponseStream();
                if (!response.ContentType.ToLower().StartsWith("text/"))
                    value = SaveBinaryFile(response, SavePath);
            }
            finally
            {
                if (stream != null)
                    stream.Close();
                if (response != null)
                    response.Close();
            }
            return value;
        }

        private static bool SaveBinaryFile(WebResponse response, string savePath)
        {
            bool value = false;
            byte[] buffer = new byte[1024];
            Stream outStream = null;
            Stream inStream = null;
            try
            {
                if (File.Exists(savePath))
                    File.Delete(savePath);
                outStream = System.IO.File.Create(savePath);
                inStream = response.GetResponseStream();
                int l;
                do
                {
                    l = inStream.Read(buffer, 0, buffer.Length);
                    if (l > 0)
                        outStream.Write(buffer, 0, l);
                } while (l > 0);
                value = true;
            }
            finally
            {
                if (outStream != null)
                    outStream.Close();
                if (inStream != null)
                    inStream.Close();
            }
            return value;
        }
        #endregion

        #region	处理单张或多张图片
        public void GetPacsPicture(string Medicalnumber, string ItemCode, string AllPicturePath = "http://127.0.0.1/444.jpg")
        {
            string PicturePath = string.Empty;
            string PicName = string.Empty;
            int PicId = 0;  //图片序号
                            //\\192.168.0.134\klezz\PDF / 20200104 / 200104760006 / 200104760006.jpg
            if (!string.IsNullOrWhiteSpace(AllPicturePath))
            {
                //是否JPG格式
                if (AllPicturePath.IndexOf("jpg") > 0)
                {
                    //判断是否一个部位多张图片
                    if (AllPicturePath.IndexOf(";") < 0)
                    {
                        //取单张图片名
                        foreach (var PicJpg in AllPicturePath.Split('/'))
                        {
                            //http
                            if (!string.IsNullOrWhiteSpace(PicJpg) && PicJpg.IndexOf("jpg") > 0 && AllPicturePath.IndexOf("http") > 0)
                            {
                                //截取图片路径200104760006.jpg
                                PicName = PicJpg;

                                //图片保存路径
                                string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
                                string PictureFile = SavePicturePath + PicName;

                                //下载图片
                                DownloadPicture(AllPicturePath, PictureFile);
                                if (File.Exists(PictureFile))
                                {
                                    pacsMedical.TPZT = "1";
                                    UpdateToDatabase(Medicalnumber, ItemCode, PictureFile);
                                }
                            }

                            //ftp
                            if (!string.IsNullOrWhiteSpace(PicJpg) && PicJpg.IndexOf("jpg") > 0 && AllPicturePath.IndexOf("ftp") > 0)
                            {
                                //截取图片路径200104760006.jpg
                                PicName = PicJpg;

                                //图片保存路径
                                string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
                                string PictureFile = SavePicturePath + PicName;
                                string UserID = ConfigurationManager.AppSettings["ftpUserID"];
                                string PassWord = ConfigurationManager.AppSettings["ftpPassword"];
                                //下载FTP图片
                                FtpFileDownload(AllPicturePath, PictureFile, UserID, PassWord);

                                if (File.Exists(PictureFile))
                                {
                                    pacsMedical.TPZT = "1";
                                    UpdateToDatabase(Medicalnumber, ItemCode, PictureFile);
                                }
                            }
                        }
                    }
                    else
                    {
                        //多张图片
                        foreach (var pic in AllPicturePath.Split(';'))
                        {

                            //http
                            if (!string.IsNullOrWhiteSpace(pic) && pic.IndexOf("jpg") > 0 && AllPicturePath.IndexOf("http") > 0)
                            {
                                PicturePath = pic;
                                PicId++;
                            }

                            //取图片名
                            foreach (var PicJpg in PicturePath.Split('/'))
                            {
                                if (!string.IsNullOrWhiteSpace(PicJpg) && PicJpg.IndexOf("jpg") > 0)
                                {
                                    PicName = PicJpg;

                                    string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
                                    string PictureFile = SavePicturePath + PicName; //图片路径
                                                                                    //下载图片
                                    DownloadPicture(AllPicturePath, PictureFile);
                                    if (File.Exists(PictureFile))
                                    {
                                        pacsMedical.TPZT = "1";
                                        UpdateToDatabase(Medicalnumber, ItemCode, PictureFile, PicId);
                                    }
                                }
                                //ftp
                                if (!string.IsNullOrWhiteSpace(PicJpg) && PicJpg.IndexOf("jpg") > 0 && AllPicturePath.IndexOf("ftp") > 0)
                                {
                                    //截取图片路径200104760006.jpg
                                    PicName = PicJpg;

                                    //图片保存路径
                                    string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
                                    string PictureFile = SavePicturePath + PicName;
                                    string UserID = ConfigurationManager.AppSettings["ftpUserID"];
                                    string PassWord = ConfigurationManager.AppSettings["ftpPassword"];
                                    //下载FTP图片
                                    FtpFileDownload(AllPicturePath, PictureFile, UserID, PassWord);

                                    if (File.Exists(PictureFile))
                                    {
                                        pacsMedical.TPZT = "1";
                                        UpdateToDatabase(Medicalnumber, ItemCode, PictureFile);
                                    }
                                }
                            }
                        }
                    }
                }

                //处理PDF转jpg图片
                if (AllPicturePath.IndexOf("pdf") > 0 || AllPicturePath.IndexOf("PDF") > 0)
                {
                    //取图片名
                    foreach (var PdfPic in AllPicturePath.Split('/'))
                    {
                        if (!string.IsNullOrWhiteSpace(PdfPic) && PdfPic.IndexOf("pdf") > 0)
                        {
                            //截取图片路径200104760006.pdf
                            PicName = PdfPic;
                            //取去掉后缀的图片名称
                            string PicNameJpg = PdfPic.Substring(0, PdfPic.Length - (PdfPic.IndexOf("pdf")));
                            //图片保存路径
                            string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
                            string PictureFile = SavePicturePath + PicName;
                            string PictureName = string.Empty;

                            //下载图片
                            DownloadPicture(AllPicturePath, PictureFile);

                            //PDF转JPG
                            PdfTransFormPicture(PictureFile, SavePicturePath + PicNameJpg + ".jpg");

                            //重新取JPG路径
                            PictureName = SavePicturePath + PicNameJpg + ".jpg";

                            if (File.Exists(PictureName))
                            {
                                UpdateToDatabase(Medicalnumber, ItemCode, PictureName);
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region 更新图片picture表
        public void UpdateToDatabase(string MedicalNumber, string Zhxmbh, string PicturePath)
        {
            //连接体检数据库
            sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
            //连接公用数据库
            TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);

            //解析JPG二进制流
            byte[] img = PictureToBinaryStream(PicturePath);

            try
            {
                IQueryable<TJ_PICTRUE> tJ_PICTRUEs = from picture in TjDataConnection.TJ_PICTRUE
                                                     where picture.TJBH == MedicalNumber && picture.ZHXMBH == Zhxmbh
                                                     select picture;

                if (tJ_PICTRUEs.Count() > 0)
                {
                    TjDataConnection.TJ_PICTRUE.DeleteOnSubmit(tJ_PICTRUEs.First());
                    TjDataConnection.SubmitChanges();

                    TJ_PICTRUE pICTRUE = new TJ_PICTRUE
                    {
                        TJBH = MedicalNumber,
                        TPLB = 2,
                        TPBT = "V2.1",
                        ZHXMBH = Zhxmbh,
                        PICTRUE = img,
                        LRRQ = DateTime.Now,
                    };
                    TjDataConnection.TJ_PICTRUE.InsertOnSubmit(pICTRUE);
                    TjDataConnection.SubmitChanges();

                    if (TjDataConnection.TJ_PICTRUE.Count<TJ_PICTRUE>() > 0)
                    {
                        log.Info("[Interface:更新Picture表成功]:" + MedicalNumber);
                    }
                }
                else
                {
                    TJ_PICTRUE pICTRUE = new TJ_PICTRUE
                    {
                        TJBH = MedicalNumber,
                        TPLB = 2,
                        TPBT = "V2.1",
                        ZHXMBH = Zhxmbh,
                        PICTRUE = img,
                        LRRQ = DateTime.Now,
                    };
                    TjDataConnection.TJ_PICTRUE.InsertOnSubmit(pICTRUE);
                    TjDataConnection.SubmitChanges();

                    if (TjDataConnection.TJ_PICTRUE.Count<TJ_PICTRUE>() > 0)
                    {
                        log.Info("[Interface:更新Picture表成功]:" + MedicalNumber);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Debug("[Interface:更新图片失败]:" + ex);
                return;
            }
        }
        #endregion

        #region	处理合并部位单张图片
        public void GetPacsPhoto(string Medicalnumber, string ItemCode, string AllPicturePath = "http://127.0.0.1/444.jpg")
        {
            string PicturePath = string.Empty;
            string PicName = string.Empty;
            //int PicId = 0;  //图片序号
            string Tjxmbh = string.Empty;

            if (!string.IsNullOrWhiteSpace(AllPicturePath))
            {
                //是否JPG格式
                if (AllPicturePath.IndexOf("jpg") > 0)
                {
                    //PicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
                    //if (AllPicturePath.IndexOf(";") > 0)
                    //{
                    //	foreach (var pic in AllPicturePath.Split(';'))
                    //	{
                    //		if (!string.IsNullOrWhiteSpace(pic))
                    //		{
                    //			PicturePath = pic;
                    //			PicId++;
                    //		}

                    //		//取图片名
                    //		foreach (var item in PicturePath.Split('/'))
                    //		{
                    //			if (!string.IsNullOrWhiteSpace(item) && item.IndexOf("jpg") > 0)
                    //			{
                    //				PicName = item;
                    //			}
                    //		}
                    //		string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
                    //		string PictureFile = SavePicturePath + PicName; //图片路径
                    //	}
                    //}

                    //判断是否一个部位多张图片
                    if (AllPicturePath.IndexOf(";") < 0)
                    {
                        //取图片名
                        foreach (var item in PicturePath.Split('/'))
                        {
                            if (!string.IsNullOrWhiteSpace(item) && item.IndexOf("jpg") > 0)
                            {
                                PicName = item;
                                string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
                                string PictureFile = SavePicturePath + PicName; //图片路径

                                foreach (var xmbh in Tjxmbh.Split(';'))
                                {
                                    if (!string.IsNullOrWhiteSpace(xmbh))
                                    {
                                        Tjxmbh = xmbh;

                                        //下载图片
                                        DownloadPicture(PicturePath, PictureFile);
                                        //检查是否存在图片
                                        if (File.Exists(PictureFile))
                                        {
                                            pacsMedical.TPZT = "1";
                                            UpdateToDatabase(Medicalnumber, Tjxmbh, PictureFile);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region 更新图片tj_pacstp表
        public void UpdateToDatabase(string MedicalNumber, string ItemCode, string PicturePath, int PictureId)
        {
            //连接体检数据库
            sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
            TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);

            //解析JPG二进制流
            byte[] img = PictureToBinaryStream(PicturePath);


            try
            {
                IQueryable<TJ_PACSTP> tJ_PACSTPs1 = from Pacstp in TjDataConnection.TJ_PACSTP
                                                    where Pacstp.TJBH == MedicalNumber && Pacstp.ZHXMBH == ItemCode && Pacstp.XH == PictureId
                                                    select Pacstp;

                if (tJ_PACSTPs1.Count() > 0)
                {
                    TjDataConnection.TJ_PACSTP.DeleteOnSubmit(tJ_PACSTPs1.First());
                    TjDataConnection.SubmitChanges();

                    TJ_PACSTP tJ_PACSTPs = new TJ_PACSTP()
                    {
                        TJBH = MedicalNumber,
                        TJCS = 1,
                        ZHXMBH = ItemCode,
                        XH = PictureId,
                        PACSTP = img
                    };

                    TjDataConnection.TJ_PACSTP.InsertOnSubmit(tJ_PACSTPs);
                    TjDataConnection.SubmitChanges();

                    if (TjDataConnection.TJ_PACSTP.Count<TJ_PACSTP>() > 0)
                    {
                        log.Info("[Interface:更新PACSTP表成功]:" + MedicalNumber + "/" + ItemCode);
                    }
                }
                else
                {
                    TJ_PACSTP tJ_PACSTPs = new TJ_PACSTP()
                    {
                        TJBH = MedicalNumber,
                        TJCS = 1,
                        ZHXMBH = ItemCode,
                        XH = PictureId,
                        PACSTP = img
                    };

                    TjDataConnection.TJ_PACSTP.InsertOnSubmit(tJ_PACSTPs);
                    TjDataConnection.SubmitChanges();

                    if (TjDataConnection.TJ_PACSTP.Count<TJ_PACSTP>() > 0)
                    {
                        log.Info("[Interface:更新PACSTP表成功]:" + MedicalNumber + "/" + ItemCode);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Debug("[Interface: 更新多张图片失败]:" + ex.Message);
                return;
            }
        }
        #endregion

        #region 图片转换为二进制流
        private byte[] PictureToBinaryStream(string Picpath)
        {
            //拼接成图片路径
            //string fullPath = Picpath + "\\RedCellPhase.jpg";
            //初始化类
            Bitmap bmp = new Bitmap(Image.FromFile(Picpath));
            MemoryStream ms = new MemoryStream();
            try
            {
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                ms.Flush();
                //将二进制数据存到byte数字中
                byte[] jpgBytes = ms.ToArray();
                return jpgBytes;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                bmp.Dispose();
                ms.Close();
                ms.Dispose();
            }

        }
        #endregion

        #region	pdf转[jpg,png,gif,bmp]格式等
        public string PdfTransFormPicture(string PdfPath = @"E:\影像图片\123.pdf", string SavePicturePath = @"E:\影像图片\444.jpg")
        {
            //原PDF文件路径	strpdfPath
            //string strpdfPath = @"E:\影像图片\123.pdf";
            var pdf = PdfDocument.Load(PdfPath);
            //保存转换后文件路径	  SavePicturePath							  
            //string SavePicturePath = @"E:\影像图片\444.jpg";
            var pdfpage = pdf.PageCount;
            var pagesizes = pdf.PageSizes;

            for (int i = 1; i <= pdfpage; i++)
            {
                Size size = new Size();
                size.Height = (int)pagesizes[(i - 1)].Height;
                size.Width = (int)pagesizes[(i - 1)].Width;
                //可以把".jpg"写成其他形式
                RenderPage(PdfPath, i, size, SavePicturePath);
            }
            log.Info("[Interface:转换格式成功]");
            return SavePicturePath;
        }

        public void RenderPage(string pdfPath, int pageNumber, System.Drawing.Size size, string outputPath, int dpi = 300)
        {
            using (var document = PdfiumViewer.PdfDocument.Load(pdfPath))
            using (var stream = new FileStream(outputPath, FileMode.Create))
            using (var image = GetPageImage(pageNumber, size, document, dpi))
            {
                image.Save(stream, ImageFormat.Jpeg);
            }
        }

        /// </summary>
        /// <param name="pageNumber">pdf文件张数</param>
        /// <param name="size">pdf文件尺寸</param>				  
        /// <param name="document">pdf文件位置</param>
        /// <param name="dpi"></param>
        /// <returns></returns>
        private static System.Drawing.Image GetPageImage(int pageNumber, Size size, PdfiumViewer.PdfDocument document, int dpi)
        {
            return document.Render(pageNumber - 1, size.Width, size.Height, dpi, dpi, PdfRenderFlags.Annotations);
        }
        #endregion

        #region	FTP下载文件到路径
        //ftp://10.97.66.202:38021/CC/2021/1/15/570761/1112163/22327300.jpg;ftp://10.97.66.202:38021/CC/2021/1/15/570761/1112163/22327301.jpg;ftp://10.97.66.202:38021/CC/2021/1/15/570761/1112163/22327302.jpg
        private int FtpFileDownload(string ftpServerPath, string saveFilePath, string ftpUserID, string ftpPassword)
        {

            FileStream outputStream = null;
            FtpWebResponse response = null;
            FtpWebRequest reqFTP;

            try
            {
                outputStream = new FileStream(saveFilePath, FileMode.Create);

                reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(ftpServerPath));
                reqFTP.Method = WebRequestMethods.Ftp.DownloadFile;
                reqFTP.UseBinary = true;
                reqFTP.KeepAlive = false;
                reqFTP.Timeout = 3000;
                reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
                response = (FtpWebResponse)reqFTP.GetResponse();
                Stream ftpStream = response.GetResponseStream();
                int bufferSize = 2048;
                int readCount;
                int ftpFileReadSize = 0;
                byte[] buffer = new byte[bufferSize];

                readCount = ftpStream.Read(buffer, 0, bufferSize);
                while (readCount > 0)
                {
                    ftpFileReadSize += readCount;
                    outputStream.Write(buffer, 0, readCount);
                    readCount = ftpStream.Read(buffer, 0, bufferSize);
                }

                ftpStream.Close();
                outputStream.Close();
                response.Close();
            }
            catch (Exception ex)
            {
                log.Debug("FTP下载失败：" + ex.Message);
                if (outputStream != null)
                {
                    outputStream.Close();
                }
                if (response != null)
                {
                    response.Close();
                }

                return -1;
            }

            return 0;
        }
        #endregion
    }
}
