using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LisInterfaceProgram
{
	public partial class DatabaseSetup : Form
	{
		private static readonly SqlConnection sqlConnection = new SqlConnection();//数据库连接
		DataConnectionDataContext TjDataConnection;   //配置LINQ连接
		InterfaceService interfaceService = new InterfaceService();
		public DatabaseSetup ()
		{
			InitializeComponent();
		}




		private void button2_Click (object sender, EventArgs e)
		{
			Application.Exit();
		}

		#region 数据校验
		public bool CheckData ()
		{

			if (string.IsNullOrWhiteSpace(textBox1.Text))
			{
				MessageBox.Show("服务器地址不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}

			if (string.IsNullOrWhiteSpace(textBox2.Text))
			{
				MessageBox.Show("数据库名称不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}

			if (string.IsNullOrWhiteSpace(textBox3.Text))
			{
				MessageBox.Show("用户名不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}

			if (string.IsNullOrWhiteSpace(textBox4.Text))
			{
				MessageBox.Show("密码不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}
			return true;
		}

		#endregion


		private void button1_Click (object sender, EventArgs e)
		{
			if (!CheckData())
			{
				return;
			}

			try
			{
				if (comboBox1.SelectedItem.Equals("MSSQLSERVER"))
				{
					string ConnctionString = "Data Source=" + textBox1.Text.Trim() + ";Initial Catalog=" + textBox2.Text.Trim() + ";Persist Security Info=True;User ID=" + textBox3.Text.Trim() + ";Password=" + textBox4.Text.Trim() + "";

					if (!string.IsNullOrWhiteSpace(ConnctionString))
					{
						Setconfig(ConnctionString);
					}

					//连接体检数据库
					sqlConnection.ConnectionString = ConnctionString;
					//连接公用数据库
					TjDataConnection = PublicDataConnection.DbConection(sqlConnection.ConnectionString);
					//判断数据库是否打开  
					if (!TjDataConnection.DatabaseExists())
					{
						interfaceService.Tips = "Failed to connect to the database... Please try again";
						interfaceService.Text = "Waring";
						interfaceService.ShowDialog();
						this.TjDataConnection.Connection.Dispose();
						return;
					}
					MessageBox.Show("The connection is successful！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					this.Close();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
		}


		#region 更新配置文件对应的值
		public void Setconfig (string ServerIP)
		{
			//保存到配置文件
			Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
			if (!string.IsNullOrWhiteSpace(ServerIP))
			{
				config.ConnectionStrings.ConnectionStrings["LisInterfaceProgram.Properties.Settings.yzkytjxtConnectionString"].ConnectionString = ServerIP;
				config.Save();
			}
		}
		#endregion

		private void DatabaseSetup_Load (object sender, EventArgs e)
		{

		}
	}
}
