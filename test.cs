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

	class test
	{
		DataConnectionDataContext TjDataConnection;
		//PublicDataConnection publicData = new PublicDataConnection();
		ILog log = LogManager.GetLogger("OperationLog");//获取一个日志记录器
		private static readonly SqlConnection sqlConnection = new SqlConnection();//数据库连接
 
		#region 更新图片picture表
		public void UpdateToDatabase (string Tjbh,string PicturePath)
		{
			//连接体检数据库
			sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
			//连接公用数据库
			TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);

			//string path = ConfigurationManager.AppSettings["Picpath"];

			//string picfile = path + "\\RedCellPhase.jpg";
			 
			//解析JPG二进制流
			byte[] img = PictureToBinaryStream(PicturePath);

			TJ_PICTRUE pICTRUE = new TJ_PICTRUE
			{
				TJBH = "201710190002",
				TPLB = 2,
				TPBT = "V2.1",
				ZHXMBH = "2380",
				PICTRUE = img,
				LRRQ = DateTime.Now,
			};
			try
			{
				TjDataConnection.TJ_PICTRUE.InsertOnSubmit(pICTRUE);
				TjDataConnection.SubmitChanges();

				if (TjDataConnection.TJ_PICTRUE.Count<TJ_PICTRUE>() > 0)
				{
					log.Info("Interface:更新图片成功:201710190002");
				}
			}
			catch (Exception ex)
			{
				log.Debug("Interface:更新图片失败"+ex);
				return;
			}
		}
		#endregion

		#region 更新图片tj_pacstp表
		public  void  UpdateToDatabase (string Tjbh, string PicturePath, int PictureId)
		{
			//连接体检数据库
			sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString;
			TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);

			//string path = ConfigurationManager.AppSettings["Picpath"];
			//string picfile = path + "\\RedCellPhase.jpg";

			//解析JPG二进制流
			byte[] img = PictureToBinaryStream(PicturePath);

			TJ_PACSTP tJ_PACSTPs = new TJ_PACSTP()
			{
				TJBH="",
				TJCS = 1,
				ZHXMBH = "",
				XH = PictureId,
				PACSTP = img
			};
			try
			{
				TjDataConnection.TJ_PACSTP.InsertOnSubmit(tJ_PACSTPs);
				TjDataConnection.SubmitChanges();

				if (TjDataConnection.TJ_PACSTP.Count<TJ_PACSTP>() > 0)
				{
					log.Info("Interface:更新图片成功:" + Tjbh);
				}
			}
			catch (Exception ex)
			{
				log.Debug("Interface: 更新多图片失败"+ex);
				return;
			}
		}
		#endregion

		#region 图片转换为二进制流
		private byte[] PictureToBinaryStream (string Picpath)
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

		/*
		 public void GetPicture ()
		 {
			 //\\192.168.0.134\klezz\PDF / 20200121 / 200121760232 / 200121760232.jpg;
			 //\\192.168.0.134\klezz\PDF / 20200121 / 200121760232 / 200121760232_page1.jpg
			 string AllPicturePath = "http://127.0.0.1/444.jpg;http://127.0.0.1/333.jpg";
			 string PicturePath = string.Empty;
			 //string PictureTemp = PicturePath;
			 string PicName = string.Empty;
			 //处理合并结果和图片
			 //先判断是http还是ftp模式
			 //\\192.168.0.134\klezz\PDF/20200104/200104760006/200104760006.jpg
			 if (AllPicturePath.IndexOf("ftp:") < 0 || AllPicturePath.IndexOf("FTP:") < 0)
			 {
				 if (!string.IsNullOrWhiteSpace(AllPicturePath))
				 {
					 //是否JPG格式
					 if (AllPicturePath.IndexOf("jpg") > 0)
					 {

						 while (AllPicturePath.IndexOf("jpg") > 0)
						 {
							 PicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
							 //int Slash = PicName.IndexOf("/"); //判断斜杠

							 foreach (var item in PicturePath.Split('/'))
							 {
								 if (!string.IsNullOrWhiteSpace(item) && item.IndexOf("jpg") > 0)
								 {
									 PicName = item;

								 }
							 }
							 int ijpg = AllPicturePath.IndexOf("jpg");
							 AllPicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
							 string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
							 string PictureFile = SavePicturePath + PicName; //图片路径
							 DownloadPicture(PicturePath, PictureFile);
						 }
						 //bool img = DownloadPicture(pacsMedical.TPLJ, PicPath);

					 }


				 }
			 }
		 }
		 */

		#region	pdf转jpg,png,gif,bmp格式等
		public void PdfTransFormPicture (string strpdfPath = @"E:\影像图片\123.pdf", string SavePicturePath = @"E:\影像图片\444.jpg")
		{
			//原PDF文件路径	strpdfPath
			//string strpdfPath = @"E:\影像图片\123.pdf";
			var pdf = PdfDocument.Load(strpdfPath);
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
				RenderPage(strpdfPath, i, size, SavePicturePath);
			}
			log.Info("转换格式成功");
		}

		public void RenderPage (string pdfPath, int pageNumber, System.Drawing.Size size, string outputPath, int dpi = 300)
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
		private static System.Drawing.Image GetPageImage (int pageNumber, Size size, PdfiumViewer.PdfDocument document, int dpi)
		{
			return document.Render(pageNumber - 1, size.Width, size.Height, dpi, dpi, PdfRenderFlags.Annotations);
		}
		#endregion

		#region 下载图片到本机路径
		public bool DownloadPicture (string picUrl, string savePath, int timeOut = -1)
		{
			//picUrl = ;
			//savePath = ConfigurationManager.AppSettings["Picpath"] + DateTime.Now.ToString("yyyy-MM-dd") + ".jpg";
			bool value = false;
			WebResponse response = null;
			Stream stream = null;
			try
			{
				HttpWebRequest request = (HttpWebRequest)WebRequest.Create(picUrl);
				if (timeOut != -1)
					request.Timeout = timeOut;
				response = request.GetResponse();
				stream = response.GetResponseStream();
				if (!response.ContentType.ToLower().StartsWith("text/"))
					value = SaveBinaryFile(response, savePath);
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

		private static bool SaveBinaryFile (WebResponse response, string savePath)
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

		public void GetPictureTwo ()
		{
			//\\192.168.0.134\klezz\PDF / 20200121 / 200121760232 / 200121760232.jpg;
			//\\192.168.0.134\klezz\PDF / 20200121 / 200121760232 / 200121760232_page1.jpg
			// "http://127.0.0.1/444.jpg;http://127.0.0.1/333.jpg"
			string AllPicturePath = "http://127.0.0.1/444.jpg;http://127.0.0.1/333.jpg";
			string PicturePath = string.Empty;
			//string PictureTemp = PicturePath;
			string PicName = string.Empty;
			//处理多个图片

			//\\192.168.0.134\klezz\PDF/20200104/200104760006/200104760006.jpg

			if (!string.IsNullOrWhiteSpace(AllPicturePath))
			{
				//判断是http还是ftp模式
				if (AllPicturePath.IndexOf("ftp:") < 0 || AllPicturePath.IndexOf("FTP:") < 0)
				{
					//是否JPG格式
					if (AllPicturePath.IndexOf("jpg") > 0)
					{
						//PicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
						//判断是否多张图片用；作为分割符号
						if (AllPicturePath.IndexOf(";") > 0)
						{
							foreach (var pic in AllPicturePath.Split(';'))
							{
								if (!string.IsNullOrWhiteSpace(pic))
								{
									PicturePath = pic;
								}
								//取图片名
								foreach (var item in PicturePath.Split('/'))
								{
									if (!string.IsNullOrWhiteSpace(item) && item.IndexOf("jpg") > 0)
									{
										PicName = item;
									}
								}

								//AllPicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
								string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
								string PictureFile = SavePicturePath + PicName; //图片路径
																				//下载图片
								DownloadPicture(PicturePath, PictureFile);

								if (File.Exists(PictureFile))
								{
									UpdateToDatabase("",PictureFile);
								}

							}
						}
						else
						{
							PicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
							//取图片名
							foreach (var item in PicturePath.Split('/'))
							{
								if (!string.IsNullOrWhiteSpace(item) && item.IndexOf("jpg") > 0)
								{
									PicName = item;

								}
							}

							//AllPicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
							string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
							string PictureFile = SavePicturePath + PicName; //图片路径
							DownloadPicture(PicturePath, PictureFile);
							if (File.Exists(PictureFile))
							{
								UpdateToDatabase("",PictureFile);
							}
						}
					}
				}
			}
		}

		#region	处理多张图片
		public void GetPacsPhoto (string AllPicturePath = "http://127.0.0.1/444.jpg")
		{
			string PicturePath = string.Empty;
			//string PictureTemp = PicturePath;
			string PicName = string.Empty;
			int PicId = 0;  //图片序号
							//\\192.168.0.134\klezz\PDF / 20200104 / 200104760006 / 200104760006.jpg
			if (!string.IsNullOrWhiteSpace(AllPicturePath))
			{
				//判断是http还是ftp模式
				if (AllPicturePath.IndexOf("ftp:") < 0 || AllPicturePath.IndexOf("FTP:") < 0)
				{
					//是否JPG格式
					if (AllPicturePath.IndexOf("jpg") > 0)
					{
						//PicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
						if (AllPicturePath.IndexOf(";")>0)
						{
							foreach (var pic in AllPicturePath.Split(';'))
							{
								if (!string.IsNullOrWhiteSpace(pic))
								{
									PicturePath = pic;
									PicId++;
								}

								//取图片名
								foreach (var item in PicturePath.Split('/'))
								{
									if (!string.IsNullOrWhiteSpace(item) && item.IndexOf("jpg") > 0)
									{
										PicName = item;
									}
								}
								
								//AllPicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
								string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
								string PictureFile = SavePicturePath + PicName; //图片路径

								//下载图片
								DownloadPicture(PicturePath, PictureFile);
								//检查是否存在图片
								if (File.Exists(PictureFile))
								{
									UpdateToDatabase("", PictureFile, PicId);
								}

							}
						}
					}
				}
			}
		}
		#endregion

		#region	处理单张图片
		public void GetPacsPicture (string AllPicturePath = "")
		{
			string PicturePath = string.Empty;
			//string PictureTemp = PicturePath;
			string PicName = string.Empty;
			
			string SavePicturePath = ConfigurationManager.AppSettings["Picpath"];
			
			if (!string.IsNullOrWhiteSpace(AllPicturePath))
			{
				//判断是http还是ftp模式
				if (AllPicturePath.IndexOf("ftp:") < 0 || AllPicturePath.IndexOf("FTP:") < 0)
				{
					//是否JPG格式
					if (AllPicturePath.IndexOf("jpg") > 0)
					{

						if (AllPicturePath.IndexOf(";")<0)
						{
							PicturePath = AllPicturePath.Substring(0, AllPicturePath.IndexOf("jpg") + "jpg".Length);
							
							//取图片名
							foreach (var item in PicturePath.Split('/'))
							{
								if (!string.IsNullOrWhiteSpace(item) && item.IndexOf("jpg") > 0)
								{
						
									PicName = item;	
									//图片路径
									string PictureFile = SavePicturePath + PicName;
									//下载图片
									DownloadPicture(PicturePath, PictureFile);
									if (File.Exists(PictureFile))
									{
										UpdateToDatabase("",PictureFile);
									}
								}
							}

						}
					}
				}
			}
		}
		#endregion


		public void SaveXml()
		{

			string str = "<students><student id=\"1\"><name>张三</name><age>12</age></student></students>";
		 
		System.Xml.Linq.XElement xml = System.Xml.Linq.XElement.Parse(str);

			xml.Save("D:/test.xml");
		}



		public void Writelog()
		{

			log.Info(DateTime.Now.ToString()+"日志成功");


		}
	}
}
