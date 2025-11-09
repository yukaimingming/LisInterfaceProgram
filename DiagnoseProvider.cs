using IProvider;
using IRepository;
using IRepository.Base;
using IRepository.CompositeRepository;
using Mapping;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Normal;
using Provider.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Utility;

namespace Provider
{
    /// <summary>
    ///诊断逻辑接口实现
    /// </summary>
    public class DiagnoseProvider : BaseProvider, IDiagnoseProvider
    {
        ///诊断
        IDiagnoseRespository zd;

        //项目常见结果
        ITjXmjgRespository xmjg;

        //图片表
        ITjPacstpProvider pacs;

        //检验结果表
        ITjJyjgbRepository jyjgb;

        //影像结果表
        ITjPacsjgbRepository pacsjgb;

        public DiagnoseProvider(IDiagnoseRespository ds,
            ITjXmjgRespository Xmjg,
            ITjPacstpProvider Pacs,
            ITjJyjgbRepository Jyjgb,
            ITjPacsjgbRepository Pacsjgb,
        ICompositeBaseRepository repository) :
            base(repository)
        {
            zd = ds;
            xmjg = Xmjg;
            pacs = Pacs;
            jyjgb = Jyjgb;
            pacsjgb = Pacsjgb;
        }

        /// <summary>
        /// 诊断相关操作
        /// </summary>
        /// <param name="fromParms"></param>
        /// <returns></returns>
        public string GetData(Dictionary<string, string> fromParms)
        {
            dynamic messObj = null;
            var actionType = fromParms["actionType"].Trim();
            var userName = fromParms["_CurrentUserName"].Trim();
            switch (actionType)
            {
                //体检登记人员选择器
                case "TjrySelectorList":
                    {
                        var ksrq = fromParms["ksrq"].Trim();
                        var jsrq = fromParms["jsrq"].Trim();
                        var tjbh = fromParms["bh"].Trim();
                        var xm = fromParms["xm"].Trim();
                        var KS = fromParms["KS"].Trim();
                        var DW = fromParms["DW"].Trim();
                        var BM = fromParms["BM"].Trim();
                        var FZ = fromParms["FZ"].Trim();
                        var ZT = fromParms["ZT"].Trim();
                        var yggh = fromParms["_CurrentUserName"].Trim();
                        var page = int.Parse(fromParms["page"]);
                        var limit = int.Parse(fromParms["limit"]);
                        //var list = zd.TjrySelector(ksrq, jsrq);
                        messObj = zd.TjrySelector(ksrq, jsrq, tjbh, xm, KS, DW, BM, FZ, ZT, yggh, page, limit);
                        //messObj = new { Code = 0, count = 1000, data = list, msg = "ok" };
                    }
                    break;
                //诊台 小结
                case "zt_autoCalcul":
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var ksbh = fromParms["ksbh"].Trim();
                        var zhbh = fromParms["zhbh"].Trim();
                        var xjys = fromParms["xjys"].Trim();
                        var czy = fromParms["czy"].Trim();
                        var xjrq = fromParms["xjrq"].Trim();
                        var xmList = fromParms["xmlist"].Trim();

                        xjys = string.IsNullOrEmpty(xjys) ? userName : xjys;

                        czy = string.IsNullOrEmpty(czy) ? userName : czy;

                        xjrq = string.IsNullOrEmpty(xjrq) ?
                        DateTime.Now.ToString("yyyy-MM-dd") :
                        DateTime.Parse(xjrq).ToString("yyyy-MM-dd ");

                        try
                        {
                            //先获取项目
                            var jlmxList = JsonConvert.DeserializeObject<List<SimpleItemInfoDto>>(xmList);
                            //再保存仪器图片
                            var tp = fromParms.ContainsKey("tp") ? fromParms["tp"] : string.Empty;
                            List<string> list = new List<string>();
                            if (!string.IsNullOrEmpty(tp))
                            {
                                list = JsonConvert.DeserializeObject<List<string>>(tp);
                            }
                            zd.zt_autoCalcul(tjbh, ksbh, zhbh, xjys, czy, xjrq, jlmxList, list);
                            messObj = zd.zt_baseInfo(tjbh, userName);
                        }
                        catch (Exception e)
                        {
                            messObj = null;
                        }
                    }
                    break;
                case "zt_removeCalcul"://诊台 删除小结
                    {
                        dynamic baseInfo = null;
                        var tjbh = fromParms["tjbh"].Trim();
                        var ksbh = fromParms["ksbh"].Trim();
                        var zhbh = fromParms["zhbh"].Trim();
                        var flag = zd.zt_removeCalcul(tjbh, ksbh, zhbh);
                        baseInfo = zd.zt_baseInfo(tjbh, userName);
                        messObj = new { state = flag, ryxx = baseInfo };
                    }
                    break;
                case "zt_saveResult"://诊台 保存结果
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var ksbh = fromParms["ksbh"].Trim();
                        var zhbh = fromParms["zhbh"].Trim();
                        var xj = fromParms["xj"].Trim();
                        var jy = fromParms["jy"].Trim();
                        var xmList = fromParms["xmlist"].Trim();
                        var jlmxList = JsonConvert.DeserializeObject<List<SimpleItemInfoDto>>(xmList);

                        //再保存仪器图片
                        var tp = fromParms.ContainsKey("tp") ? fromParms["tp"] : string.Empty;
                        List<TjPacstp> tpList = new List<TjPacstp>();

                        if (!string.IsNullOrEmpty(tp))
                        {
                            var list = JsonConvert.DeserializeObject<List<string>>(tp);
                            for (var i = 0; i < list.Count; i++)
                            {
                                tpList.Add(new TjPacstp() { Tjbh = tjbh, Tjcs = 1, Zhxmbh = zhbh, Xh = i + 1, Pacstp = Convert.FromBase64String(list[i]) });
                            }
                        }

                        var flag = zd.zt_saveResult(tjbh, ksbh, zhbh, xj, jy, jlmxList, tpList);
                        dynamic baseInfo = zd.zt_baseInfo(tjbh, userName);
                        messObj = new { state = flag, ryxx = baseInfo };
                    }
                    break;
                case "zt_baseInfo"://诊台 人员项目基本信息获取
                    {
                        var key = fromParms["keyword"].Trim();
                        messObj = zd.zt_baseInfo(key, userName);
                    }
                    break;
                case "zt_allBaseInfo"://诊台 查看所有结果
                    {
                        var key = fromParms["keyword"].Trim();
                        messObj = zd.zt_baseInfo(key, "8888");
                    }
                    break;
                case "zt_GeneralItems"://一般诊台 人员项目基本信息获取
                    {
                        var key = fromParms["keyword"].Trim();
                        messObj = zd.zt_baseInfo(key, userName);
                    }
                    break;
                case "zt_xmcjJg"://诊台 常见结果获取
                    {
                        var key = fromParms["keyword"].Trim();
                        messObj = xmjg.GetList(p => p.Xmbh == key).OrderBy(p => p.Xssx);
                    }
                    break;
                case "suggestionUpdate"://诊断、疾病修改
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var ksbh = fromParms["ksbh"].Trim();
                        var zhbh = fromParms["zhbh"].Trim();
                        var jbbh = fromParms["jbbh"].Trim();
                        var type = fromParms["type"].Trim();

