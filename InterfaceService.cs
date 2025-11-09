using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LisInterfaceProgram
{
	public partial class InterfaceService : Form
	{
		public InterfaceService ()
		{
			InitializeComponent();
		}
		public string Tips
		{
			set { this.ldbtxt.Text = value; }
			get { return this.ldbtxt.Text; }
		}

		private void Button1_Click (object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
