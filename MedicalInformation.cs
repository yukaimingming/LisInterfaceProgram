using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LisInterfaceProgram
{
	class MedicalInformation
	{
		public string Medicalnumber { get; set; } //体检号
		public string Patientname { get; set; } //病人姓名
		public string Department { get; set; }//科室 
		public string Itemcode { get; set; } //体检组合编码
		public string Projectname { get; set; }//组合名称
		public string Itemnumber { get; set; }//体检项目明细编码
		public string Detailname { get; set; } //体检明细名称
		public string ControlCode { get; set; } //LIS对照明细编码
		public string Results { get; set; }  //检验结果 
		public string Range { get; set; }//参考范围
		public string Projectunit { get; set; } //项目单位
		public string Tips { get; set; }//高低提示
		public DateTime ApprovalDate { get; set; } //审核日期
		public DateTime InspectionDate { get; set; } //检验日期
		public string ReviewDoctor { get; set; } //审核医生
		public string CheckDoctor { get; set; } //检查医生
		public string Summary { get; set; } //小结 
		public string Suggestions { get; set; }//建议内容

	}
	class LisMedicalRecords
	{
		public string tjjg { get; set; }  //体检结果
		public string xmbh { get; set; }    //项目编号
		public string xmmc { get; set; }    //项目名称
		public string mrjg { get; set; }     //默认结果
		public string szlx { get; set; }     //数值类型
		public string cklb { get; set; }     //参考类别
		public string pgts { get; set; }     //偏高提示
		public string pdts { get; set; }        //偏底提示
		public string ycts { get; set; }     //异常提示
		public decimal cksx { get; set; }     //参考上限
		public decimal ckxx { get; set; }     //参考下限
		public string zdxj { get; set; }         //自动小结
		public string xmlx { get; set; }       //项目类型（0检查项目，1非检查项目（包括现症状、既往史、生活史和拟检项目），3初步诊断
		public string xmdw { get; set; }       //项目单位
		public string ckfw { get; set; }      //参考范围
	}

	//pacsjgb实体类
	class PacsMedicalRecords
	{
		public string ID { get; set; }
		public string SQDH { get; set; }
		public string TJBH { get; set; }
		public string XMBH { get; set; }
		public string XMMC { get; set; }
		public string PACSDJH { get; set; }
		public string JCSJ { get; set; }
		public string JCJL { get; set; }
		public string ZT { get; set; }
		public string JCYS { get; set; }
		public DateTime JCRQ { get; set; }
		public string TPZT { get; set; }
		public string TPLJ { get; set; }
		public string JCBW { get; set; }
		public DateTime CREATE_DATE { get; set; }
		public string SHYS { get; set; }
		public DateTime SHRQ { get; set; }
	}
}