                        var flag = zd.suggestionUpdate(tjbh, ksbh, zhbh, jbbh, type);

                        dynamic baseInfo = null;
                        //if (flag)
                        //{
                        //    //获取所有信息
                        //    baseInfo = zd.zt_baseInfo(tjbh, userName);
                        //}
                        baseInfo = zd.zt_baseInfo(tjbh, userName);
                        messObj = new { state = flag, ryxx = baseInfo };
                    }
                    break;
                case "zj_suggestionUpdate"://总检诊断、疾病修改
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var ksbh = fromParms["ksbh"].Trim();
                        var zhbh = fromParms["zhbh"].Trim();
                        var jbbh = fromParms["jbbh"].Trim();
                        var type = fromParms["type"].Trim();
                        zd.suggestionUpdate(tjbh, ksbh, zhbh, jbbh, type);
                        messObj = zd.zj_baseData(tjbh);
                    }
                    break;
                case "zj_suggestionUpdateByMess"://总检诊断、疾病修改
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var ksbh = fromParms["ksbh"].Trim();
                        var zhbh = fromParms["zhbh"].Trim();
                        var jbbh = fromParms["jbbh"].Trim();
                        var type = fromParms["type"].Trim();
                        bool flag = zd.suggestionUpdate(tjbh, ksbh, zhbh, jbbh, type);
                        var baseInfo = zd.zj_baseData(tjbh);
                        messObj = new { state = flag, data = baseInfo };
                    }
                    break;
                case "zj_baseData"://总检 人员项目基本信息获取
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        messObj = zd.zj_baseData(tjbh);
                    }
                    break;
                case "zj_audit"://总检
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var zs = fromParms["zs"].Trim();
                        var jy = fromParms["jy"].Trim();
                        var zjys = fromParms["zjys"].Trim();
                        var zjrq = fromParms["zjrq"].Trim();
                        var tjbz = fromParms["tjbz"].Trim();
                        var tjjl = fromParms["tjjl"].Trim();
                        var fjrq = fromParms["fjrq"].Trim();
                        var fjbz = fromParms["fzbz"].Trim();
                        zd.zj_saveData(tjbh, zs, jy, zjys, zjrq, string.Empty, string.Empty, "1", false, tjbz, tjjl, fjrq, fjbz);
                        messObj = zd.zj_baseData(tjbh);
                    }
                    break;
                case "zj_unaudit"://取消总检
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var zs = fromParms["zs"].Trim();
                        var jy = fromParms["jy"].Trim();
                        var zjys = fromParms["zjys"].Trim();
                        var zjrq = fromParms["zjrq"].Trim();
                        var tjbz = fromParms["tjbz"].Trim();
                        var tjjl = fromParms["tjjl"].Trim();
                        var fjrq = fromParms["fjrq"].Trim();
                        var fjbz = fromParms["fzbz"].Trim();
                        zd.zj_saveData(tjbh, zs, jy, zjys, zjrq, string.Empty, string.Empty, "1", true, tjbz, tjjl, fjrq, fjbz);
                        messObj = zd.zj_baseData(tjbh);
                    }
                    break;
                case "zj_final"://审核
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var zs = fromParms["zs"].Trim();
                        var jy = fromParms["jy"].Trim();
                        var shys = fromParms["shys"].Trim();
                        var shrq = fromParms["shrq"].Trim();
                        var tjbz = fromParms["tjbz"].Trim();
                        var tjjl = fromParms["tjjl"].Trim();
                        var fjrq = fromParms["fjrq"].Trim();
                        var fjbz = fromParms["fzbz"].Trim();
                        zd.zj_saveData(tjbh, zs, jy, string.Empty, string.Empty, shys, shrq, "2", false, tjbz, tjjl, fjrq, fjbz);
                        messObj = zd.zj_baseData(tjbh);
                    }
                    break;
                case "zj_unfinal"://取消审核
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var zs = fromParms["zs"].Trim();
                        var jy = fromParms["jy"].Trim();
                        var shys = fromParms["shys"].Trim();
                        var shrq = fromParms["shrq"].Trim();
                        var tjbz = fromParms["tjbz"].Trim();
                        var tjjl = fromParms["tjjl"].Trim();
                        var fjrq = fromParms["fjrq"].Trim();
                        var fjbz = fromParms["fzbz"].Trim();
                        zd.zj_saveData(tjbh, zs, jy, string.Empty, string.Empty, shys, shrq, "2", true, tjbz, tjjl, fjrq, fjbz);
                        messObj = zd.zj_baseData(tjbh);
                    }
                    break;
                case "zj_save"://总检诊台保存
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var zs = fromParms["zs"].Trim();
                        var jy = fromParms["jy"].Trim();
                        var tjbz = fromParms["tjbz"].Trim();
                        var tjjl = fromParms["tjjl"].Trim();
                        var fjrq = fromParms["fjrq"].Trim();
                        var fjbz = fromParms["fzbz"].Trim();
                        zd.zj_saveData(tjbh, zs, jy, string.Empty, string.Empty, string.Empty, string.Empty, "3", true, tjbz, tjjl, fjrq, fjbz);
                        messObj = zd.zj_baseData(tjbh);
                    }
                    break;
                case "zj_mandatory"://强制结束
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var flag = zd.zj_mandatory(tjbh, userName, false);
                        messObj = new { state = flag };
                    }
                    break;
                case "zj_unmandatory"://取消强制
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var flag = zd.zj_mandatory(tjbh, userName, true);
                        messObj = new { state = flag };
                    }
                    break;
                case "zj_createResult"://自动总检
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var type = fromParms["type"].Trim();
                        var obj = zd.zj_createResult(tjbh, int.Parse(type));
                        messObj = new { state = true, Data = obj };
                    }
                    break;
                case "zj_SuggesstionOrder"://修改疾病排序号
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var valueStr = fromParms["list"].Trim();
                        var list = JsonConvert.DeserializeObject<List<KayValue>>(valueStr);
                        var obj = zd.zj_SuggesstionOrder(list, tjbh);
                        messObj = new { state = obj };
                    }
                    break;
                case "allpictures"://所有图片
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        messObj = pacs.GteAllByTjbh(tjbh);
                    }
                    break;
                case "zt_JynrUpdate"://更新建议内容
                    {
                        var zdbh = fromParms["zdbh"].Trim();
                        var jynr = fromParms["jynr"].Trim();
                        var tjbh = fromParms["tjbh"].Trim();
                        var zhbh = fromParms["zhbh"].Trim();
                        zd.zt_JynrUpdate(tjbh, zhbh, zdbh, jynr);
                        messObj = zd.zt_baseInfo(tjbh, userName);
                    }
                    break;
                case "zt_AddSuggesstionByXj"://根据小结自动添加诊断
                    {
                        var xj = fromParms["xj"].Trim();
                        var tjbh = fromParms["tjbh"].Trim();
                        var ksbh = fromParms["ksbh"].Trim();
                        var zhbh = fromParms["zhbh"].Trim();
                        zd.zt_AddSuggesstionByXj(tjbh, ksbh, zhbh, xj);
                        messObj = zd.zt_baseInfo(tjbh, userName);
                    }
                    break;
                case "zt_AddPic"://添加检查图片
                    {
                        var tjbh = fromParms["tjbh"].Trim();
                        var zhbh = fromParms["zhbh"].Trim();
                        var tp = fromParms["tp"].Trim();
                        var list = JsonConvert.DeserializeObject<List<string>>(tp);
                        List<TjPacstp> tpList = new List<TjPacstp>();
                        foreach (var i in list)
                        {
                            tpList.Add(new TjPacstp() { Tjbh = tjbh, Tjcs = 1, Zhxmbh = zhbh, Pacstp = Convert.FromBase64String(i) });
                        }

                        zd.zt_addPic(tjbh, 1, zhbh, tpList);
                        messObj = zd.zt_baseInfo(tjbh, userName);
                    }
                    break;
            }

            return JsonConvert.SerializeObject(messObj);
        }

        #region 外部接口使用

        /// <summary>
        /// 自动根据接口结果表计算小结数据并保存结果数据
        /// </summary>
        /// <param name="tjbh"></param>
        /// <param name="ksbh"></param>
        /// <param name="zhbh"></param>
        /// <returns></returns>
        public bool autoCalcul(string tjbh, string ksbh, string zhbh)
        {
            var tpList = new List<string>();
            var jlmxList = new List<SimpleItemInfoDto>();
           return zd.zt_autoCalcul(tjbh, ksbh, zhbh,string.Empty,string.Empty,string.Empty, jlmxList, tpList);
        }

        /// <summary>
        /// 删除小结
        /// </summary>
        /// <param name="tjbh"></param>
        /// <param name="ksbh"></param>
        /// <param name="zhbh"></param>
        /// <returns></returns>
        public bool removeCalcul(string tjbh, string ksbh, string zhbh)
        {
            return zd.zt_removeCalcul(tjbh, ksbh, zhbh);
        }
        #endregion

        /// <summary>
        /// 接收LIS数据，小结
        /// </summary>
        /// <param name="tjbh"></param>
        /// <param name="ksbh"></param>
        /// <param name="zhbh"></param>
        /// <param name="xjys"></param>
        /// <param name="czy"></param>
        /// <param name="xjrq"></param>
        /// <param name="jlmxList"></param>
        /// <returns></returns>
        public bool ReceiveLisResult(string tjbh, string ksbh, string zhbh, string xjys, string czy, string xjrq, List<LisXmmxDto> jlmxList)
        {

            xjrq = string.IsNullOrEmpty(xjrq) ?
            DateTime.Now.ToString("yyyy-MM-dd") :
            DateTime.Parse(xjrq).ToString("yyyy-MM-dd ");

            try
            {

                //先保存所有明细结果
                var flag = zd.Lis_SaveResult(tjbh, ksbh, zhbh, "", "", jlmxList);
                if (flag)
                {
                    //开始小结
                    zd.zt_autoCalcul(tjbh, ksbh, zhbh, xjys, czy, xjrq);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }


        /// <summary>
        /// 删除接收的LIS结果
        /// </summary>
        /// <param name="tjbh"></param>
        /// <param name="ksbh"></param>
        /// <param name="zhbh"></param>
        /// <param name="xjys"></param>
        /// <param name="czy"></param>
        /// <param name="xjrq"></param>
        /// <param name="jlmxList"></param>
        /// <returns></returns>
        public bool DeleteLisResult(string tjbh)
        {

            var flag = zd.lis_removeCalcul(tjbh);

            return flag;
        }

        public string HistoryAction(Dictionary<string, string> formParams)
        {
            string re = string.Empty;
            string type = formParams["actionType"];
            switch (type)
            {
                //加载基本数据
                case "BindHistoryData":
                    {
                        string dah = formParams["dah"];
                        var baseInfo = zd.GetBaseInfoByDah(dah);
                        var tjcsListData = zd.GetTjcsListByDah(dah);//体检次数
                        var ycjbListData = zd.GetYcjbListByDah(dah);//异常疾病
                        var ycxmListData = zd.GetYcxmListByDah(dah);//异常项目
                        re = JsonConvert.SerializeObject(new
                        {
                            retCode = "0",
                            baseInfo = baseInfo,
                            tjcsData = tjcsListData,
                            ycjbData = ycjbListData,
                            ycxmData = ycxmListData
                        });
                    }
                    break;
                //绑定自定义树
                case "BindCustomProjTree":
                    {
                        string dah = formParams["dah"];
                        /*
                         {ksbh:"01",ksmc:"科室1",zhList:[{zhbh:"0001",zhmc:"组合1",mxList:[{mxbh:"000001",mxmc:"明细1"}]}]}
                         */
                        //加载所有科室
                        var data = zd.GetCustomProj_Ks(dah);

                        re = JsonConvert.SerializeObject(data);
                    }
                    break;
                //绑定对比结果
                case "BindCustomCompareResult":
                    {
                        string dah = formParams["dah"];
                        string xmbh = formParams["xmbh"];
                        var data = zd.GetCustomCompareResultByDahXmbh(dah, xmbh);
                        re = JsonConvert.SerializeObject(data);
                    }
                    break;
                //通过姓名查找档案
                case "SearchBaseInfoByXm":
                    {
                        string xm = formParams["xm"];
                        var data = zd.GetDaListByXm(xm);
                        re = JsonConvert.SerializeObject(data);
                    }
                    break;
                case "AddHistoryRecord":
                    {
                        string tjbh = formParams["tjbh"];
                        string dah = formParams["dah"];

                        //判断是否存在
                        if (zd.IsExistHistoryRecord(tjbh, dah))
                        {
                            re = JsonConvert.SerializeObject(new
                            {
                                retCode = "1",
                                retMsg = "已存在"
                            });
                        }
                        else
                        {
                            //如果不存在就插入
                            if (zd.AddHistoryRecord(tjbh, dah))
                            {
                                re = JsonConvert.SerializeObject(new
                                {
                                    retCode = "0",
                                    retMsg = "插入成功"
                                });
                            }
                            else
                            {
                                re = JsonConvert.SerializeObject(new
                                {
                                    retCode = "-1",
                                    retMsg = "插入失败"
                                });
                            }
                        }
                    }
                    break;
                case "DelHistoryRecord":
                    {
                        string tjbh = formParams["tjbh"];
                        if (zd.DelHistoryRecord(tjbh))
                        {
                            re = JsonConvert.SerializeObject(new
                            {
                                retCode = "0",
                                retMsg = "删除成功"
                            });
                        }
                        else
                        {
                            re = JsonConvert.SerializeObject(new
                            {
                                retCode = "-1",
                                retMsg = "删除失败"
                            });
                        }
                    }
                    break;
                case "BindLstjbjbg":
                    {
                        string tjbh1 = formParams["Tjbh1"];
                        string tjbh2 = formParams["Tjbh2"];
                        string isNew = formParams["isNew"];
                        var data = zd.GetHistoryCompareReport(tjbh1, tjbh2, isNew);
                        re = JsonConvert.SerializeObject(new { retCode = "0", retData = data, retMsg = "" });
                    }
                    break;
                case "GetNormalProjSource":
                    {
                        string tjbh1 = formParams["tjbh1"];
                        string tjbh2 = formParams["tjbh2"];
                        var data = zd.GetNormalProjSource(tjbh1, tjbh2);
                        re = JsonConvert.SerializeObject(data);
                    }
                    break;
                case "GeneralNormalProjSource":
                    {
                        string tjbh1 = formParams["tjbh1"];
                        string tjbh2 = formParams["tjbh2"];
                        string xmbh = formParams["xmbh"];
                        if (zd.GeneralNormalProjData(tjbh1, tjbh2, xmbh))
                        {
                            var data = zd.GetHistoryCompareReport(tjbh1, tjbh2, "0");
                            re = JsonConvert.SerializeObject(new
                            {
                                retCode = "0",
                                retData = data,
                                retMsg = "保存成功"
                            });
                        }
                        else
                        {
                            re = JsonConvert.SerializeObject(new
                            {
                                retCode = "-1",
                                retData = "",
                                retMsg = "保存失败"
                            });
                        }
                    }
                    break;
                default:
                    {

                    }
                    break;
            }
            return re;
        }

        public string ReviewAction(Dictionary<string, string> formParams)
        {
            string re = string.Empty;

            string type = formParams["actionType"];
            switch (type)
            {
                case "BindBasicInfo":
                    {
                        string tjbh = formParams["tjbh"];
                        var dataUnckecked = zd.GetUncheckedData(tjbh);
                        var dataChecked = zd.GetCheckedData(tjbh);
                        re = JsonConvert.SerializeObject(new
                        {
                            retCode = "0",
                            UncheckedData = dataUnckecked,
                            CheckedData = dataChecked,
                            retMsg = "获取数据成功",
                            currYsbh = formParams["_CurrentUserName"]
                        });
                    }
                    break;
                case "SaveReviewOrder":
                    {
                        string sqys = formParams["_CurrentUserName"];
                        string tjbh = formParams["tjbh"];
                        string xmbh = formParams["xmbh"];
                        if (zd.AddFjsq(tjbh, sqys, xmbh))
                        {
                            re = JsonConvert.SerializeObject(new
                            {
                                retCode = "0",
                                retMsg = "保存成功"
                            });
                        }
                        else
                        {
                            re = JsonConvert.SerializeObject(new
                            {
                                retCode = "-1",
                                retMsg = "保存失败"
                            });
                        }
                    }
                    break;
                case "GetReviewProj":
                    {
                        string tjbh = formParams["tjbh"];
                        var data = zd.GetReviewProj(tjbh);
                        re = JsonConvert.SerializeObject(new
                        {
                            retCode = "0",
                            retData = data,
                            retMsg = "获取复查项目成功"
                        });
                    }
                    break;
                default:
                    {

                    }
                    break;
            }
            return re;
        }
    }
}
