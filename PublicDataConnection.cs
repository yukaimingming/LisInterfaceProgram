using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Text.RegularExpressions;

namespace LisInterfaceProgram
{

	/// <summary>
	/// 公用连接数据类
	/// </summary>
	class PublicDataConnection
	{
		//DataConnectionDataContext dataConnection;   //配置LINQ连接

		public static DataConnectionDataContext DbConection (string ConnectionString)
		{
			return new DataConnectionDataContext(ConnectionString);
		}

		#region 正则表达式判断是否数值
		public static bool IsNumeric (string value)
		{
			return Regex.IsMatch(value, @"^[+-]?\d*[.]?\d*$");
		}
		#endregion
	}
}
