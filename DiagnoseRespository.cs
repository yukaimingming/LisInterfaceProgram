using DBConfig;
using IRepository;
using Mapping;
using Normal;
using Repository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Utility;
using System.Text.RegularExpressions;
using IRepository.CompositeRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System.Data;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.SqlServer.Query.ExpressionTranslators.Internal;

namespace Repository.CompositeRepository
{
    /// <summary>
    /// 诊断相关逻辑
    /// </summary>
    public class DiagnoseRespository : CompositeBaseRepository, IDiagnoseRespository
    {

        //体检人员档案表
        ITjTjdabRespository tjDab;

        //项目代码表
        ITjXmdmRespository xmdmb;

        //项目常见结果
        ITjXmjgRespository xmjgb;

        //员工表
        ITjYgdmRespository ygdmb;

        //科室代码表
        ITjKsdmRespository ksdmb;

        //员工权科室时表
        ITjYgqsksRespository ygqxks;

        //系统参数表
        IGyXtcsRespository xtcsb;

        //种子表
        IGyIdentityRespository zzb;

        //自动诊断条件配置主表
        ITjZdzdjsRespository zdjsb;

        //自动诊断条件配置明细表（所有条件）
        ITjZdzdtjRespository zdtjb;

        //诊断建议表
        ITjSuggestionRespository zdjyb;

        //体检记录明细表
        ITjTjjlmxbRespository tjjlmxb;

        //体检疾病诊断小结
        ITjJbzdXjRespository jbzdxjb;

        //组合项目小结表
        ITjTjxjRespository tjxjb;

        //疾病情况表
        ITjJbqkRespository jbqkb;

        ITjBdsxxxxRespository bdsxxxxb;

        ITjTjdjbRespository tjdjb;

        ITjTjdjb2Respository tjdjb2;

        ITjDwdmbRespository tjDwdmb;
        ITjBmdmbRespository tjbmdmb;

        //检验结果表
        ITjJyjgbRepository jyjgb;

        //影像结果表
        ITjPacsjgbRepository pacsjgb;
        public DiagnoseRespository(
            ITjTjdjbRespository Tjdjb,
            ITjTjdabRespository TjDab,
            ITjXmjgRespository Xmjg,
            ITjYgdmRespository Ygdm,
            ITjKsdmRespository Ksdm,
            ITjYgqsksRespository Ygqxks,
            IGyXtcsRespository Xtcs,
            ITjXmdmRespository Xmdm,
            IGyIdentityRespository Zzb,
            ITjZdzdjsRespository Zdjs,
            ITjZdzdtjRespository Zdtj,
            ITjSuggestionRespository Zdjyb,
            ITjTjjlbRespository Tjjlb,
            ITjTjjlmxbRespository Tjjlmxb,
            ITjJbzdXjRespository Jbzdxj,
            ITjTjxjRespository Tjxjb,
            ITjJbqkRespository Jbqkb,
            ITjBdsxxxxRespository Bdsxxxxb,
            ITjTjdjb2Respository Tjdjb2,
            ITjDwdmbRespository _tjDwdmb,
            ITjBmdmbRespository _tjbmdmb,
            ITjJyjgbRepository Jyjgb,
            ITjPacsjgbRepository Pacsjgb,
        IDBConfigGroup dg
            ) : base(dg)
        {
            tjdjb = Tjdjb;
            tjDab = TjDab;
            xmjgb = Xmjg;
            ygdmb = Ygdm;
            ygqxks = Ygqxks;
            ksdmb = Ksdm;
            xtcsb = Xtcs;
            xmdmb = Xmdm;
            zzb = Zzb;
            zdjsb = Zdjs;
            zdtjb = Zdtj;
            zdjyb = Zdjyb;
            tjjlmxb = Tjjlmxb;
            jbzdxjb = Jbzdxj;
            tjxjb = Tjxjb;
            jbqkb = Jbqkb;
            bdsxxxxb = Bdsxxxxb;
            tjdjb2 = Tjdjb2;
            tjDwdmb = _tjDwdmb;
            tjbmdmb = _tjbmdmb;
            jyjgb = Jyjgb;
            pacsjgb = Pacsjgb;
        }

        #region 总检诊台相关函数

        /// <summary>
        /// 修改疾病的序号
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool zj_SuggesstionOrder(List<KayValue> values, string tjbh)
        {
            var data = jbqkb.GetList(p => p.Tjbh == tjbh);
            var list = data.Where(p => values.Select(s => s.JLXH).Contains(p.Jlxh.ToString())).ToList();
            list.ForEach(o => o.Pxh = int.Parse(values.Find(f => f.JLXH == o.Jlxh.ToString()).PXH));
            return Convert.ToBoolean(jbqkb.UpdateRangeAndSave(list));
        }

        /// <summary>
        /// 获取体检者的总检基础数据
        /// </summary>
        /// <returns>
        /// new { 
        /// ItmsCount = 组合项目数量, 
        /// XjCount= 已小结数量, 
        /// Xjlist = 小结数据, 
        /// Zdxx= 疾病信息, 
        /// BaseInfo = 基本信息, 
        /// Zs = 综述, 
        /// Jy = 建议 
        /// }</returns>
        public dynamic zj_baseData(string tjbh)
        {
            //DB类对象
            var ksb = db.TjKsdm.AsNoTracking();
            var jbb = db.TjJbqk.AsNoTracking();
            var zdb = db.TjSuggestion.AsNoTracking();

            var zhxmList = db.TjTjjlmxb.AsNoTracking().Where(p => p.Tjbh == tjbh && p.Sfzh == "1").ToList();
            var itmsCount = zhxmList.Count;
            var xjlist = tjxjb.GetList(p => p.Tjbh == tjbh, true);
            var xjCount = xjlist.Where(p => p.Jsbz == "1").Count();
            var baseInfo = tjdjb.Get(p => p.Tjbh == tjbh, true);
            var extendsInfo = tjdjb2.Get(p => p.Tjbh == tjbh, true);
            var qz = xjlist.Where(p => p.Jsbz == null || p.Jsbz == "0").Count();
            var hf = xjlist.Where(p => p.Qzjs == "1").Count();
            var zjys = ygdmb.GetList(p => p.Zjqx == "1");

            //诊断、疾病信息
            var zdxx = (from i in jbb
                        join j in zdb on i.Jbbm equals j.Jbbh into sub1
                        from sub1_1 in sub1.DefaultIfEmpty()
                        join k in ksb on i.Ksbm equals k.Ksbm into sub2
                        from sub2_1 in sub2.DefaultIfEmpty()
                        where i.Tjbh == tjbh
                        //orderby sub2_1.Bgsx ascending
                        orderby i.Pxh ascending
                        select new
                        {
                            ZHBH = i.Zhbh,
                            JLXH = i.Jlxh,
                            TJBH = i.Tjbh,
                            JBBM = i.Jbbm,
                            JBMC = i.Jbmc,
                            KSBM = i.Ksbm,
                            KSMC = sub2_1.Ksmc,
                            ZDJB = sub1_1.Zdjb,
                            BGSX = sub2_1.Bgsx,
                            JGLX = sub1_1.Jglx,
                            XSSX = sub1_1.Xssx,
                            SFJB = i.Sfjb,
                            SFSF = sub1_1.Sfsf,
                            SFSJ = sub1_1.Sfsj,
                            DXTZ = sub1_1.Dxtz,
                            TSMC = sub1_1.Mc,
                            PXH = i.Pxh
                        }).ToList();

            var fjrq = extendsInfo.Yyfjrq.HasValue ? extendsInfo.Yyfjrq.Value.ToString("yyyy-MM-dd") : string.Empty;
            return new
            {
                Qz = Convert.ToBoolean(qz),
                Hf = Convert.ToBoolean(hf),
                ItmsCount = itmsCount,
                XjCount = xjCount,
                XmList = zhxmList,
                Xjlist = xjlist,
                Zdxx = zdxx,
                BaseInfo = baseInfo,
                ExtendsInfo = extendsInfo,
                Fjrq = fjrq,
                Zs = baseInfo.Zs,
                Jy = baseInfo.Jy,
                Zjys = zjys,
                Zjrq = baseInfo.Zjrq == null ? string.Empty : baseInfo.Zjrq.Value.ToString("yyyy-MM-dd"),
                Shrq = baseInfo.Shrq == null ? string.Empty : baseInfo.Shrq.Value.ToString("yyyy-MM-dd")
            };
        }

        /// <summary>
        /// 保存总检数据
        /// </summary>
        /// <param name="tjbh">体检编号</param>
        /// <param name="zs">综述数据</param>
        /// <param name="jy">建议数据</param>
        /// <param name="zjys">总检医生</param>
        /// <param name="zjrq">总检日期</param>
        /// <param name="shys">审核医生</param>
        /// <param name="shrq">审核日期</param>
        /// <param name="actionType">是总检还是审核。 1：总检，2：审核 其他：保存</param>
        /// <param name="isCancel">是否取消</param>
        /// <returns></returns>
        public bool zj_saveData(
            string tjbh, string zs, string jy, string zjys,
            string zjrq, string shys, string shrq, string actionType,
            bool isCancel, string tjbz, string tjjl, string fjrq, string fzbz
            )
        {
            using (var trans = this.BeginTrans())
            {
                try
                {
                    var baseInfo = tjdjb.Get(p => p.Tjbh == tjbh);

                    var extendsInfo = tjdjb2.Get(p => p.Tjbh == tjbh);

                    if (actionType == "1")//总检
                    {
                        if (isCancel)//取消总检
                        {
                            baseInfo.Sumover = "0";
                            baseInfo.Tjzt = 2;
                            baseInfo.Zjys = string.Empty;
                            baseInfo.Zjrq = null;
                        }
                        else//总检
                        {
                            baseInfo.Sumover = "9";
                            baseInfo.Tjzt = 3;
                            baseInfo.Zjys = zjys;
                            //baseInfo.Zjrq = DateTime.Parse(zjrq);
                            baseInfo.Zjrq = DateTime.Now;
                        }
                    }
                    else if (actionType == "2")//审核
                    {
                        if (isCancel)//取消审核
                        {
                            baseInfo.Sumover = "9";
                            baseInfo.Tjzt = 3;
                            baseInfo.Shys = string.Empty;
                            baseInfo.Shrq = null;
                        }
                        else//审核
                        {
                            baseInfo.Sumover = "1";
                            baseInfo.Tjzt = 4;
                            baseInfo.Shys = shys;
                            //baseInfo.Shrq = DateTime.Parse(shrq);
                            baseInfo.Shrq = DateTime.Now;
                        }
                    }

                    baseInfo.Zs = zs;
                    baseInfo.Jy = jy;

                    if (!string.IsNullOrEmpty(tjbz))
                        baseInfo.Tjbz = tjbz;

                    if (!string.IsNullOrEmpty(tjjl))
                        extendsInfo.Tjjl = decimal.Parse(tjjl);

                    if (!string.IsNullOrEmpty(fjrq))
                        extendsInfo.Yyfjrq = DateTime.Parse(fjrq);

                    if (!string.IsNullOrEmpty(fzbz))
                        extendsInfo.Fjbz = fzbz;

                    tjdjb.Update(baseInfo);
                    tjdjb2.Update(extendsInfo);
                    this.SaveChanges();
                    trans.Commit();
                    //return Convert.ToBoolean(tjdjb.UpdateAndSave(baseInfo));
                    return true;
                }
                catch (Exception ex)
                {

                    trans.Rollback();
                    return false;
                }
            }
        }

        /// <summary>
        /// 强制结束
        /// </summary>
        /// <param name="tjbh">体检编号</param>
        /// <param name="currUser">操作人员</param>
        /// <param name="isCancel">是否取消强制结束</param>
        /// <returns></returns>
        public bool zj_mandatory(string tjbh, string currUser, bool isCancel)
        {
            using (var tran = this.BeginTrans())
            {
                try
                {
                    var items = tjjlmxb.GetList(p => p.Tjbh == tjbh);
                    var unxjList = tjxjb.GetList(p => p.Tjbh == tjbh).ToList();
                    if (!isCancel)
                    {

                        unxjList = unxjList.Where(p => (p.Jsbz == null || p.Jsbz.Trim() == "0")).ToList();
                        items = items.Where(p => unxjList.Select(s => s.Zhbh).Contains(p.Zhbh) && p.Sfzh == "0").ToList();
                        items.ForEach((e) =>
                        {
                            e.Jg = "未检";
                            e.Jcys = currUser;
                            e.Jcrq = DateTime.Now;
                        });

                        unxjList.ForEach((e) =>
                        {
                            e.Jsbz = "1";
                            e.Qzjs = "1";
                            e.Xj = "未检";
                            e.Xjys = currUser;
                            e.Czy = currUser;
                            e.Xjrq = DateTime.Now;
                        });
                    }
                    else
                    {
                        unxjList = unxjList.Where(p => p.Qzjs == "1").ToList();
                        items = items.Where(p => unxjList.Select(s => s.Zhbh).Contains(p.Zhbh) && p.Sfzh == "0").ToList();
                        items.ForEach((e) =>
                        {
                            e.Jg = "";
                            e.Jcys = "";
                            e.Jcrq = null;
                        });
                        unxjList.ForEach((e) =>
                        {
                            e.Jsbz = "0";
                            e.Qzjs = "0";
                            e.Xj = string.Empty;
                            e.Xjys = string.Empty;
                            e.Czy = string.Empty;
                            e.Xjrq = null;
                        });
                    }
                    tjjlmxb.UpdateRangeAndSave(items);
                    tjxjb.UpdateRangeAndSave(unxjList);
                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    return false;
                }
            }
        }

        /// <summary>
        /// 自动总检
        /// </summary>
        /// <param name="tjbh"></param>
        /// <param name="createType">生成类别 1：按照jbqkb的内容生成综述和建议。 2：按照小结表的建议内容生成综述建议。默认按照1生成</param>
        /// <returns></returns>
        public dynamic zj_createResult(string tjbh, int createType = 1)
        {
            int count = 1;
            var jb = new StringBuilder();
            var zs = new StringBuilder();
            var jy = new StringBuilder();
            if (createType == 3)
            {
                var items = db.TjTjxj.Where(p => p.Tjbh == tjbh).
                   Join(db.TjXmdm.Where(p => p.Sfzh == "1"), l => l.Zhbh, r => r.Xmbh, (l, r) => new
                   {
                       XMMC = r.Xmmc,
                       XMBH = r.Xmbh,
                       XJJL = l.Xj
                   }).Join(db.TjJbqk.Where(p => p.Tjbh == tjbh), l => l.XMBH, r => r.Zhbh, (l, r) => new
                   {
                       Xmmc = l.XMMC,
                       Xmbh = l.XMBH,
                       Jbmc = r.Jbmc,
                       Jbbm = r.Jbbm,
                       Jy = r.Jynr,
                       Ksbm = r.Ksbm,
                       Jlxh = r.Jlxh,
                       Tjbh = r.Tjbh,
                       Pxh = r.Pxh,
                       Xj = l.XJJL
                   }).OrderBy(o => o.Pxh).ToList();

                var xjList = items.GroupBy(g => new { g.Xmmc, g.Xmbh, g.Ksbm }).OrderBy(o => o.Key.Ksbm).ThenBy(to => to.Key.Xmmc).ToList();

                for (int i = 0; i < xjList.Count; i++)
                {
                    var groupItems = xjList[i].ToList();
                    var xj = (groupItems.Count <= 0) ? string.Empty : groupItems[0].Xj;
                    jb.AppendLine(string.Format("{0}、{1}：", i + 1, xjList[i].Key.Xmmc));
                    jb.AppendLine(string.Format("     {0}", CleanString(xj, true)));
                    if (!string.IsNullOrEmpty(xj))
                        jb.AppendLine(string.Empty);
                }

                for (int j = 0; j < items.Count; j++)
                {
                    var item = items[j];
                    //--------建议--------
                    jy.AppendLine(string.Format("{0}、[{1}]", count, item.Jbmc));
                    jy.AppendLine(string.Format("{0}{1}", "", CleanString(item.Jy, true)));
                    if (!string.IsNullOrEmpty(item.Jy))
                        jy.AppendLine(string.Empty);
                    count++;
                }
            }
            else if (createType == 2)
            {
                var items = db.TjTjxj.Where(p => p.Tjbh == tjbh).
                    Join(db.TjXmdm.Where(p => p.Sfzh == "1"), l => l.Zhbh, r => r.Xmbh, (l, r) => new
                    {
                        XMMC = r.Xmmc,
                        XMBH = r.Xmbh
                    }).Join(db.TjJbqk.Where(p => p.Tjbh == tjbh), l => l.XMBH, r => r.Zhbh, (l, r) => new
                    {
                        Xmmc = l.XMMC,
                        Xmbh = l.XMBH,
                        Jbmc = r.Jbmc,
                        Jbbm = r.Jbbm,
                        Jy = r.Jynr,
                        Ksbm = r.Ksbm,
                        Jlxh = r.Jlxh,
                        Tjbh = r.Tjbh,
                        Pxh = r.Pxh
                    }).OrderBy(o => o.Pxh).ToList();

                var xjList = items.GroupBy(g => new { g.Xmmc, g.Xmbh, g.Ksbm }).OrderBy(o => o.Key.Ksbm).ThenBy(to => to.Key.Xmmc).ToList();

                for (int i = 0; i < xjList.Count; i++)
                {
                    jb.AppendLine(string.Format("{0}、{1}：", i + 1, xjList[i].Key.Xmmc));

                    var subItem = items.Where(p => p.Xmbh == xjList[i].Key.Xmbh).OrderBy(o => o.Pxh).ToList();

                    for (int j = 0; j < subItem.Count; j++)
                    {
                        var item = subItem[j];
                        //--------疾病汇总--------
                        jb.AppendLine(string.Format("     ({0}) {1}；", j + 1, item.Jbmc));
                        count++;
                    }
                    jb.AppendLine(string.Empty);
                }

                count = 1;
                for (int j = 0; j < items.Count; j++)
                {
                    var item = items[j];
                    //--------建议--------
                    jy.AppendLine(string.Format("{0}、[{1}]", count, item.Jbmc));
                    jy.AppendLine(string.Format("{0}{1}", "", CleanString(item.Jy, true)));
                    if (!string.IsNullOrEmpty(item.Jy))
                        jy.AppendLine(string.Empty);
                    count++;
                }
            }
            else if (createType == 1)
            {
                var xjList = db.TjTjxj.Where(p => p.Tjbh == tjbh).
                   Join(db.TjXmdm.Where(p => p.Sfzh == "1"), l => l.Zhbh, r => r.Xmbh, (l, r) => new
                   {
                       XMMC = r.Xmmc,
                       XMBH = r.Xmbh
                   }).Join(db.TjJbqk.Where(p => p.Tjbh == tjbh), l => l.XMBH, r => r.Zhbh, (l, r) => new
                   {
                       Xmmc = l.XMMC,
                       Xmbh = l.XMBH,
                       Jbmc = r.Jbmc,
                       Jbbm = r.Jbbm,
                       Jy = r.Jynr,
                       Ksbm = r.Ksbm,
                       Jlxh = r.Jlxh,
                       Tjbh = r.Tjbh,
                       Pxh = r.Pxh
                   }).OrderBy(o => o.Pxh).ToList();

                for (int i = 0; i < xjList.Count; i++)
                {
                    var item = xjList[i];
                    //--------疾病汇总--------
                    jb.AppendLine(string.Format("{0}、{1}；", count, item.Jbmc));

                    //--------建议--------
                    jy.AppendLine(string.Format("{0}、[{1}]", count, item.Jbmc));
                    jy.AppendLine(string.Format("{0}{1}", "", CleanString(item.Jy, true)));
                    if (!string.IsNullOrEmpty(item.Jy))
                        jy.AppendLine(string.Empty);
                    count++;
                }
            }
            return new { Jy = jy.ToString(), Zs = zs.ToString(), Jb = jb.ToString() };
        }

        #endregion

        #region 诊断(医生诊台)相关函数
        /// <summary>
        /// 修改tj_jbqkb表里某一个疾病的建议内容
        /// </summary>
        /// <returns></returns>
        public bool zt_JynrUpdate(string tjbh, string zhbh, string jbbh, string jynr)
        {
            var xj = tjxjb.Get(p => p.Tjbh == tjbh && p.Zhbh == zhbh);
            var jb = jbqkb.Get(p => p.Tjbh == tjbh && p.Jbbm == jbbh && p.Zhbh == zhbh);

            if (jb != null)
            {
                using (var trans = this.BeginTrans())
                {
                    try
                    {
                        //回车换行过滤，格式定义，只能换一行，不可多换行。
                        jynr = CleanString(jynr, true) + "\r\n";

                        //跟新小结表的小结内容
                        if (xj != null)
                        {
                            xj.Jy = xj.Jy.Replace(jb.Jynr, jynr);
                            tjxjb.Update(xj);
                        }

                        //更细疾病表里的建议内容
                        jb.Jynr = jynr;
                        jbqkb.Update(jb);

                        this.SaveChanges();
                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 根据小结自动添加诊断
        /// </summary>
        /// <returns></returns>
        public bool zt_AddSuggesstionByXj(string tjbh, string ksbh, string zhbh, string xj)
        {
            var jbArr = jbqkb.GetList(p => p.Tjbh == tjbh);
            var zdArr = zdjyb.GetList(p =>
             p.Ksbm.Trim() == ksbh.Trim() &&
             (xj.Trim().Contains(p.Mc.Trim()) || xj.Trim() == p.Mc.Trim()) &&
             !jbArr.Select(s => s.Jbmc).Contains(p.Mc)); //根据小结获取诊断并去重

            //using (var trans = this.BeginTrans())
            //{
            try
            {
                foreach (var item in zdArr)
                {
                    suggestionUpdate(tjbh, ksbh, zhbh, item.Bh.ToString(), "add");
                }

                var xjItem = tjxjb.Get(p => p.Tjbh == tjbh && p.Zhbh == zhbh);
                if (xjItem != null)
                {
                    xj = xj.EndsWith("；") ? xj : (xj + "；");
                    xjItem.Xj = xj;
                    tjxjb.UpdateAndSave(xjItem);
                }

                //trans.Commit();
                return true;
            }
            catch
            {
                //trans.Rollback();
                return false;
            }
            //}
            //return false;
        }

        /// <summary>
        /// 诊断、疾病的修改
        /// </summary>
        /// <returns></returns>
        public bool suggestionUpdate(string tjbh, string ksbh, string zhbh, string jbbh, string type)
        {
            //已总检，就停止
            if (CheckedState(tjbh)) return false;

            using (var tran = this.BeginTrans())
            {
                try
                {
                    var xj = tjxjb.Get(p => p.Tjbh == tjbh && p.Ksbm.Trim() == ksbh && p.Zhbh.Trim() == zhbh);

                    if (xj == null) return false;

                    switch (type.ToLower())
                    {
                        case "add":
                            {
                                var zd = zdjyb.Get(p => p.Bh == decimal.Parse(jbbh));
                                if (zd == null) { return false; }

                                var jy = string.Empty;

                                addJbqk(ref jy, zd.Mc, tjbh, ksbh, "", zhbh, "", true);

                                xj.Xj = xj.Xj.Replace("未见异常", string.Empty).Replace("未见明显异常", string.Empty);

                                xj.Xj = (!xj.Xj.EndsWith("。") && !xj.Xj.EndsWith("；")) && !
                                    string.IsNullOrEmpty(xj.Xj) ? xj.Xj + "；" : xj.Xj;
                                //string checkSte = "正常,未见异常,未见明显异常,未检";
                                xj.Xj += zd.Mc + "；";
                                //xj.Jy += jy;
                                var tempJy = xj.Jy;
                                xj.Jy = string.Empty;

                                //通过此方式将数据库里的数据和还没入库的数据一起查询出来处理
                                db.TjJbqk.Where(p => p.Tjbh == tjbh && p.Zhbh == zhbh).OrderByDescending(p => p.Jbmc).ToList();
                                var jbqkArr = db.TjJbqk.Local.Where(p => p.Tjbh == tjbh && p.Zhbh == zhbh).OrderByDescending(p => p.Jbmc).ToList();

                                foreach (var item in jbqkArr)
                                {

                                    xj.Jy += !string.IsNullOrEmpty(item.Jynr) ? ("[" + item.Jbmc + "]" + "：" + "\r" + CleanString(item.Jynr, true) + "\r\n\r\n") : string.Empty;
                                }
                                xj.Jy = string.IsNullOrEmpty(xj.Jy) ? tempJy : xj.Jy;
                            }
                            break;
                        case "remove":
                            {
                                var jb = jbqkb.GetList(p => p.Tjbh == tjbh && p.Ksbm.Trim() == ksbh && p.Zhbh == zhbh && p.Jbbm.Trim() == jbbh).FirstOrDefault();
                                //var jb = jbqkb.GetList(p => p.Tjbh == tjbh && p.Jbbm.Trim() == jbbh).FirstOrDefault();

                                if (jb == null) { return false; }

                                var tempJy = ("[" + jb.Jbmc + "]" + "：\r" + jb.Jynr + "\r\n");
                                var sArray = Regex.Split(xj.Xj, "；", RegexOptions.IgnoreCase);

                                //建议的处理
                                xj.Jy = xj.Jy.Replace(tempJy, string.Empty);

                                //处理小结最后一个 。 号，避免下文中分割失败，导致误删除
                                xj.Xj = xj.Xj.EndsWith("。") ? xj.Xj.EndsWith("。") + "；" : xj.Xj;

                                //小结的处理
                                if (sArray.Length > 0)
                                {
                                    for (int i = 0; i < sArray.Length; i++)
                                    {
                                        if (sArray[i].Trim().EndsWith(jb.Jbmc.Trim()) ||
                                            sArray[i].Trim().EndsWith(jb.Jbmc.Trim() + "。") ||
                                            sArray[i].Trim().EndsWith(jb.Jbmc + "。"))
                                        {
                                            sArray[i] = string.Empty;
                                        }
                                    }
                                    xj.Xj = String.Join("；", sArray.Where(p => p != string.Empty));
                                    if ((!xj.Xj.Trim().EndsWith("。")) && xj.Xj.Trim() != string.Empty)
                                    {
                                        xj.Xj += "。";
                                    }
                                }
                                jbqkb.Remove(jb);
                            }
                            break;
                    }

                    tjxjb.Update(xj);
                    this.SaveChanges();
                    tran.Commit();
                    return true;
                }
                catch (Exception e)
                {
                    tran.Rollback();
                    return false;
                }
            }
        }

        /// <summary>
        /// 保存结果，不总结
        /// </summary>
        /// <returns></returns>
        /// <param name="tjbh">体检编号</param>
        /// <param name="ksbh">科室编号</param>
        /// <param name="zhbh">组合项目编号</param>
        /// <param name="xj">小结文本信息</param>
        /// <param name="jynr">建议内容文本信息</param>
        /// <param name="splist">明细项目集合</param>
        /// <param name="tpList">图片集合</param>
        /// <param name="jcsj">检查所见</param>
        /// <returns>当前组合下的所有明细记录</returns>
        public bool zt_saveResult(string tjbh, string ksbh, string zhbh, string xj, string jynr, List<SimpleItemInfoDto> splist, List<TjPacstp> tpList = null, string jcsj = "",string hbxm="")
        {
            //已总检，就停止
            if (CheckedState(tjbh)) return false;

            using (var tran = BeginTrans())
            {
                try
                {
                    var arr = tjjlmxb.GetList(p => p.Sfzh != "1" && p.Tjbh == tjbh && p.Zhbh == zhbh);
                    List<TjTjjlmxb> mxlist = new List<TjTjjlmxb>();
                    //jcsj=检查所见，是tj_pacsjgb里 pacs项目的结果，因为此表只储存组合项目，所以它既有结果也有小结，
                    //所以需要将pacs的结果单独处理不按照检验和体检的方式处理
                    if (string.IsNullOrEmpty(jcsj))
                    {
                        mxlist = arr.Where(p => splist.Select(o => o.XMBH).Contains(p.Xmbh)).ToList();
                        mxlist.ForEach(p =>
                        {
                            var s = splist.Find(f => f.XMBH == p.Xmbh);
                            if (!string.IsNullOrEmpty(s.DW))
                            {
                                p.Xmdw = s.DW;
                            }
                            if (!string.IsNullOrEmpty(s.CKFW))
                            {
                                p.Ckfw = s.CKFW;
                            }
                            p.Jg = s.JG;
                        });
                    }
                    else
                    {
                        mxlist = arr;
                        mxlist.ForEach(p => p.Jg = jcsj);
                    }

                    //生成组合项目的小结
                    var xjb = tjxjb.Get(p => p.Tjbh == tjbh && p.Ksbm.Trim() == ksbh && p.Zhbh == zhbh);
                    if (xjb != null)
                    {
                        xjb.Xj = xj;
                        xjb.Jy = jynr;

                        if (!string.IsNullOrEmpty(hbxm))
                        {
                            xjb.Hbxm = hbxm;
                        }
                       
                        tjxjb.Update(xjb);
                    }
                    else
                    {
                        xjb = new TjTjxj();
                        xjb.Xj = xj;
                        xjb.Jy = jynr;
                        xjb.Ksbm = ksbh;
                        xjb.Tjbh = tjbh;
                        xjb.Zhbh = zhbh;

                        if (!string.IsNullOrEmpty(hbxm))
                        {
                            xjb.Hbxm = hbxm;
                        }

                        tjxjb.Add(xjb);
                    }

                    if (tpList != null && tpList.Count > 0)
                    {
                        var list = db.TjPacstp.Where(p => p.Tjbh == tjbh && p.Zhxmbh == zhbh);
                        db.TjPacstp.RemoveRange(list);
                        db.TjPacstp.AddRange(tpList);
                    }

                    tjjlmxb.UpdateRange(mxlist);
                    tjjlmxb.SaveChanges();
                    tran.Commit();
                    return true;
                }
                catch (Exception e)
                {
                    tran.Rollback();
                    return false;
                }
            }
        }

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
        public bool ReceiveLisResult(string tjbh, string xjys, string czy, string xjrq, List<LisXmmxDto> jlmxList, List<TjTjjlmxb> tjs)
        {

            xjrq = string.IsNullOrEmpty(xjrq) ?
            DateTime.Now.ToString("yyyy-MM-dd") :
            DateTime.Parse(xjrq).ToString("yyyy-MM-dd ");
            using (var tran = BeginTrans())
            {
                try
                {
                    tjs.ForEach(t =>
                    {
                        var flag = Lis_SaveResult(tjbh, t.Ksbm.Trim(), t.Zhbh, "", "", jlmxList.Where(s => s.ZHBH == t.Zhbh).ToList());
                        if (flag)
                        {
                            //开始小结
                            zt_autoCalcul_detail(tjbh, t.Ksbm.Trim(), t.Zhbh, xjys, czy, xjrq);
                        }
                    });
                    //db.SaveChanges();
                    //修改体检状态
                    SetMedicalState(tjbh);
                    tran.Commit();
                    return true;
                }
                catch (Exception e)
                {
                    tran.Rollback();
                    return false;
                }
            }
        }

        /// <summary>
        /// 接收LIS保存结果，不总结
        /// </summary>
        /// <param name="mxlist">当前组合下的所有明细记录</param>
        /// <returns></returns>
        public bool Lis_SaveResult(string tjbh, string ksbh, string zhbh, string xj, string jynr, List<LisXmmxDto> splist)
        {
            //已总检，就停止
            if (CheckedState(tjbh)) return false;

            try
            {
                var mxlist = tjjlmxb.GetList(p => splist.Select(o => o.XMBH).Contains(p.Xmbh) &&
                p.Sfzh != "1" && p.Tjbh == tjbh && p.Zhbh == zhbh);
                mxlist.ForEach(p => p.Jg = splist.Find(s => s.XMBH == p.Xmbh).JG);
                mxlist.ForEach(p =>
                {
                    p.Jg = splist.Find(s => s.XMBH == p.Xmbh).JG;
                    p.Ckfw = splist.Find(s => s.XMBH == p.Xmbh).CKFW;
                    p.Xmdw = splist.Find(s => s.XMBH == p.Xmbh).XMDW;
                });

                //生成组合项目的小结
                var xjb = tjxjb.Get(p => p.Tjbh == tjbh && p.Ksbm.Trim() == ksbh && p.Zhbh == zhbh);
                if (xjb != null)
                {
                    xjb.Xj = xj;
                    xjb.Jy = jynr;
                    tjxjb.Update(xjb);
                }
                else
                {
                    xjb = new TjTjxj();
                    xjb.Xj = xj;
                    xjb.Jy = jynr;
                    xjb.Ksbm = ksbh;
                    xjb.Tjbh = tjbh;
                    xjb.Zhbh = zhbh;
                    tjxjb.Add(xjb);
                }

                tjjlmxb.UpdateRange(mxlist);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        /// <summary>
        /// 批量增加检查图片，增加之前，先删除已有zhbh的图片
        /// </summary>
        /// <param name="tjbh"></param>
        /// <param name="tjcs"></param>
        /// <param name="zhbh"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public bool zt_addPic(string tjbh, int tjcs, string zhbh, List<TjPacstp> tpList)
        {
            using (var tran = BeginTrans())
            {
                try
                {
                    var list = db.TjPacstp.Where(p => p.Tjbh == tjbh && p.Zhxmbh == zhbh);
                    db.TjPacstp.RemoveRange(list);
                    db.TjPacstp.AddRange(tpList);
                    db.SaveChanges();
                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                }
            }
            return false;
        }

        /// <summary>
        /// 删除小结
        /// </summary>
        /// <param name="tjbh"></param>
        /// <param name="zhbh"></param>
        /// <returns></returns>
        public bool zt_removeCalcul(string tjbh, string ksbh, string zhbh, bool xjFlag = true)
        {
            bool flag = false;

            //已总检，就停止
            if (CheckedState(tjbh)) return false;

            using (var tran = BeginTrans())
            {
                try
                {
                    var xjb = db.TjTjxj;
                    var jbb = jbqkb;

                    //修改小结表的数据，并将JSBZ修改成1，则完成删除动作，其实就是修改数据而已
                    //生成组合项目的小结
                    var xmxj = xjb.Where(p => p.Tjbh == tjbh && p.Ksbm.Trim() == ksbh && p.Zhbh == zhbh).FirstOrDefault();
                    if (xmxj != null)
                    {
                        xmxj.Xjrq = null;
                        xmxj.Xjys = string.Empty;
                        xmxj.Czy = string.Empty;
                        xmxj.Xgr = string.Empty;
                        if (xjFlag)
                        {
                            xmxj.Xj = string.Empty;
                        }
                        xmxj.Jy = string.Empty;
                        xmxj.Jsbz = "0";
                        xmxj.Tpzt = "0";

                        xjb.Update(xmxj);
                    }

                    //弄出疾病已生成的疾病数据
                    var proDellist = jbb.GetList(p => p.Zhbh == zhbh && p.Tjbh == tjbh && p.Ksbm == ksbh);
                    jbb.RemoveRange(proDellist);

                    //暂时屏蔽这处 by:wanghu  at:2020-10-27
                    //var list = db.TjPacstp.Where(p => p.Tjbh == tjbh && p.Zhxmbh == zhbh);
                    //db.TjPacstp.RemoveRange(list);
                    //db.SaveChanges();

                    SetMedicalState(tjbh);//此方法自带 SaveChanges
                    tran.Commit();
                    flag = true;
                }
                catch (Exception e)
                {
                    tran.Rollback();
                    flag = false;
                }
            }

            return flag;
        }

        /// <summary>
        /// LIS根据接口删除小结
        /// </summary>
        /// <param name="tjbh"></param>
        /// <param name="zhbh"></param>
        /// <returns></returns>
        public bool lis_removeCalcul(string tjbh)
        {
            bool flag = false;

            //已总检，就停止
            if (CheckedState(tjbh)) return false;

            using (var tran = BeginTrans())
            {
                try
                {
                    var xjb = db.TjTjxj;
                    var jbb = jbqkb;

                    var delxm = xjb.Where(t => t.Tjbh == tjbh).Join(db.TjKsdm.Where(p => p.Jgly == "1"), l => l.Ksbm, r => r.Ksbm, (l, r) =>
                      new { l.Tjbh, l.Zhbh, r.Jgly }).ToList();

                    //修改小结表的数据，并将JSBZ修改成1，则完成删除动作，其实就是修改数据而已
                    //生成组合项目的小结
                    var xmxj = xjb.Where(p => delxm.Select(o => o.Zhbh).Contains(p.Zhbh)).ToList();
                    var proDellist = new List<TjJbqk>();
                    xmxj.ForEach(p =>
                    {
                        p.Xjrq = null;
                        p.Xjys = string.Empty;
                        p.Czy = string.Empty;
                        p.Xgr = string.Empty;
                        p.Xj = string.Empty;
                        p.Jy = string.Empty;
                        p.Jsbz = "0";
                        p.Tpzt = "0";

                        //弄出疾病已生成的疾病数据
                        proDellist = jbb.GetList(j => j.Zhbh == p.Zhbh && j.Tjbh == tjbh && j.Ksbm == p.Ksbm.Trim());
                        if (proDellist != null && proDellist.Count > 0)
                        {
                            jbb.RemoveRange(proDellist);
                        }
                    });
                    xjb.UpdateRange(xmxj);
                    jbb.SaveChanges();
                    tran.Commit();
                    flag = true;
                }
                catch (Exception e)
                {
                    tran.Rollback();
                    flag = false;
                }
            }

            SetMedicalState(tjbh);

            return flag;
        }

        /// <summary>
        /// 修改体检状态
        /// </summary>
        /// <param name="tjbh"></param>
        private void SetMedicalState(string tjbh)
        {
            var allList = db.TjTjjlmxb.AsNoTracking().Where(p => p.Sfzh == "1" && p.Tjbh == tjbh).Count();
            var xjList = db.TjTjxj.AsNoTracking().Where(p => p.Tjbh == tjbh && p.Jsbz == "1").Count();
            var tjz = tjdjb.Get(p => p.Tjbh == tjbh);
            if (allList == xjList)//表示当前所有的项目均已经小结了，可以进入待总检状态了
            {
                tjz.Tjzt = 2;
            }
            else if (xjList == 0)
            {
                tjz.Tjzt = 0;
            }
            else
            {
                tjz.Tjzt = 1;
            }

            tjdjb.UpdateAndSave(tjz);
        }

        /// <summary>
        /// 验证该人员的体检状态 是否总检！
        /// </summary>
        /// <param name="tjbh"></param>
        /// <returns></returns>
        private bool CheckedState(string tjbh)
        {
            return tjdjb.Get(p => p.Tjbh == tjbh,true).Sumover != "0";
        }

        /// <summary>
        /// 体检人员选择器
        /// </summary>
        /// <param name="strKsTjrq">开始日期</param>
        /// <param name="strJsTjrq">结束日期</param>
        /// <param name="tjbh">体检编号</param>
        /// <param name="xm">姓名</param>
        /// <param name="KS">科室（"0":权限科室,"1":本科室）</param>
        /// <param name="strTjdw">单位</param>
        /// <param name="BM">部门</param>
        /// <param name="FZ">分组</param>
        /// <param name="ZT">状态</param>
        /// <param name="yggh">员工工号</param>
        /// <returns></returns>
        public dynamic TjrySelector(string strKsTjrq, string strJsTjrq, string tjbh, string xm, string KS, string strTjdw,
            string BM, string FZ, string ZT, string yggh, int page, int limit)
        {
            dynamic messObj = null;
            int total = 0;

            DateTime ks = DateTime.Parse(strKsTjrq);
            DateTime js = DateTime.Parse(strJsTjrq).AddDays(1);

            //查询条件大集合
            Expression<Func<PersonInfoDto, bool>> where = t => true;
            Expression<Func<PersonInfoDto, bool>> ex = t => t.TJRQ >= ks && t.TJRQ <= js;//基础查询条件
            where = ConvertHepler.AndAlso(where, ex);

            if (!string.IsNullOrEmpty(tjbh))//体检编号
            {
                Expression<Func<PersonInfoDto, bool>> exTjbh = t => t.TJBH == tjbh;
                where = ConvertHepler.AndAlso(where, exTjbh);
            }
            if (!string.IsNullOrEmpty(xm))//姓名
            {
                Expression<Func<PersonInfoDto, bool>> exXm = t => t.XM.Contains(xm);
                where = ConvertHepler.AndAlso(where, exXm);
            }
            if (!string.IsNullOrEmpty(KS))//科室
            {
                if (KS == "0")//查询工作人员的所有权限科室
                {
                    Expression<Func<PersonInfoDto, bool>> exKs = t => t.YGGH == yggh;
                    where = ConvertHepler.AndAlso(where, exKs);
                }
                else//查询工作人员所在科室
                {
                    var gzry = db.TjYgdm.Where(p => p.Yggh == yggh).FirstOrDefault();

                    Expression<Func<PersonInfoDto, bool>> exKs = t => t.KS == gzry.Szks;
                    where = ConvertHepler.AndAlso(where, exKs);
                }
            }
            if (!string.IsNullOrEmpty(strTjdw))//体检单位
            {
                Expression<Func<PersonInfoDto, bool>> exDw = t => t.DWBH == strTjdw;
                where = ConvertHepler.AndAlso(where, exDw);
            }
            if (!string.IsNullOrEmpty(BM))//部门
            {
                Expression<Func<PersonInfoDto, bool>> exBm = t => t.BM == BM;
                where = ConvertHepler.AndAlso(where, exBm);
            }
            if (!string.IsNullOrEmpty(FZ))//分组
            {
                Expression<Func<PersonInfoDto, bool>> exFz = t => t.FZ == FZ;
                where = ConvertHepler.AndAlso(where, exFz);
            }
            if (!string.IsNullOrEmpty(ZT))//状态
            {                
                Expression<Func<PersonInfoDto, bool>> exZt = t => t.TJZT == decimal.Parse(ZT);
                where = ConvertHepler.AndAlso(where, exZt);
            }

            var listTemp = (from djb in db.TjTjdjb
                            join dab in db.TjTjdab on djb.Dabh equals dab.Dabh
                            join xjb in db.TjTjxj on djb.Tjbh equals xjb.Tjbh
                            join ksb in db.TjYgqsks on xjb.Ksbm equals ksb.Ksbm
                            join sub1 in db.TjBmdmb on djb.Depart equals sub1.Bmbh into temp1
                            from bmb in temp1.DefaultIfEmpty()
                            join sub2 in db.TjDwdmb on djb.Dwbh equals sub2.Dwbh into temp2
                            from dwb in temp2.DefaultIfEmpty()
                            select new PersonInfoDto
                            {
                                TJBH = djb.Tjbh,
                                DABH = djb.Dabh,
                                XM = dab.Xm,
                                BM = djb.Depart,
                                Depart = bmb.Bmmc,
                                DWBH = djb.Dwbh,
                                DWMC = dwb.Mc,
                                FZ = dab.Fzbh,
                                //KS = ksb.Ksbm,//如果加这个，会导致查询重复数据
                                NL = djb.Nl,
                                TJRQ = djb.Tjrq,
                                XB = dab.Xb,
                                YGGH = ksb.Yggh,
                                TJZT = djb.Tjzt,
                                FLAG = djb.Flag,
                                SUMOVER = djb.Sumover,
                                DJRQ = djb.Djrq,
                                FBBZ = djb.Fbbz
                            }).Where(where).OrderByDescending(x => x.TJBH).Distinct();

            total = listTemp.Count();

            var list = listTemp.Skip((page - 1) * limit).Take(limit);

            messObj = new { Code = 0, count = total, data = list, msg = "ok" };

            return messObj;
        }

        /// <summary>
        /// (诊台)体检者信息
        /// </summary>
        /// <returns></returns>
        public dynamic zt_baseInfo(string key, string ygbh)
        {
            //DB类对象
            //var djb = db.TjTjdjb.AsNoTracking();
            //var dab = db.TjTjdab.AsNoTracking();
            //var dwb = db.TjDwdmb.AsNoTracking();
            //var fzb = db.TjDwfzHd.AsNoTracking();
            //var tp = db.TjPhoto.AsNoTracking();
            //var ksb = db.TjKsdm.AsNoTracking();
            //var qxb = db.TjYgqsks.AsNoTracking();
            //var xjb = db.TjTjxj.AsNoTracking();
            //var mxb = db.TjTjjlmxb.AsNoTracking();
            //var xmb = db.TjXmdm.AsNoTracking();
            //var jbb = db.TjJbqk.AsNoTracking();
            //var zdb = db.TjSuggestion.AsNoTracking();
            //var jbzdxjb = db.TjJbzdXj.AsNoTracking();

            //缓存类对象
            var ygb = ygdmb.Rows;
            var qxksb = ygqxks.Rows;

            //人员基本信息
            var jbxx = (from i in db.TjTjdjb.AsNoTracking()
                        join j in db.TjTjdab.AsNoTracking() on i.Dabh equals j.Dabh into sub1
                        from sub1_1 in sub1.DefaultIfEmpty()
                        join k in db.TjDwdmb.AsNoTracking() on i.Dwbh equals k.Dwbh into sub2
                        from sub_2_1 in sub2.DefaultIfEmpty()
                        join l in db.TjDwfzHd.AsNoTracking() on i.Fzbh equals l.Fzbh into sub3
                        from sub3_1 in sub3.DefaultIfEmpty()
                        join m in db.TjPhoto.AsNoTracking() on i.Tjbh equals m.Tjbh into sub4
                        from sub4_1 in sub4.DefaultIfEmpty()
                        where i.Tjbh == key || sub1_1.Xm.Contains(key) || sub1_1.Tjkh == key
                        select new
                        {
                            Dabh = i.Dabh,
                            DJRQ = i.Djrq,
                            XM = sub1_1.Xm,
                            XB = sub1_1.Xb,
                            XBMC = ((sub1_1.Xb.HasValue && sub1_1.Xb.Value == 1) ? "男" : sub1_1.Xb.Value == 2 ? "女" : "未知"),
                            TJBH = i.Tjbh,
                            NL = i.Nl,
                            DWBH = i.Dwbh,
                            DWMC = sub_2_1.Mc,
                            TJLB = i.Tjlb,
                            LBMC = i.Tjlb == "1" ? "个人" : "单位",
                            FZBH = i.Fzbh,
                            FZMC = sub3_1.Fzmc,
                            TJRQ = i.Tjrq.HasValue ? i.Tjrq.Value.ToString("yyyy-MM-dd") : "",
                            CSNY = sub1_1.Csny,
                            BM = i.Depart,
                            SUMOVER = i.Sumover,
                            TJZT = i.Tjzt,
                            ZP = sub4_1.Picture == null ? string.Empty : Convert.ToBase64String(sub4_1.Picture)
                        }).LastOrDefault();

            //检查传入的KEY是否可以查到基本信息？如果查不到就返回NULL
            if (jbxx == null) return null;

            //组合项目信息
            var zhxm = (from i in db.TjKsdm.AsNoTracking()
                        join j in db.TjTjxj.AsNoTracking() on i.Ksbm.Trim() equals j.Ksbm.Trim() into sub1
                        from sub1_1 in sub1.DefaultIfEmpty()
                        join k in db.TjYgqsks.AsNoTracking() on i.Ksbm.Trim() equals k.Ksbm.Trim() into sub2
                        from sub2_1 in sub2.DefaultIfEmpty()
                        join l in db.TjTjjlmxb.AsNoTracking() on new { sub1_1.Tjbh, Zhxmbh = sub1_1.Zhbh } equals new { l.Tjbh, Zhxmbh = l.Zhbh } into sub3
                        from sub3_1 in sub3.DefaultIfEmpty()
                        where sub3_1.Sfzh == "1" && sub1_1.Tjbh == jbxx.TJBH && sub2_1.Yggh == ygbh
                        //where sub1_1.Tjbh == jbxx.TJBH && sub2_1.Yggh == ygbh
                        orderby i.Xssx ascending
                        select new
                        {
                            KSMC = i.Ksmc,
                            KSBM = sub1_1.Ksbm,
                            JSBZ = sub1_1.Jsbz,
                            XSSX = i.Xssx,
                            KSLX = i.Kslx,
                            QZJS = sub1_1.Qzjs,
                            JGLY = i.Jgly,
                            YGGH = sub2_1.Yggh,
                            ZHBH = sub3_1.Zhbh,
                            XMMC = sub3_1.Xmmc,
                            XJYS = sub1_1.Xjys,
                            CZY = sub1_1.Czy,
                            TJBH = key,
                            XJRQ = sub1_1.Xjrq.HasValue ? sub1_1.Xjrq.Value.ToString("yyyy-MM-dd") : ""
                        });

            //诊断、疾病信息
            var zdxx = (from i in db.TjJbqk.AsNoTracking()
                        join j in db.TjSuggestion.AsNoTracking() on i.Jbbm equals j.Jbbh into sub1
                        from sub1_1 in sub1.DefaultIfEmpty()
                        join k in db.TjKsdm.AsNoTracking() on i.Ksbm equals k.Ksbm into sub2
                        from sub2_1 in sub2.DefaultIfEmpty()
                        where i.Tjbh == jbxx.TJBH
                        //orderby sub2_1.Bgsx ascending
                        //orderby sub1_1.Xssx ascending
                        orderby i.Jbmc descending
                        select new
                        {
                            ZHBH = i.Zhbh,
                            JLXH = i.Jlxh,
                            TJBH = i.Tjbh,
                            JBBM = i.Jbbm,
                            JBMC = i.Jbmc,
                            KSBM = i.Ksbm,
                            JYNR = i.Jynr,
                            KSMC = sub2_1.Ksmc,
                            ZDJB = sub1_1.Zdjb,
                            BGSX = sub2_1.Bgsx,
                            JGLX = sub1_1.Jglx,
                            XSSX = sub1_1.Xssx,
                            SFJB = i.Sfjb,
                            SFSF = sub1_1.Sfsf,
                            SFSJ = sub1_1.Sfsj,
                            DXTZ = sub1_1.Dxtz,
                            TSMC = sub1_1.Mc
                        });

            //明细项目和结果
            var mxjg = (from i in db.TjTjjlmxb.AsNoTracking()
                        join j in db.TjXmdm.AsNoTracking() on i.Xmbh equals j.Xmbh into sub1
                        from sub1_1 in sub1.DefaultIfEmpty()
                        join k in db.TjKsdm.AsNoTracking() on i.Ksbm.Trim() equals k.Ksbm.Trim() into sub2
                        from sub2_1 in sub2.DefaultIfEmpty()
                        where i.Tjbh == jbxx.TJBH && i.Sfzh == "0"
                        orderby
                        i.Xmbh.Length,
                        i.Zhsx ascending,
                        i.Zhbh ascending,
                        sub1_1.Xssx ascending,
                        i.Xmbh ascending
                        select new
                        {
                            TJBH = i.Tjbh,
                            XMBH = i.Xmbh,
                            ZHBH = i.Zhbh,
                            XMMC = i.Xmmc,
                            XMDW = i.Xmdw,
                            CKFW = i.Ckfw,
                            YCBZ = i.Ycbz,
                            YCTS = i.Ycts,
                            SFZH = i.Sfzh,
                            XSSX = i.Xssx,
                            KSBM = i.Ksbm,
                            JCRQ = i.Jcrq,
                            JCYS = i.Jcys,
                            ZHSX = i.Zhsx,
                            JG = i.Jg,
                            jg_zd = i.JgZd,
                            SZLX = sub1_1.Szlx,
                            MRJG = sub1_1.Mrjg,
                            CKLB = sub1_1.Cklb,
                            CKSX = sub1_1.Cksx,
                            CKXX = sub1_1.Ckxx,
                            CKZF = sub1_1.Ckzf,
                            PGTS = sub1_1.Pgts,
                            PDTS = sub1_1.Pdts,
                            LBBM = sub1_1.Lbbm,
                            XB = sub1_1.Xb,
                            BGBT = sub2_1.Bgbt,
                            BGWZ = sub2_1.Bgwz,
                            XSHS = sub1_1.Xshs,
                            JGLY = sub2_1.Jgly
                        });


            //小结、建议信息
            var xjxx = db.TjTjxj.AsNoTracking().Where(p => p.Tjbh == jbxx.TJBH);


            //异常结果明细信息？？
            var ycjgmxxx = (from i in db.TjJbzdXj.AsNoTracking()
                            join j in db.TjXmdm.AsNoTracking() on i.Xmbh equals j.Xmbh into sub1
                            from sub1_1 in sub1.DefaultIfEmpty()
                            where i.Tjbh == jbxx.TJBH && sub1_1.Sfzh == "0"
                            orderby sub1_1.Xssx ascending
                            select new
                            {
                                TJBH = i.Tjbh,
                                ZHBH = i.Zhbh,
                                XMBH = i.Xmbh,
                                JG = i.Jg,
                                MS = i.Ms,
                                ID = i.Id,
                                XSSX = sub1_1.Xssx
                            });


            ////权限科室代码
            //var ksqxxx = ygqxks.Ygqxks(false);
            var ksqxxx = ygqxks.Ygqxks();

            return new { Jbxx = jbxx, Zhxm = zhxm, Zdxx = zdxx, Mxjg = mxjg, Xjxx = xjxx, Ycjg = ycjgmxxx, Ksqxxx = ksqxxx };

        }

        /// <summary>
        /// 计算科室的小结 (不带接口结果表计算)
        /// </summary>
        /// <param name="tjbh">体检编号</param>
        /// <param name="ksbh">科室编号</param>
        /// <param name="zhbh">组合编号</param>
        /// <param name="mxbh">明细编号</param>
        /// <param name="jg">结果</param>
        /// <param name="ygbh">员工编号</param>
        /// <param name="xgrq">修改日期</param>
        /// <returns></returns>
        public bool zt_autoCalcul(string tjbh, string ksbh, string zhbh, string xjys, string czy, string xgrq, List<TjPacstp> tpList = null, bool xjFlag = true, string xjContent = "")
        {
            bool flag = false;
            using (var tran = BeginTrans())
            {
                try
                {
                    //此处代码跟 zt_saveCalcul 方法的重叠，故将此处暂时屏蔽
                    //if (tpList != null && tpList.Count > 0)
                    //{
                    //    var list = db.TjPacstp.Where(p => p.Tjbh == tjbh && p.Zhxmbh == zhbh);
                    //    db.TjPacstp.RemoveRange(list);
                    //    db.TjPacstp.AddRange(tpList);
                    //}
                    flag = zt_autoCalcul_detail(tjbh, ksbh, zhbh, xjys, czy, xgrq, xjFlag, xjContent);
                    db.SaveChanges();
                    SetMedicalState(tjbh);
                    tran.Commit();
                }
                catch (Exception e)
                {
                    tran.Rollback();
                    flag = false;
                }
            }

            return flag;
        }

        /// <summary>
        /// 计算科室的小结 (带接口结果表计算)
        /// </summary>
        /// <param name="tjbh"></param>
        /// <param name="ksbh"></param>
        /// <param name="zhbh"></param>
        /// <param name="xjys"></param>
        /// <param name="czy"></param>
        /// <param name="xjrq"></param>
        /// <param name="jlmxList"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public bool zt_autoCalcul(string tjbh, string ksbh, string zhbh, string xjys, string czy, string xjrq,
        List<SimpleItemInfoDto> jlmxList, List<string> list)
        {
            string hbxm = string.Empty;
            string jcsj = string.Empty;
            string jcjl = string.Empty;
            List<TjPacstp> tpList = new List<TjPacstp>();

            //初始化数组
            list = list == null ? new List<string>() : list;
            jlmxList = jlmxList == null ? new List<SimpleItemInfoDto>() : jlmxList;

            try
            {
                //判断接口中间表是否有数据
                var jyList = jyjgb.GetList(p => p.Tjksbh.Trim() == ksbh.Trim() && p.Djlsh == tjbh && p.Zhxmbh == zhbh,true);
                var pacsList = pacsjgb.GetList(p => p.Tjksbh.Trim() == ksbh.Trim() && p.Tjbh == tjbh &&
                (p.Xmbh == zhbh || p.Xmbh.Contains(string.Format("{0}\\", zhbh))),true);

                //病理图文、检验数据
                if ((jyList.Count > 0 && pacsList.Count > 0) || (jyList.Count > 0))
                {
                    list.Clear();
                    jlmxList.Clear();

                    var info = jyList[0];
                    xjys = info.Shr;
                    czy = info.Jyys;
                    if (info.Shrq.HasValue)
                    {
                        xjrq = info.Shrq.Value.ToString("yyyy-MM-dd");
                    }

                    jyList.ForEach(p =>
                    {
                        jlmxList.Add(new SimpleItemInfoDto
                        {
                            CKFW = p.Ckfw,
                            DW = p.Dw,
                            JG = p.Jg,
                            TJBH = tjbh,
                            XMBH = p.Xmbh,
                            XMMC = p.Xmmc,
                            ZHBH = p.Tjzhxm
                        });
                    });
                }//影像数据
                else if (pacsList.Count > 0)
                {
                    list.Clear();
                    jlmxList.Clear();
                    var info = pacsList[0];
                    jcsj = info.Jcsj;
                    jcjl = info.Jcjl;
                    xjys = info.Shys;
                    czy = info.Jcys;
                    if(info.Xmbh.Contains("\\"))
                    {
                        hbxm = info.Xmbh;
                    }
                    if (info.Shrq.HasValue)
                    {
                        xjrq = info.Shrq.Value.ToString("yyyy-MM-dd");
                    }
                }

                //再保存仪器图片
                //如果接口中间表有数据
                if (pacsList.Count > 0)
                {
                    for (var i = 0; i < pacsList.Count; i++)
                    {
                        tpList.Add(new TjPacstp() { Tjbh = tjbh, Tjcs = 1, Zhxmbh = zhbh, Xh = i + 1, Pacstp = pacsList[i].Tplj });
                    }
                }//没有数据再用UI传过来的
                else if (pacsList.Count <= 0 && (list != null && list.Count > 0))
                {
                    for (var i = 0; i < list.Count; i++)
                    {
                        tpList.Add(new TjPacstp() { Tjbh = tjbh, Tjcs = 1, Zhxmbh = zhbh, Xh = i + 1, Pacstp = Convert.FromBase64String(list[i]) });
                    }
                }

                //先保存所有明细结果
                var flag = zt_saveResult(tjbh, ksbh, zhbh, "", "", jlmxList, tpList, jcsj);
                if (flag)
                {
                    //根据tj_pacsjgb 是否有数据 决定 小结文本是否自动生成，如有数据则直接使用结果表中的jcjl数据
                    bool xjFlag = (pacsList.Count > 0 && jyList.Count > 0) ? true : !(pacsList.Count > 0);
                    //开始小结
                    zt_autoCalcul(tjbh, ksbh, zhbh, xjys, czy, xjrq, tpList, xjFlag, jcjl);
                }
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        /// <summary>
        /// 计算科室的小结
        /// </summary>
        /// <param name="tjbh">体检编号</param>
        /// <param name="ksbh">科室编号</param>
        /// <param name="zhbh">组合编号</param>
        /// <param name="mxbh">明细编号</param>
        /// <param name="jg">结果</param>
        /// <param name="ygbh">员工编号</param>
        /// <param name="xgrq">修改日期</param>
        /// <returns></returns>
        private bool zt_autoCalcul_detail(string tjbh, string ksbh, string zhbh, string xjys, string czy, string xgrq, bool xjFlag = true, string xjContent = "")
        {
            //--------------------DB类对象
            var djb = db.TjTjdjb;
            var dab = db.TjTjdab;
            var jlmxb = db.TjTjjlmxb;
            var dwb = db.TjDwdmb;
            var fzb = db.TjDwfzHd;
            var tp = db.TjPhoto;
            var ksb = db.TjKsdm;
            var qxb = db.TjYgqsks;
            var xjb = db.TjTjxj;
            var mxb = db.TjTjjlmxb;
            var xmb = db.TjXmdm;
            var jbb = db.TjJbqk;
            var zdb = db.TjSuggestion;
            var jbzdxjb = db.TjJbzdXj;
            //------------------------------------------------

            //--------------------变量申明
            int li_xh = 0;
            int wjsl = 0;//未检项目数量

            string gs_jy = string.Empty;//新增建议
            string sfxj = string.Empty;
            string ls_xj = string.Empty;

            //用于记录 不用生成疾病的 项目编号
            List<string> cbList = new List<string>();

            string ls_qtxj = string.Empty;
            string ls_cbzd = string.Empty;

            string ls_szy = string.Empty;
            string ls_ssy = string.Empty;

            string ls_xj_temp = string.Empty;

            //舒张压数值
            string ls_szy_sz = string.Empty;
            //舒张压名称
            string ls_szy_mc = string.Empty;
            //收缩压数值
            string ls_ssy_sz = string.Empty;
            //收缩压名称
            string ls_ssy_mc = string.Empty;
            //------------------------------------------------

            var ks = ksdmb.Get(p => p.Ksbm.Trim() == ksbh);

            //参数设置：是否刷新tj_tjjlmxb的参考范围值
            var cs_TJGL_CKFW = xtcsb.GetCS("TJGL_CKFW").Trim();

            //参数设置：是否在LIS接口接收到数据后更新 tj_xmdm 的参考范围（上、下限）、默认值、项目单位
            var cs_TJ_LISJGJS = xtcsb.GetCS("TJ_LISJGJS").Trim();

            //参数设置：体检管理_需要判断BMI的组合项目编号
            var cs_TJGL_BMI_XM = xtcsb.GetCS("TJGL_BMI_XM").Trim();

            //如果是手动小结
            if (ks.Xjlx == "2") return false;

            //获取该项目的小结信息
            var curXj = tjxjb.GetList(p => p.Tjbh == tjbh && p.Ksbm.Trim() == ksbh && p.Zhbh == zhbh).FirstOrDefault();

            #region 组合所属的科室信息

            var ksxx = ksdmb.Get(p => p.Ksbm.Trim() == ksbh);

            #endregion

            #region 人员基本信息
            //人员基本信息
            var jbxx = (from i in djb.AsNoTracking()
                        join j in dab.AsNoTracking() on i.Dabh equals j.Dabh into sub1
                        from sub1_1 in sub1.DefaultIfEmpty()
                        where i.Tjbh == tjbh
                        select new TjpersonInfoDto
                        {
                            DJRQ = i.Djrq,
                            XM = sub1_1.Xm,
                            XB = sub1_1.Xb,
                            XBMC = ((sub1_1.Xb.HasValue && sub1_1.Xb.Value == 1) ? "男" : sub1_1.Xb.Value == 2 ? "女" : "未知"),
                            TJBH = i.Tjbh,
                            NL = i.Nl,
                            TJLB = i.Tjlb,
                            FZBH = i.Fzbh,
                            TJRQ = i.Tjrq,
                            CSNY = sub1_1.Csny,
                            HYZK = sub1_1.Hyzk,
                            ZY = sub1_1.Zy
                        }).AsNoTracking().FirstOrDefault();

            #endregion

            #region 该人员所有项目。包含组合和明细
            var tmpJlmxList = mxb.Where(p => p.Tjbh == tjbh).ToList();
            #endregion

            #region 明细项目集合
            //项目集合
            var xmList = (from i in tmpJlmxList
                          join j in xmdmb.Rows on i.Xmbh equals j.Xmbh into sub1
                          from sub1_1 in sub1.DefaultIfEmpty()
                          join k in ksdmb.Rows on i.Ksbm.Trim() equals k.Ksbm.Trim() into sub2
                          from sub2_1 in sub2.DefaultIfEmpty()
                          where i.Sfzh != "1" && i.Ksbm.Trim() == ksbh && i.Zhbh == zhbh
                          orderby
                            i.Xmbh.Length,
                            i.Zhsx ascending,
                            i.Zhbh ascending,
                            sub1_1.Xssx ascending,
                            i.Xmbh ascending
                          select new TjitemInfoDto
                          {
                              TJBH = i.Tjbh,
                              XMBH = i.Xmbh,
                              ZHBH = i.Zhbh,
                              XMMC = i.Xmmc,
                              XMDW = i.Xmdw,
                              CKFW = i.Ckfw,
                              YCBZ = i.Ycbz,
                              YCTS = i.Ycts,
                              SFZH = i.Sfzh,
                              XSSX = i.Xssx,
                              KSBM = i.Ksbm,
                              JCRQ = i.Jcrq,
                              JCYS = i.Jcys,
                              ZHSX = i.Zhsx,
                              JG = i.Jg,
                              JG_ZD = i.JgZd,
                              SZLX = sub1_1.Szlx,
                              MRJG = sub1_1.Mrjg,
                              CKLB = sub1_1.Cklb,
                              CKSX = sub1_1.Cksx,
                              CKXX = sub1_1.Ckxx,
                              CKZF = sub1_1.Ckzf,
                              PGTS = sub1_1.Pgts,
                              PDTS = sub1_1.Pdts,
                              LBBM = sub1_1.Lbbm,
                              ZDXJ = sub1_1.Zdxj,
                              XMLX = sub1_1.Xmlx,
                              SFJRXJ = sub1_1.Sfjrxj,
                              XB = sub1_1.Xb,
                              BGBT = sub2_1.Bgbt,
                              BGWZ = sub2_1.Bgwz,
                              XSHS = sub1_1.Xshs,
                              JGLY = sub2_1.Jgly,
                              KSMC = sub2_1.Ksmc
                          }).ToList();
            #endregion

            //如果没有查到任何信息，则返回空字符。
            if (xmList.Count == 0) return false;

            foreach (var item in xmList)
            {
                ls_xj_temp = string.Empty;
                //如果结果为空或Null或者 明细项目设置里的 自动小结 被禁止了。 则不执行后续，跳过。
                if (string.IsNullOrEmpty(item.JG) || item.ZDXJ == "2") continue;

                //当前要处理的明细项目对象
                var currentSubItem = tmpJlmxList.Find(p => p.Xmbh == item.XMBH && p.Zhbh == item.ZHBH);

                //当前要处理的基础项目对象
                var currentBaseItem = xmdmb.Get(p => p.Xmbh == item.XMBH);

                //根据当前结果查找 常见结果
                var curJg = xmjgb.GetList(p => p.Xmbh == item.XMBH && (p.Jg != null && p.Jg.Trim() == (item.JG).Trim())).FirstOrDefault();
                sfxj = curJg != null ? curJg.Sfxj.Trim() : "";

                //部分字段值的验证和处理
                item.ZDXJ = string.IsNullOrEmpty(item.ZDXJ) ? "1" : item.ZDXJ;
                //item.XMLX = string.IsNullOrEmpty(item.XMLX) ? "1" : item.XMLX;
                item.XMLX = string.IsNullOrEmpty(item.XMLX) ? "0" : item.XMLX;
                item.XMMC = string.IsNullOrEmpty(item.XMMC) ? item.XMMC = "未知项目:" + item.XMBH : item.XMMC;
                item.PGTS = string.IsNullOrEmpty(item.PGTS) ? "↑" : item.PGTS;
                item.PDTS = string.IsNullOrEmpty(item.PDTS) ? "↓" : item.PDTS;

                //记录未检项目数量
                if (item.JG == "未检" || item.JG == "/") wjsl++;

                //收缩压
                if (item.XMMC.Trim() == "收缩压")
                {
                    cbList.Add(item.XMBH);
                    ls_ssy_mc = item.XMMC.Trim();
                    ls_ssy_sz = item.JG;
                }//舒张压
                else if (item.XMMC.Trim() == "舒张压")
                {
                    cbList.Add(item.XMBH);
                    ls_szy_mc = item.XMMC.Trim();
                    ls_szy_sz = item.JG;
                }

                #region 参考值处理逻辑

                //如果参数设置了 要跟新 tjjlmxb的参考范围
                if (cs_TJGL_CKFW.ToLower() == "y")
                {
                    currentSubItem.Ckfw = item.CKFW;
                }

                //有时候 参考范围是为 Null的，要处理成 空字符串
                item.CKFW = String.IsNullOrEmpty(item.CKFW) ? String.Empty : item.CKFW;

                //获取最后一个元素
                item.CKFW = item.CKFW.Split('|').Last();

                //根据"--" 两个符号来 截取 参考高值、参考低值
                var fw = Regex.Split(item.CKFW, "--", RegexOptions.IgnoreCase);

                string ckdz = string.Empty;
                string ckgz = string.Empty;

                if (fw.Length > 1)
                {
                    ckdz = fw[0];
                    ckgz = fw[1];
                    item.CKFW = updateCkfw(item.XMBH, fw[0], fw[1], item.XMDW, cs_TJ_LISJGJS);

                }//根据"-" 一个符号来 截取 参考高值、参考低值
                else if (item.CKFW.IndexOf('-') > 0)
                {
                    //获取最后一个元素
                    int lastIndex = item.CKFW.LastIndexOf('-');
                    ckdz = item.CKFW.Substring(0, lastIndex).Split('-').Last();
                    ckgz = item.CKFW.Substring(lastIndex + 1);
                    item.CKFW = updateCkfw(item.XMBH, ckdz, ckgz, item.XMDW, cs_TJ_LISJGJS);
                }

                if (item.CKFW.IndexOf('～') > 0)
                {
                    fw = item.CKFW.Split('～');
                    ckdz = fw[0];
                    ckgz = fw[1];
                    item.CKFW = updateCkfw(item.XMBH, fw[0], fw[1], item.XMDW, cs_TJ_LISJGJS);
                }

                if (!string.IsNullOrEmpty(ckgz))
                {
                    item.CKSX = decimal.Parse(ckgz);
                }

                if (!string.IsNullOrEmpty(ckdz))
                {
                    item.CKXX = decimal.Parse(ckdz);
                }

                #endregion;

                //如果结果是正常的 直接更新，并跳出本次循环，进入下一轮
                if (item.JG == "" ||
                    item.JG == "/" ||
                    item.JG == "未检" ||
                    item.JG == "正常" ||
                    item.JG == "未见异常" ||
                    item.JG == "未见明显异常" ||
                    item.JG == "阴性" ||
                    item.JG == item.MRJG ||
                    item.JG == "-"
                    )
                {

                    currentSubItem.Ycbz = "0";
                    //jlmxb.Update(mxObj);
                    continue;
                }

                switch (item.SZLX.ToUpper())
                {
                    case "C":
                        {
                            if (string.IsNullOrEmpty(sfxj) || sfxj == "1")
                            {
                                currentSubItem.Ycbz = "1";
                                li_xh += 1;

                                var t_jg = curJg == null ? item.JG : string.IsNullOrEmpty(curJg.Ms) ? item.JG : curJg.Ms;

                                //如果进入小结
                                if (item.SFJRXJ == "1")
                                {
                                    ls_xj_temp = item.XMMC + "：" + t_jg + "；";
                                }
                                else
                                {
                                    ls_xj_temp = t_jg + "；";
                                }

                                //身高、体重特殊处理
                                if (item.XMMC == "身高" || item.XMMC == "体重")
                                {
                                    if (item.SFJRXJ == "1")
                                    {
                                        ls_xj_temp = item.XMMC + "：" + item.JG + item.XMDW + "；";
                                    }
                                    else
                                    {
                                        ls_xj_temp = item.JG + item.XMDW + "；";
                                    }
                                }

                                //血压特殊处理
                                if (item.XMMC == "血压")
                                {
                                    //特殊血压值 126/95
                                    int index = item.JG.IndexOf('/');
                                    ls_szy = item.JG.Substring(0, index);
                                    ls_ssy = item.JG.Substring(index + 1);

                                    cbList.Add(item.XMBH);

                                    //血压诊断生成
                                    var ls_xy_zd = uf_compute_xyz(curXj, tmpJlmxList, jbxx, tjbh, ksbh, zhbh, item.XMBH, item.XMMC, ref gs_jy);
                                    if (string.IsNullOrEmpty(ls_xy_zd))
                                    {
                                        if (item.SFJRXJ == "1")
                                        {
                                            ls_xj_temp = item.XMMC + "：" + item.JG + item.XMDW + "；";
                                        }
                                        else
                                        {
                                            ls_xj_temp = item.JG + item.XMDW + "；";
                                        }
                                    }
                                    else
                                    {
                                        if (item.SFJRXJ == "1")
                                        {
                                            ls_xj_temp = item.XMMC + "：" + item.JG + item.XMDW + " " + ls_xy_zd + "；";
                                        }
                                        else
                                        {
                                            ls_xj_temp = item.JG + item.XMDW + " " + ls_xy_zd + "；";
                                        }
                                    }
                                }
                            }
                            else
                            {
                                //正常结果
                                currentSubItem.Ycbz = "0";
                            }
                        }
                        break;
                    case "N":
                        {
                            //如果不是数值型就认为异常
                            int ll_pos = 0;
                            var ls_tjjg_js = item.JG;
                            if (!StringHelper.IsNumeric(ls_tjjg_js))
                            {
                                //不是数值型，但结果是“<2.0”或“>3.5”或“2-4”时
                                ll_pos = ls_tjjg_js.IndexOf("<");
                                if (ll_pos > 0)
                                {
                                    ls_tjjg_js = ls_tjjg_js.Substring(ll_pos + 1).Trim();

                                    ls_tjjg_js = (double.Parse(ls_tjjg_js) - 0.001).ToString();
                                }
                                //大于号
                                ll_pos = ls_tjjg_js.IndexOf(">");
                                if (ll_pos > 0)
                                {
                                    ls_tjjg_js = ls_tjjg_js.Substring(ll_pos + 1).Trim();
                                    ls_tjjg_js = (double.Parse(ls_tjjg_js) + 0.001).ToString();
                                }

                                //-
                                ll_pos = ls_tjjg_js.IndexOf("-");
                                if (ll_pos > 0)
                                {
                                    var ls_start = ls_tjjg_js.Substring(0, ll_pos - 1).Trim();
                                    var ls_end = ls_tjjg_js.Substring(ll_pos + 1).Trim();
                                    ls_tjjg_js = (double.Parse(ls_start) + (double.Parse(ls_end) - double.Parse(ls_start) - 0.00001)).ToString();
                                }
                            }

                            //当结果是汉字时
                            if (!StringHelper.IsNumeric(ls_tjjg_js))
                            {
                                //进入小结--异常
                                if (string.IsNullOrEmpty(sfxj) || sfxj == "1")
                                {
                                    currentSubItem.Ycbz = "1";
                                    currentSubItem.Ycts = "";
                                    li_xh += 1;

                                    ls_xj_temp = item.JG + "；";
                                    ls_xj_temp = item.SFJRXJ == "1" ? item.XMMC + "：" + ls_xj_temp : ls_xj_temp;

                                    //====================================================================
                                    //判断血压 结论
                                    //====================================================================

                                    if (item.XMMC == "血压")
                                    {
                                        ls_szy = "";
                                        ls_ssy = "";

                                        ll_pos = ls_tjjg_js.IndexOf("/");
                                        ls_szy = ls_tjjg_js.Substring(0, ll_pos - 1);
                                        ls_ssy = ls_tjjg_js.Substring(ll_pos + 1, ll_pos);
                                        var ls_xy_zd = uf_compute_xyz(curXj, tmpJlmxList, jbxx, tjbh, ksbh, zhbh, item.XMBH, item.XMMC, ref gs_jy);

                                        cbList.Add(item.XMBH);

                                        ls_xy_zd = string.IsNullOrEmpty(ls_xy_zd) ? string.Empty : " " + ls_xy_zd;

                                        ls_xj_temp = item.JG + item.XMDW + ls_xy_zd + "；";

                                        ls_xj_temp = item.SFJRXJ == "1" ? item.XMMC + "：" + ls_xj_temp : ls_xj_temp;

                                    }
                                }
                                else
                                {
                                    currentSubItem.Ycbz = "0";
                                    currentSubItem.Ycts = "";
                                    continue;//进行下一次循环
                                }
                            }
                            else
                            {
                                decimal ld_ckxx = 0;
                                decimal ld_cksx = 0;
                                var ld_jy_ckxx = string.Empty;
                                var ld_jy_cksx = string.Empty;
                                decimal ld_tjjg = string.IsNullOrEmpty(ls_tjjg_js) ? 0 : decimal.Parse(ls_tjjg_js);

                                item.CKLB = string.IsNullOrEmpty(item.CKLB) ? "" : item.CKLB;

                                switch (item.CKLB.ToUpper())
                                {
                                    case "X-Y":

                                        if (ld_tjjg < item.CKXX)
                                        {
                                            //异常 — 偏低
                                            li_xh += 1;
                                            if (item.SFJRXJ == "1")
                                            {
                                                ls_xj_temp = item.XMMC + "：" + item.PDTS + "；";
                                            }
                                            else
                                            {
                                                ls_xj_temp = item.PDTS + "；";
                                            }
                                            currentSubItem.Ycbz = "1";
                                            currentSubItem.Ycts = item.PDTS;
                                        }
                                        else if (ld_tjjg > item.CKSX)
                                        {
                                            //异常 — 偏高
                                            li_xh += 1;
                                            if (item.SFJRXJ == "1")
                                            {
                                                ls_xj_temp = item.XMMC + "：" + item.PGTS + "；";
                                            }
                                            else
                                            {
                                                ls_xj_temp = item.PGTS + "；";
                                            }
                                            currentSubItem.Ycbz = "1";
                                            currentSubItem.Ycts = item.PGTS;
                                        }
                                        else
                                        {
                                            currentSubItem.Ycbz = "0";
                                            currentSubItem.Ycts = "";
                                        }
                                        break;
                                    case ">X":

                                        ll_pos = item.CKFW.IndexOf(">");
                                        if (ll_pos > 0)
                                        {
                                            ld_jy_ckxx = item.CKFW.Substring(ll_pos + 1, item.CKFW.Length);
                                            if (StringHelper.IsNumeric(ld_jy_ckxx))
                                            {
                                                ld_ckxx = decimal.Parse(ld_jy_ckxx);
                                            }
                                        }

                                        if (ld_tjjg <= ld_ckxx)
                                        {
                                            //异常 — 偏低
                                            li_xh += 1;
                                            if (item.SFJRXJ == "1")
                                            {
                                                ls_xj_temp = item.XMMC + "：" + item.PDTS + "；";
                                            }
                                            else
                                            {
                                                ls_xj_temp = item.PDTS + "；";
                                            }
                                            currentSubItem.Ycbz = "1";
                                            currentSubItem.Ycts = item.PDTS;
                                        }
                                        else
                                        {
                                            //正常（乙肝要特别处理）
                                            currentSubItem.Ycbz = "0";
                                            currentSubItem.Ycts = ksbh == "41" ? "阴性" : "";
                                        }
                                        break;
                                    case "<Y"://小于上限属正常范围

                                        ll_pos = item.CKFW.IndexOf("<");
                                        if (ll_pos > 0)
                                        {
                                            ld_jy_cksx = item.CKFW.Substring(ll_pos + 1, item.CKFW.Length);
                                            if (StringHelper.IsNumeric(ld_jy_cksx))
                                            {
                                                ld_cksx = decimal.Parse(ld_jy_cksx);
                                            }

                                        }
                                        if (ld_tjjg >= ld_cksx)
                                        {
                                            //异常 — 偏高
                                            li_xh += 1;

                                            if (item.SFJRXJ == "1")
                                            {
                                                ls_xj_temp = item.XMMC + "：" + item.PGTS + "；";
                                            }
                                            else
                                            {
                                                ls_xj_temp = item.PGTS + "；";
                                            }
                                            currentSubItem.Ycbz = "1";
                                            currentSubItem.Ycts = item.PGTS;
                                        }
                                        else
                                        {
                                            ///正常（免疫要特别处理）
                                            currentSubItem.Ycbz = "0";
                                            currentSubItem.Ycts = ksbh == "41" ? "阴性" : "";
                                            continue;
                                        }
                                        break;
                                    case "其它":

                                        if (string.IsNullOrEmpty(item.YCTS) || item.YCTS == "未见异常" || item.YCTS == "正常")
                                        {
                                            ///正常（免疫要特别处理）
                                            currentSubItem.Ycbz = "0";
                                            currentSubItem.Ycts = "未见异常";
                                            continue;
                                        }
                                        else
                                        {
                                            //异常 — 人工判断是否异常，没有固定标准或范围
                                            li_xh += 1;
                                            if (item.SFJRXJ == "1")
                                            {
                                                ls_xj_temp = item.XMMC + "：" + item.YCTS + "；";
                                            }
                                            else
                                            {
                                                ls_xj_temp = item.YCTS + "；";
                                            }
                                            currentSubItem.Ycbz = "1";
                                            currentSubItem.Ycts = item.YCTS;
                                        }

                                        break;
                                }

                                if (item.XMMC == "身高" || item.XMMC == "体重")
                                {
                                    if (item.SFJRXJ == "1")
                                    {
                                        ls_xj_temp = item.XMMC + "：" + item.JG + item.XMDW + "；";
                                    }
                                    else
                                    {
                                        ls_xj_temp = item.JG + item.XMDW + "；";
                                    }
                                }

                                //====================================================================
                                //判断 收缩压/舒张压  结论
                                //====================================================================
                                var ls_xy_zd = string.Empty;
                                if (ls_ssy_mc == "收缩压" && ls_szy_mc == "舒张压")
                                {
                                    //ls_xy_zd = uf_compute_xyz(tmpJlmxList, jbxx, tjbh, ksbh, zhbh, true, ls_xj, ref gs_jy);
                                    cbList.Add(item.XMBH);
                                    ls_xy_zd = uf_compute_xyz(curXj, tmpJlmxList, jbxx, tjbh, ksbh, zhbh, item.XMBH, item.XMMC, ref gs_jy);
                                    if (string.IsNullOrEmpty(ls_xy_zd))
                                    {
                                        ls_xj_temp = "血压：" + ls_ssy_sz + "/" + ls_szy_sz + "mmHg；";
                                    }
                                    else
                                    {
                                        ls_xj_temp = "血压：" + ls_szy_sz + "/" + ls_ssy_sz + "mmHg" + " " + ls_xy_zd + "；";
                                    }

                                    ls_szy_mc = "";
                                    ls_ssy_mc = "";
                                }
                            }
                        }
                        break;
                }

                //不是检查项目类型时，在小结中要特别一行显示
                switch (item.XMLX)
                {
                    case "0":
                        ls_xj = ls_xj + ls_xj_temp;
                        break;
                    case "1":
                        ls_qtxj = item.SFJRXJ == "1" ? ls_qtxj + item.XMMC + "：" + item.JG + "。\n\r" : ls_qtxj + item.XMMC + "。\n\r";
                        break;
                    case "2":
                        ls_qtxj = item.SFJRXJ == "1" ? ls_cbzd + item.XMMC + "：" + item.JG + "。\n\r" : ls_cbzd + item.XMMC + "。\n\r";
                        break;
                }

                //特殊科室特殊对待
                if (item.XMBH == "010002")
                {
                    cbList.Add(item.XMBH);
                    decimal ld_BMI = 0;
                    var ls_jynr = string.Empty;
                    var ls_BMI = string.Empty;
                    var ls_zd = string.Empty;
                    var ls_tjjg = string.Empty;
                    //是设置的 BMI 编号
                    if (cs_TJGL_BMI_XM.Contains(zhbh))
                    {
                        //固定死的 ，应该是特殊处理
                        var tmpBMI = uf_compute_bds(tmpJlmxList, tjbh, "B000001");
                        ld_BMI = tmpBMI.HasValue ? decimal.Parse(tmpBMI.Value.ToString()) : 0;
                        ls_zd = gf_get_zdmc_new("B000001", ld_BMI, tjbh, item.KSBM.Trim(), item.ZHBH, item.XMBH, item.XMMC, ref ls_jynr);

                        //更新体质指数检查项
                        ls_tjjg = (ld_BMI).ToString("#0.00");

                        var zhxm = tmpJlmxList.Find(p => p.Xmbh == zhbh);
                        if (zhxm != null)
                        {
                            zhxm.Jg = ls_tjjg;
                            tjjlmxb.Update(zhxm);
                        }

                        ls_BMI = "体重指数为：" + ls_tjjg;
                        ls_xj = string.IsNullOrEmpty(ls_xj) ? ls_BMI : ls_xj + ls_BMI;

                        if (string.IsNullOrEmpty(ls_zd))
                        {
                            ls_xj = ls_xj + "；";
                        }
                        else
                        {
                            gs_jy = gs_jy + ls_jynr;
                            ls_xj = ls_xj + " " + ls_zd + "；";
                        }
                    }
                }

                string tempJg = string.IsNullOrEmpty(currentSubItem.Ycts) ? currentSubItem.Jg : currentSubItem.Ycts;

                if (!xjFlag)
                {
                    string t_jy = string.Empty;
                    var jyList = zdjyb.GetList(p =>
                      p.Ksbm.Trim() == currentSubItem.Ksbm.Trim() &&
                      (xjContent.Trim().Contains(p.Mc.Trim()) ||
                      xjContent.Trim() == p.Mc.Trim())).Distinct();

                    foreach (var jyItem in jyList)
                    {
                        addJbqk(ref t_jy, jyItem.Mc, tjbh, currentSubItem.Ksbm.Trim(), currentSubItem.Xmbh, currentSubItem.Zhbh, currentSubItem.Xmmc, false);
                        gs_jy += t_jy;
                    }
                }
                else
                {
                    //生成疾病和建议  判断是异常的且有结果的且不包含在屏蔽项目的。（屏蔽项目一般指血压、收缩压、舒张压、体重那些）
                    if (currentSubItem.Ycbz == "1" && tempJg != string.Empty && !cbList.Contains(currentSubItem.Xmbh))
                    //if (tempJg != string.Empty && !cbList.Contains(currentSubItem.Xmbh))
                    {
                        string t_jy = string.Empty;
                        //根据表达式配置生成诊断、疾病和建议
                        var t_zd = uf_compute_xyz(curXj, tmpJlmxList, jbxx, tjbh, ksbh, zhbh, currentSubItem.Xmbh, currentSubItem.Xmmc, ref t_jy);

                        //如果表达式配置没有生成，则按照普通方法生成
                        if (string.IsNullOrEmpty(t_zd))
                        {
                            addJbqk(ref t_jy, tempJg, tjbh, currentSubItem.Ksbm.Trim(), currentSubItem.Xmbh, currentSubItem.Zhbh, currentSubItem.Xmmc, false);
                        }

                        gs_jy += t_jy;
                    }
                }
                tjjlmxb.Update(currentSubItem);
            }

            //如果所有都未检
            if (wjsl == xmList.Count) return false;

            if ((ksxx.Kslx == "1" || ksxx.Kslx == "2") && !string.IsNullOrEmpty(ls_xj) && StringHelper.Right(ls_xj, 1) == "；")
            {
                ls_xj = StringHelper.Left(ls_xj, ls_xj.Length - 1) + "。";
            }

            //合并小结内容
            ls_xj = ls_qtxj + ls_xj + ls_cbzd;
            ls_xj = string.IsNullOrEmpty(ls_xj) ? ksxx.Xjxx : ls_xj;

            //带有排序的生成建议数据
            gs_jy = string.Empty;
            var jbqkArr = db.TjJbqk.Local.Where(p => p.Tjbh == tjbh && p.Zhbh == zhbh).OrderByDescending(p => p.Jbmc).ToList();
            foreach (var item in jbqkArr)
            {
                gs_jy += !string.IsNullOrEmpty(item.Jynr) ? ("[" + item.Jbmc + "]" + "：" + "\r" + CleanString(item.Jynr, true) + "\r\n\r\n") : string.Empty;
            }

            //生成组合项目的小结
            var xmxj = xjb.Where(p => p.Tjbh == tjbh && p.Ksbm.Trim() == ksbh && p.Zhbh == zhbh).FirstOrDefault();
            if (xmxj != null)
            {
                xmxj.Xjrq = string.IsNullOrEmpty(xgrq) ? DateTime.Now : DateTime.Parse(xgrq);
                xmxj.Xjys = xjys;
                xmxj.Czy = czy;
                xmxj.Xgr = xjys;
                xmxj.Xj = xjFlag ? ls_xj : xjContent;
                xmxj.Jy = gs_jy;
                xmxj.Jsbz = "1";
                xmxj.Tpzt = "0";
                //xmxj.Ksbm = ksbh;

                xjb.Update(xmxj);
            }
            else
            {
                xmxj = new TjTjxj();
                xmxj.Xjrq = string.IsNullOrEmpty(xgrq) ? DateTime.Now : DateTime.Parse(xgrq);
                xmxj.Xjys = xjys;
                xmxj.Czy = czy;
                xmxj.Xgr = xjys;
                xmxj.Xj = xjFlag ? ls_xj : xjContent;
                xmxj.Jy = gs_jy;
                xmxj.Jsbz = "1";
                xmxj.Tpzt = "0";
                xmxj.Ksbm = ksbh;
                xmxj.Tjbh = tjbh;
                xmxj.Zhbh = zhbh;

                xjb.Add(xmxj);
            }

            //考虑到接口也调用这个生成小结的方法，未了提升效率，兼顾接口和程序，所以讲SaveChanges()注释，需要调用的时候手动SaveChanges
            //最后保存 提交到数据库
            //tjjlmxb.SaveChanges();

            return true;
        }

        /// <summary>
        /// 根据表达式计算诊断名称并生成疾病和建议
        /// </summary>
        /// <param name="as_bdsbh"></param>
        /// <param name="ad_tzzs"></param>
        /// <param name="as_ksdm"></param>
        /// <returns></returns>
        private string gf_get_zdmc_new(string as_bdsbh, decimal ad_tzzs, string tjbh, string ksdm, string zhbh, string xmbh, string xmmc, ref string jynr)
        {
            string ls_zdmc = string.Empty, ls_zdzdbh;
            bool lb_zdbh = false;
            bool lb_zdbh2 = false;
            string ls_ckz, ls_TJLJZF, ls_BJYSF;

            //根据表达式编号获取 所有不重复的诊断
            var lds_zdzdbh = (from tj in zdtjb.Rows
                              join js in zdjsb.Rows on tj.Zdzdbh equals js.Zdzdbh
                              where tj.Bdsbh == as_bdsbh
                              group tj by tj.Zdzdbh into gp
                              select new { ZDZDBH = gp.Key }).Select(P => P.ZDZDBH).ToList();

            //获取某一表达式先关的所有诊断详细信息
            var lds_zdzdbh2 = zdtjb.GetList(p => p.Bdsbh == as_bdsbh).OrderBy(o => o.Ccxh).ToList();

            //诊断设置信息
            var lds_zdzdbh3 = zdjsb.Rows;

            foreach (var i in lds_zdzdbh)
            {
                ls_zdzdbh = i;
                var tmpzdjs = lds_zdzdbh2.Where(p => p.Zdzdbh == i).ToList();

                lb_zdbh = false;
                lb_zdbh2 = false;

                for (int j = 0; j < tmpzdjs.Count; j++)
                {
                    ls_ckz = string.IsNullOrEmpty(tmpzdjs[j].Ckz) ? "0" : tmpzdjs[j].Ckz;
                    ls_BJYSF = tmpzdjs[j].Bjysf;

                    //第一次的循环
                    if (j == 0)
                    {
                        if (ls_BJYSF == ">" && ad_tzzs > decimal.Parse(ls_ckz))
                        {
                            lb_zdbh = true;
                            continue;
                        }
                        else if (ls_BJYSF == ">=" && ad_tzzs >= decimal.Parse(ls_ckz))
                        {
                            lb_zdbh = true;
                            continue;
                        }
                        else if (ls_BJYSF == "<" && ad_tzzs < decimal.Parse(ls_ckz))
                        {
                            lb_zdbh = true;
                            continue;
                        }
                        else if (ls_BJYSF == "<=" && ad_tzzs <= decimal.Parse(ls_ckz))
                        {
                            lb_zdbh = true;
                            continue;
                        }

                    }
                    else
                    {
                        if (ls_BJYSF == ">" && ad_tzzs > decimal.Parse(ls_ckz))
                        {
                            lb_zdbh2 = true;
                            continue;
                        }
                        else if (ls_BJYSF == ">=" && ad_tzzs >= decimal.Parse(ls_ckz))
                        {
                            lb_zdbh2 = true;
                            continue;
                        }
                        else if (ls_BJYSF == "<" && ad_tzzs < decimal.Parse(ls_ckz))
                        {
                            lb_zdbh2 = true;
                            continue;
                        }
                        else if (ls_BJYSF == "<=" && ad_tzzs <= decimal.Parse(ls_ckz))
                        {
                            lb_zdbh2 = true;
                            continue;
                        }

                        ls_TJLJZF = tmpzdjs[j].Tjljzf;
                    }
                }

                //如果 tmpzdjs 只有一条数据
                if (lb_zdbh && (lb_zdbh2 || tmpzdjs.Count() == 1))
                {
                    var obj = lds_zdzdbh3.Where(p => p.Zdzdbh == ls_zdzdbh).FirstOrDefault();

                    ls_zdmc = obj == null ? string.Empty : obj.Mc;
                }
            }

            if (!string.IsNullOrEmpty(ls_zdmc))
            {
                //生成疾病
                addJbqk(ref jynr, ls_zdmc, tjbh, ksdm, xmbh, zhbh, xmmc, true);
            }

            return ls_zdmc;
        }

        /// <summary>
        /// 新增疾病信息并返回 疾病的建议信息
        /// </summary>
        /// <param name="zdmc">特殊项目的话 为 其诊断名称，普通项目为其结果内容</param>
        /// <param name="tjbh">体检编号</param>
        /// <param name="ksbh">科室编号</param>
        /// <param name="xmbh">明细项目编号</param>
        /// <param name="zhbh">组合项目编号</param>
        /// <param name="xmmc">明细项目名称</param>
        /// <param name="sfts">是否是特殊项目？如 血压、收缩压、舒张压、体重那些，特殊项目则直接根据诊断名称去生成疾病，普通项目先判断其常见结果是否有指定诊断？如没有再根据 名称+结果的形式去生成</param>
        private bool addJbqk(ref string jynr, string zdmc, string tjbh, string ksbh, string xmbh, string zhbh, string xmmc, bool sfts)
        {
            //查找诊断是否存在
            TjSuggestion zdjy = null;

            if (string.IsNullOrEmpty(zdmc))
            {
                return false;
            }

            zdmc = zdmc.Trim();//去空格 比较，否则 容易 出不了结果

            if (sfts)
            {
                zdjy = zdjyb.GetList(p => p.Mc.Trim() == zdmc.Trim() && p.Ksbm.Trim() == ksbh.Trim()).FirstOrDefault();
            }
            else
            {

                //获取常见结果里的 诊断设置 ，当某种结果 指定是某种诊断的时候。该结果由人为控制
                var temp = xmjgb.GetList(p => p.Xmbh.Trim() == xmbh.Trim() && (string.IsNullOrEmpty(p.Jg) ? "" : p.Jg.Trim()) == zdmc).FirstOrDefault();

                //Update by wh at:2020-10-19 Remark:将之前根据结果和诊断名称匹配变为模糊匹配，因为有时候一个项目会有多个结果，所以需要模糊匹配。如：中医体质辨识
                //var temp = xmjgb.GetList(p => p.Xmbh.Trim() == xmbh.Trim() && zdmc.Contains((string.IsNullOrEmpty(p.Jg) ? "" : p.Jg.Trim()))).FirstOrDefault();
                if (temp != null && !string.IsNullOrEmpty(temp.Ms))
                {
                    zdjy = zdjyb.GetList(p => p.Mc.Trim() == temp.Ms.Trim() && p.Ksbm.Trim() == ksbh.Trim()).FirstOrDefault();
                }
                else
                {   //根据名称或名称+结果的方式去获取 如：免疫球蛋白G(IgG)偏高
                    zdjy = zdjyb.GetList(p => p.Mc.Trim() == zdmc.Trim() || p.Mc.Trim() == xmmc + zdmc.Trim()
                    && p.Ksbm.Trim() == ksbh.Trim()).FirstOrDefault();
                }
            }

            //存在诊断，且当前的诊断确定是疾病的
            if (zdjy != null && zdjy.Sfjb.Trim() == "1")
            {
                ////查询本地
                //TjJbqk jb = db.TjJbqk.Local.FirstOrDefault(p => p.Tjbh == tjbh && p.Jbbm.Trim() == zdjy.Jbbh.Trim() && p.Ksbm.Trim() == ksbh && p.Zhbh.Trim() == zhbh);

                //if (jb == null)
                //{
                //    //查询数据库
                //    jb = jbqkb.Get(p => p.Tjbh == tjbh && p.Jbbm.Trim() == zdjy.Jbbh.Trim() && p.Ksbm.Trim() == ksbh && p.Zhbh.Trim() == zhbh);
                //}

                ////验证是否有相同的疾病，如有则不添加
                //if (jb != null) return false;

                //获取疾病的种子号
                var xh = zzb.GetKey("TJ_JBQK");

                //新增一个疾病
                jbqkb.Add(new TjJbqk
                {
                    Jbmc = zdjy.Mc,
                    Jbbm = zdjy.Jbbh,
                    Tjbh = tjbh,
                    Ksbm = ksbh,
                    Jynr = zdjy.Jynr,
                    Sfjb = zdjy.Sfjb,
                    Xmbh = xmbh,
                    Zhbh = zhbh,
                    Jlxh = xh
                });
            }

            //jynr = zdjy != null && !string.IsNullOrEmpty(zdjy.Jynr) ? ("[" + zdjy.Mc + "]" + "：" + "\r" + zdjy.Jynr + "\n\r") : string.Empty;

            jynr = zdjy != null && !string.IsNullOrEmpty(zdjy.Jynr) ? ("[" + zdjy.Mc + "]" + "：" + "\r" + zdjy.Jynr) : string.Empty;
            if (jynr.Trim() == "")
            {
                return true;
            }
            jynr = CleanString(jynr);

            return true;
        }

        ///计算血压值
        /// <param name="jlmxlist"></param>
        /// <param name="jbxx"></param>
        /// <param name="tjbh"></param>
        /// <param name="ksdm"></param>
        /// <param name="zhbh"></param>
        /// <returns></returns>
        private string uf_compute_xyz(TjTjxj curXj, List<TjTjjlmxb> jlmxlist, TjpersonInfoDto jbxx,
            string tjbh, string ksdm, string zhbh, string xmbh, string xmmc, ref string ls_jynr)
        {
            string ls_return = string.Empty;
            string jynr = string.Empty;

            //不存在记录就退出
            if (jbxx == null) return "";

            #region 该人员所涉及到的所有自动诊断表达式以及条件配置数据

            //获取所有的表达式条件Key 表达式Key包含 表示编号和项目编号
            var tmpkeylist = jlmxlist.Where(p => p.Sfzh != "1" && p.Ksbm.Trim() == ksdm && p.Zhbh.Trim() == zhbh && p.Xmbh.Trim() == xmbh).GroupBy(g => g.Xmbh.Trim()).Select(p => p.Key).
                Union(bdsxxxxb.GetList().GroupBy(g => g.Bdsbh.Trim()).Select(p => p.Key)).ToList();

            //获取该人员体检项目所有涉及到的表达式条件编号
            var tmpbdstjList = zdtjb.Rows.Where(p => tmpkeylist.Select(o => o.ToString().Trim()).Contains(p.Bdsbh.Trim())).
                GroupBy(g => g.Zdzdbh).Select(p => p.Key).ToList();

            //最终获取所有表达式
            var tembdsjsList = zdjsb.Rows.Where(p => tmpbdstjList.Contains(p.Zdzdbh) && p.Szks.Trim() == ksdm).ToList();

            #endregion

            //如果没有设置表达式
            if (tembdsjsList.Count <= 0) return string.Empty;
            foreach (var i in tembdsjsList)
            {
                //条件过滤
                if ((i.Xb > 0 && jbxx.XB != i.Xb) ||
                    jbxx.NL < i.Nlqsz ||
                    jbxx.NL > i.Nlzzz ||
                    (i.Zy > 0 && i.Zy != jbxx.ZY) ||
                    (i.Hyzk > 0 && i.Hyzk != jbxx.HYZK)
                    ) continue;

                //判断是否符合该疾病的判断条件
                if (uf_compute_jbtj(curXj, jlmxlist, i.Zdzdbh, ksdm, tjbh, true))
                {
                    //int jbbj = 0;
                    string jbmc = "";
                    var zdInfo = zdjyb.GetList(p => p.Jbbh.Trim() == i.Jbbh.Trim()).FirstOrDefault();
                    jbmc = zdInfo == null ? string.Empty : zdInfo.Mc;

                    //// 检查疾病标记是否有效
                    //jbbj = uf_check_jbbh(i.Jbbh, ref jbmc, ref jynr, tjbh);

                    //if (jbbj <= 0) continue;

                    ////小结包含的疾病不重复
                    //if (curXj.Xj.IndexOf(jbmc) > 0) continue;

                    //List<string> xyType = new List<string> { "收缩压", "舒张压" };

                    ////获取包含  "收缩压", "舒张压" 的项目设置数据
                    //var xyxmdm = xmdmb.GetList(p => xyType.Contains(p.Xmmc.Trim()));

                    ////根据项目获取表达式条件
                    //var zdzdtjInfo = zdtjb.GetList(p => xyxmdm.Select(s => s.Xmbh).Contains(p.Bdsbh));

                    ////获取"收缩压", "舒张压" 的诊断条件数量
                    //var xyjbCount = (from ii in zdjsb.Rows
                    //                 join jj in zdjyb.Rows on ii.Jbbh equals jj.Jbbh
                    //                 where jj.Jbbh == i.Jbbh && ii.Szks.Trim() == "01" &&
                    //                 zdzdtjInfo.Select(o => o.Zdzdbh).Contains(ii.Zdzdbh)
                    //                 select new { ii.Jbbh }).Count();

                    //if (xyjbCount <= 0) continue;

                    if (!string.IsNullOrEmpty(jbmc))
                    {
                        //追加疾病名称
                        ls_return += jbmc + " ";

                        string t = string.Empty;
                        //根据疾病名称生成疾病和建议
                        addJbqk(ref t, jbmc, tjbh, ksdm, xmbh, zhbh, xmmc, true);
                        ls_jynr += t;
                    }
                }
            }

            return ls_return;
        }

        ///// <summary>
        /////检查疾病编号是否有效 
        /////返回-1 无效，1 疾病 2异常 3提示 9其它 
        ///// </summary>
        ///// <param name="as_jbbh"></param>
        ///// <param name="as_jbmc"></param>
        ///// <param name="as_jbxx"></param>
        ///// <param name="as_tjbh"></param>
        ///// <returns></returns>
        //private int uf_check_jbbh(string as_jbbh, ref string as_jbmc, ref string as_jbxx, string as_tjbh)
        //{
        //    //检查基础设置 诊断建议中 是否存在该诊断建议（疾病）
        //    var zdInfo = zdjyb.GetList(p => p.Jbbh.Trim() == as_jbbh.Trim()).FirstOrDefault();
        //    if (zdInfo == null) return -1;

        //    //检查是否已经有该疾病  
        //    //(此处为时时查询，因为疾病总在不断增加，不能预先查询，这样导致读取不到后面新加的疾病)
        //    var jbInfo = jbqkb.Get(p => p.Jbbm.Trim() == as_jbbh.Trim() && p.Tjbh == as_tjbh);
        //    if (jbInfo != null) return -1;

        //    //取建议名称及建议内容
        //    as_jbmc = string.IsNullOrEmpty(zdInfo.Mc) ? "" : zdInfo.Mc;
        //    as_jbxx = string.IsNullOrEmpty(zdInfo.Jynr) ? "" : zdInfo.Jynr;
        //    //异常
        //    zdInfo.Sfjb = string.IsNullOrEmpty(zdInfo.Sfjb) ? "2" : zdInfo.Sfjb;

        //    return int.Parse(zdInfo.Sfjb);
        //}

        /// <summary>
        ///判断当前体检人员是否符合该自动诊断的所有判断条件
        ///所有判断条件在ads_jbtj中
        ///ab_flg标志是否只判断当前科室开展项目的条件
        /// </summary>
        /// <param name="as_tjbh"></param>
        /// <param name="ab_flg"></param>
        /// <returns></returns>
        private bool uf_compute_jbtj(TjTjxj curXj, List<TjTjjlmxb> jlmxlist, string zdzdbh, string ksbh,
            string as_tjbh, bool ab_flg)
        {
            long ll_cnt = 0;
            string ls_bds = "", ls_qzkh = "", ls_hzkh = "", ls_value = "", ls_ljgx = "";

            var tmpzdtjList = zdtjb.GetList(p => p.Zdzdbh == zdzdbh);

            if (tmpzdtjList.Count > 0)
            {
                var tmpxmbh = string.Empty;
                var tmpvalue = string.Empty;
                foreach (var j in tmpzdtjList)
                {
                    ll_cnt++;
                    j.Qzkf = string.IsNullOrEmpty(j.Qzkf) ? string.Empty : j.Qzkf;
                    j.Bdsbh = string.IsNullOrEmpty(j.Bdsbh) ? string.Empty : j.Bdsbh;
                    j.Bjysf = string.IsNullOrEmpty(j.Bjysf) ? string.Empty : j.Bjysf;
                    j.Ckz = string.IsNullOrEmpty(j.Ckz) ? string.Empty : j.Ckz;

                    ls_qzkh = j.Qzkf;

                    tmpxmbh = tmpxmbh + j.Bdsbh + ",";

                    //如果科室小结
                    if (j.Bdsbh.ToLower() == "xj")
                    {
                        tmpvalue = uf_compute_bjz_ksxj(curXj.Xj, j.Bjysf, j.Ckz).ToString();
                    }
                    //如果是表达式用途的
                    else if (j.Bdsbh.ToLower().Contains("b"))
                    {
                        tmpvalue = uf_compute_bjz_bds(jlmxlist, as_tjbh, j.Bdsbh, j.Bjysf, j.Ckz).ToString();
                    }
                    //普通项目
                    else
                    {
                        //如果该项目不是当前科室开展的，就直接返回FALSE(总检室应除外)
                        if (ab_flg)
                        {
                            //主要为避免出现了建议，但是看不到对应的项目结果
                            //查询是否是当前科室开展的项目
                            var tmpdqksxm = jlmxlist.Where(p => p.Ksbm.Trim() == ksbh && p.Xmbh == j.Bdsbh.Trim()).ToList();
                            if (tmpdqksxm.Count > 0)
                                ls_value = uf_compute_bjz_xm(jlmxlist, as_tjbh, j.Bdsbh, j.Bjysf, j.Ckz).ToString();

                            else    //不是当前科室开展的
                                ls_value = "false";
                        }
                        else
                        {
                            ls_value = uf_compute_bjz_xm(jlmxlist, as_tjbh, j.Bdsbh, j.Bjysf, j.Ckz).ToString();
                        }
                    }
                    ls_hzkh = string.IsNullOrEmpty(j.Hzkf) ? "" : j.Hzkf;
                    ls_ljgx = string.IsNullOrEmpty(j.Tjljzf) ? "" : j.Tjljzf;

                    ls_bds += ls_qzkh + ' ' + ls_value + ' ' + ls_hzkh;

                    if (ll_cnt != tmpzdtjList.Count)
                        ls_bds += ls_ljgx;
                }
                return uf_compute_ljbds(ls_bds);
            }

            return false;
        }

        /// <summary>
        /// 计算逻辑运算表达式的值
        /// </summary>
        /// <returns></returns>
        private bool uf_compute_ljbds(string as_bds)
        {
            bool lb_value;
            int li_start, li_end;
            string ls_sign_bds;

            //如果含有括号，就先计算括号内的表达式
            while (as_bds.IndexOf(")") > 0)
            {
                li_start = uf_get_kuohao(as_bds, "(");
                li_end = uf_get_kuohao(as_bds, ")");
                //if (li_start >= 0 && li_end > 0)
                //{
                //无括号的表达式
                ls_sign_bds = as_bds.Substring(li_start + 1, (li_end - 1) - (li_start + 1) + 1);

                lb_value = uf_compute_ljbds(ls_sign_bds);
                //as_bds = as_bds.Substring(1, li_start - 1) + lb_value + as_bds.Substring(li_end + 1);
                as_bds = as_bds.Substring(0, li_start) + lb_value + as_bds.Substring(li_end + 1);
                //}
                //else
                //{
                //    break;
                //}
            }

            lb_value = uf_compute_sign_ljbds(as_bds);

            return lb_value;
        }

        /// <summary>
        /// 计算不带括号的条件值
        /// </summary>
        /// <param name="as_bds"></param>
        /// <returns></returns>
        private bool uf_compute_sign_ljbds(string as_bds)
        {
            //计算无括号的逻辑表达式,从左到右计算顺序
            //如：false or true and false or true
            bool lb_value, lb_left, lb_right;
            string ls_or, ls_and;
            int li_or, li_and;
            string ls_left, ls_right;

            as_bds = as_bds.ToLower();
            ls_or = "or";
            ls_and = "and";

            while (true)
            {
                //从右边开始查找
                li_or = uf_find_from_end(as_bds, ls_or);

                li_and = uf_find_from_end(as_bds, ls_and);

                //表示找不到or和and
                if (li_or == li_and) break;

                //or运算
                if (li_or > li_and)
                {
                    ls_left = as_bds.Substring(0, li_or - 1).Trim();

                    //ls_right = as_bds.Substring(li_or + ls_or.Length).Trim();
                    ls_right = as_bds.Substring(li_or + 1).Trim();

                    lb_left = uf_compute_sign_ljbds(ls_left);

                    lb_right = ls_right.ToLower().Trim() == "true" ? true : false;

                    return (lb_left || lb_right);
                }
                else    //and 运算
                {
                    ls_left = as_bds.Substring(0, li_and - 1).Trim();

                    //ls_right = as_bds.Substring(li_and + ls_and.Length).Trim();
                    ls_right = as_bds.Substring(li_and + 2).Trim();

                    lb_left = uf_compute_sign_ljbds(ls_left);

                    lb_right = lb_right = ls_right.ToLower().Trim() == "true" ? true : false;

                    return (lb_left && lb_right);
                }
            }

            lb_value = as_bds.ToLower().Trim() == "true" ? true : false;

            return lb_value;
        }

        /// <summary>
        ///从右边开始查找字符串的起始位置
        ///as_find是要查找的字符串
        /// </summary>
        /// <param name="as_bds"></param>
        /// <param name="as_find"></param>
        /// <returns></returns>
        private int uf_find_from_end(string as_bds, string as_find)
        {
            int li_pos = 0, i, li_len;
            string ls_bds;
            li_len = as_find.Length;
            for (i = as_bds.Length; i >= 0; i--)
            {
                if (i <= li_len) return 0;
                ls_bds = StringHelper.Left(as_bds, i);
                if (StringHelper.Right(ls_bds, li_len) == as_find)
                {
                    li_pos = i - li_len + 1;
                    break;
                }
            }
            return li_pos;
        }

        /// <summary>
        /// 计算指定体检人员，指定体检项目的逻辑值
        /// </summary>
        /// <param name="jlmxlist"></param>
        /// <param name="as_tjbh"></param>
        /// <param name="as_xmbh"></param>
        /// <param name="as_ysf"></param>
        /// <param name="as_bjz"></param>
        /// <returns></returns>
        private bool uf_compute_bjz_xm(List<TjTjjlmxb> jlmxlist, string as_tjbh, string as_xmbh, string as_ysf, string as_bjz)
        {
            //计算指定体检人员，指定体检项目的逻辑值
            string ls_value, ls_szlx;
            double ld_bjz, ld_value;

            //获取项目基础设置的对象 并且取体检项目的类型
            var xm = xmdmb.Get(p => p.Xmbh == as_xmbh);
            ls_szlx = xm == null ? "" : xm.Szlx;

            //获取当前指定的体检记录明细对象
            var jlmx = jlmxlist.Where(p => p.Sfzh != "1" && p.Tjbh == as_tjbh && p.Xmbh == as_xmbh).FirstOrDefault();
            ls_value = xm == null ? "" : jlmx.Jg;

            if (string.IsNullOrEmpty(ls_value)) return false;
            if (string.IsNullOrEmpty(as_ysf)) return false;
            if (string.IsNullOrEmpty(as_bjz)) return false;

            //如果运算符是字符型的比较,就用字符的比较方式
            if (as_ysf.ToUpper().Trim() == "LIKE" || as_ysf.ToUpper().Trim() == "NLIKE")
            {
                ls_szlx = "C";
            }

            switch (ls_szlx.ToUpper())
            {
                case "N"://数值
                    if (!StringHelper.IsNumeric(as_bjz)) return false;
                    ld_bjz = double.Parse(as_bjz);

                    //如果实际值不是数值型，可能存在>,<等比较符号，
                    //这时用智能数值比较算法
                    if (!StringHelper.IsNumeric(ls_value))
                    {
                        return uf_compute_bjz_zn(ls_value, as_ysf, ld_bjz);
                    }

                    ld_value = double.Parse(ls_value);

                    switch (as_ysf.ToUpper().Trim())
                    {
                        case "=":

                            if (ld_value == ld_bjz) return true;
                            break;
                        case ">":

                            if (ld_value > ld_bjz) return true;
                            break;
                        case "<":

                            if (ld_value < ld_bjz) return true;
                            break;
                        case "<=":

                            if (ld_value <= ld_bjz) return true;
                            break;
                        case ">=":

                            if (ld_value >= ld_bjz) return true;
                            break;
                        case "<>":

                            if (ld_value != ld_bjz) return true;
                            break;
                        default:
                            return false;
                    }

                    break;
                case "C":	//字符
                    switch (as_ysf.ToUpper().Trim())
                    {
                        case "=":
                            if (ls_value == as_bjz) return true;
                            break;
                        case "LIKE":
                            if (ls_value.IndexOf(as_bjz) > 0) return true;
                            break;
                        case "NLIKE":
                            if (ls_value.IndexOf(as_bjz) < 0) return true;
                            break;
                        default:
                            return false;
                    }
                    break;

            }

            return false;
        }

        /// <summary>
        ///智能数值比较算法
        ///原理：实际值可能写成 <1000,若运算符是小于，比较值是100，结果当然返回true
        ///as_sjb	实际值；as_ysf 运算符；ad_bjz	比较值
        /// </summary>
        /// <param name="as_sjz"></param>
        /// <param name="as_ysf"></param>
        /// <param name="ad_bjz"></param>
        /// <returns></returns>
        private bool uf_compute_bjz_zn(string as_sjz, string as_ysf, double? ad_bjz)
        {
            if (ad_bjz == null) return false;
            //把实际值分成运算符与比较值
            string ls_sjysf;    //实际运算符
            double ld_sjbjz;    //实际比较值
            string ls_sjbjz;
            as_sjz = as_sjz.Trim();

            //取得实际运算符（英文半角）
            if (StringHelper.Left(as_sjz, 2) == ">=")
            {
                ls_sjysf = ">=";
                ls_sjbjz = StringHelper.Right(as_sjz, as_sjz.Length - 2).Trim();
            }
            else if (StringHelper.Left(as_sjz, 2) == "<=")
            {
                ls_sjysf = ">=";
                ls_sjbjz = StringHelper.Right(as_sjz, as_sjz.Length - 2).Trim();
            }
            else if (StringHelper.Left(as_sjz, 1) == ">")
            {
                ls_sjysf = ">";
                ls_sjbjz = (StringHelper.Right(as_sjz, as_sjz.Length - 1));
            }
            else if (StringHelper.Left(as_sjz, 1) == "<")
            {
                ls_sjysf = "<";
                ls_sjbjz = (StringHelper.Right(as_sjz, as_sjz.Length - 1));
            }
            else if (StringHelper.Left(as_sjz, 1) == "=")
            {
                ls_sjysf = "=";
                ls_sjbjz = (StringHelper.Right(as_sjz, as_sjz.Length - 1));
            }
            else
                return false;

            //取得实际比较值
            if (!StringHelper.IsNumeric(ls_sjbjz)) return false;
            ld_sjbjz = double.Parse(ls_sjbjz);

            //智能数值比较算法

            switch (as_ysf)
            {
                case "=":
                    return (ls_sjysf == "=" && ld_sjbjz == ad_bjz);

                case ">":
                    //如果实际运算符是大于，说明实际值可以大于等于比较值
                    if (ls_sjysf == ">" && ld_sjbjz >= ad_bjz)
                    {
                        return true;
                    }
                    //如果实际运算符是大于等于，说明实际值只能大于比较值
                    else if (ls_sjysf == ">=" && ld_sjbjz > ad_bjz)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case ">=":
                    //在运算符为大于等于的情况下，
                    //实际运算符可以为大于和大于等于
                    return ((ls_sjysf == ">" || ls_sjysf == ">=") && ld_sjbjz >= ad_bjz);
                case "<":
                    //在运算符为小于的情况下，
                    //实际运算符可以为小于和小于等于

                    //如果实际运算符是小于，说明实际值可以小于等于比较值
                    if (ls_sjysf == "<" && ld_sjbjz <= ad_bjz)
                    {
                        return true;
                    }
                    //如果实际运算符是小于等于，说明实际值只能小于比较值
                    else if (ls_sjysf == "<=" && ld_sjbjz < ad_bjz)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case "<=":
                    //在运算符为小于的情况下，
                    //实际运算符可以为小于和小于等于
                    //如果实际运算符是小于，说明实际值可以小于等于比较值
                    return ((ls_sjysf == "<" || ls_sjysf == "<=") && ld_sjbjz <= ad_bjz);
                default:
                    return false;
            }
        }

        /// <summary>
        /// 比较表达式的结果
        /// </summary>
        /// <param name="as_tjbh"></param>
        /// <param name="ls_xmbh"></param>
        /// <param name="ls_ysf"></param>
        /// <param name="ls_bjz"></param>
        /// <returns></returns>
        private bool uf_compute_bjz_bds(List<TjTjjlmxb> jlmxlist, string as_tjbh, string as_bdsbh, string as_ysf, string as_bjz)
        {
            double? ld_value;
            double ld_bjz;
            string ls_bds = string.Empty,
                ls_bdszf = string.Empty,
                ls_sfxm = string.Empty;
            var tmpvalue = string.Empty;

            ld_value = uf_compute_bds(jlmxlist, as_tjbh, as_bdsbh);

            //得出表达式的值
            if (ld_value == null) return false;

            if (!StringHelper.IsNumeric(as_bjz)) return false;
            ld_bjz = double.Parse(as_bjz);

            var equStr = as_ysf.ToUpper().Trim();
            if ((equStr == "=" && ld_value == ld_bjz) ||
                (equStr == ">" && ld_value > ld_bjz) ||
                (equStr == "<" && ld_value < ld_bjz) ||
                (equStr == "<=" && ld_value <= ld_bjz) ||
                (equStr == ">=" && ld_value >= ld_bjz) ||
                (equStr == "<>" && ld_value != ld_bjz)
                )
                return true;

            return false;
        }

        /// <summary>
        ///计算指定体检人员的表达式的值
        ///返回空为该体检人员没有参加指定的项目
        /// </summary>
        /// <param name="as_tjbh"></param>
        /// <param name="as_bdsbh"></param>
        /// <returns></returns>
        private double? uf_compute_bds(List<TjTjjlmxb> jlmxlist, string as_tjbh, string as_bdsbh)
        {
            double? ld_value;
            string ls_bds = string.Empty, ls_bdszf = string.Empty;
            var bdsList = bdsxxxxb.GetList(p => p.Bdsbh == as_bdsbh);

            foreach (var i in bdsList)
            {
                ls_bdszf = i.Bdszf;
                //区分项目编号还是数值
                if (i.Sfxm.Trim() == "1")
                {
                    //得到该项目的结果
                    var tmpxj = jlmxlist.Where(p => p.Xmbh == ls_bdszf && p.Sfzh != "1").FirstOrDefault();
                    ls_bdszf = tmpxj == null ? "" : tmpxj.Jg;

                    //返回空，表示该人员没有参加指定的项目
                    if (string.IsNullOrEmpty(ls_bdszf))
                    {
                        return null;
                    }
                }

                ls_bds += ls_bdszf;
            }

            //计算字符串式表达式的值
            ld_value = uf_compute_string_bds(ls_bds);

            return ld_value;
        }

        private double? uf_compute_string_bds(string as_bds)
        {
            double? ld_value;
            int li_start, li_end;
            string ls_sign_bds;

            //先计算有括号的表达式
            while (as_bds.IndexOf(")") > 0)
            {

                li_start = uf_get_kuohao(as_bds, "(");

                li_end = uf_get_kuohao(as_bds, ")");

                if (li_start > 0 && li_end > 0)
                {

                    //再判断无括号的表达式
                    ls_sign_bds = as_bds.Substring(li_start + 1, (li_end - 1) - (li_start + 1) + 1);

                    //递归调用自己
                    ld_value = uf_compute_string_bds(ls_sign_bds);

                    if (ld_value == null) return ld_value;

                    //as_bds = as_bds.Substring(1, li_start - 1) + ld_value + as_bds.Substring(li_end + 1);
                    as_bds = as_bds.Substring(0, li_start) + ld_value + as_bds.Substring(li_end + 1);
                }
                else
                {
                    break;
                }

            }

            //无括号计算表达式
            ld_value = uf_compute_sign_bds(as_bds);

            return ld_value;
        }

        /// <summary>
        /// 计算无括号表达式 返回NULL为异常
        /// </summary>
        /// <param name="as_bds"></param>
        /// <returns></returns>
        private double? uf_compute_sign_bds(string as_bds)
        {
            int li_len = 0, li_start = 0, li_end = 0;
            double? ld_value = null, ld_left, ld_right;
            string ls_ysf;
            li_len = as_bds.Length;

            //先计算乘除
            for (int i = 0; i < li_len; i++)
            {
                ls_ysf = as_bds.Substring(i, 1);
                if (ls_ysf != "*" && ls_ysf != "/") continue;

                //先取左边的值
                ld_left = uf_get_value(as_bds, i, "left", ref li_start);
                if (ld_left == null) return ld_left;

                //再取右边的值
                ld_right = uf_get_value(as_bds, i, "right", ref li_end);
                if (ld_right == null) return ld_right;

                switch (ls_ysf)
                {
                    case "*":
                        ld_value = ld_left * ld_right;
                        break;
                    case "/":
                        if (ld_right == 0) return 0;
                        ld_value = ld_left / ld_right;
                        break;
                }

                as_bds = as_bds.Substring(0, li_start) + ld_value + as_bds.Substring(li_end);
                i = 0;
                li_len = as_bds.Length;
            }
            //再计算加减
            li_len = as_bds.Length;
            for (int i = 0; i < li_len; i++)
            {
                ls_ysf = as_bds.Substring(i, 1);
                if (ls_ysf != "+" && ls_ysf != "-") continue;

                //先取左边的值
                ld_left = uf_get_value(as_bds, i, "left", ref li_start);
                if (ld_left != null) return ld_left;

                //再取右边的值
                ld_right = uf_get_value(as_bds, i, "right", ref li_end);
                if (ld_right != null) return ld_right;

                switch (ls_ysf)
                {
                    case "+":
                        ld_value = ld_left + ld_right;
                        break;
                    case "-":
                        if (ld_right == 0) return 0;
                        ld_value = ld_left - ld_right;
                        break;
                }

                as_bds = as_bds.Substring(1, li_start) + ld_value + as_bds.Substring(li_end);
                i = 0;
                li_len = as_bds.Length;
            }

            as_bds = as_bds.Trim();
            if (!StringHelper.IsNumeric(as_bds))
            {
                ld_value = null;
                return ld_value;
            }

            ld_value = double.Parse(as_bds);
            return ld_value;
        }

        /// <summary>
        /// 查找运算符左边或右边的值，ai_stop为遇到的运算符的位置
        /// </summary>
        /// <param name="as_bds"></param>
        /// <param name="ai_pos"></param>
        /// <param name="as_flag"></param>
        /// <param name="ai_stop"></param>
        /// <returns>返回空 为非数据类型</returns>
        private double? uf_get_value(string as_bds, int ai_pos, string as_flag, ref int ai_stop)
        {
            double? ld_value;
            int li_end, i, li_start;
            string ls_ysf, ls_value;

            if (as_flag.ToUpper() == "RIGHT")
            {

                //查找终止运算符
                li_start = ai_pos + 1;
                for (i = li_start; i < as_bds.Length; i++)
                {
                    ls_ysf = as_bds.Substring(i, 1);
                    if (ls_ysf == "+" ||
                        ls_ysf == "-" ||
                        ls_ysf == "*" ||
                        ls_ysf == "/"
                        )
                    {
                        ai_stop = i;
                        break;
                    }
                }
                //如果找不到就到最后
                //if (i > as_bds.Length) ai_stop = as_bds.Length + 1;
                //if (i >= as_bds.Length) ai_stop = as_bds.Length + 1;
                //li_end = ai_stop - 1;

                if (i >= as_bds.Length) ai_stop = as_bds.Length;
                li_end = ai_stop;

                //截取值并返回
                //ls_value = as_bds.Substring(li_start, li_end - li_start + 1).Trim();
                ls_value = as_bds.Substring(li_start, li_end - li_start).Trim();

                if (!StringHelper.IsNumeric(ls_value))
                {
                    ld_value = null;
                    return null;
                }

                ld_value = double.Parse(ls_value);
            }
            else
            {
                //终止查找运算符
                li_end = ai_pos - 1;

                for (i = li_end; i > 0; i--)
                {
                    ls_ysf = as_bds.Substring(i, 1);
                    if (ls_ysf == "+" ||
                       ls_ysf == "-" ||
                       ls_ysf == "*" ||
                       ls_ysf == "/"
                       )
                    {
                        ai_stop = i;
                    }
                }

                //如果找不到，就到最后
                if (i < 0) ai_stop = 0;
                li_start = ai_stop;

                //截取值并返回
                ls_value = as_bds.Substring(li_start, li_end - li_start + 1).Trim();

                if (!StringHelper.IsNumeric(ls_value))
                {
                    ld_value = null;
                    return null;
                }
                ld_value = double.Parse(ls_value);
            }
            return ld_value;
        }

        /// <summary>
        /// 获取指定括号的位置
        /// 如果是（ 返回第一个对应 ）的位置
        /// 如果是） 则直接返回第一个出现的位置
        /// </summary>
        /// <param name="as_bds"></param>
        /// <param name="as_kuohao"></param>
        /// <returns></returns>
        private int uf_get_kuohao(string as_bds, string as_kuohao)
        {
            switch (as_kuohao)
            {
                case ")":
                    return as_bds.IndexOf(as_kuohao);
                case "(":
                    int index = as_bds.IndexOf(")");
                    for (int i = index; i >= 0; i--)
                    {
                        if (as_bds.Substring(i, 1) == "(")
                            return i;
                    }
                    break;
                default:
                    return 0;
            }
            return -1;
        }

        /// <summary>
        /// 科室小结信息
        /// </summary>
        /// <param name="is_ksxj"></param>
        /// <param name="ls_ysf"></param>
        /// <param name="ls_bjz"></param>
        /// <returns></returns>
        private bool uf_compute_bjz_ksxj(string is_ksxj, string ls_ysf, string ls_bjz)
        {
            if (
                string.IsNullOrEmpty(is_ksxj) ||
                string.IsNullOrEmpty(ls_ysf) ||
                string.IsNullOrEmpty(ls_bjz))
            {
                return false;
            }
            else
            {
                var lowStr = ls_ysf.ToLower();
                if ((lowStr == "=" && is_ksxj == ls_bjz) ||
                    (lowStr == "like" && is_ksxj.Contains(ls_bjz)) ||
                    (lowStr == "nlike" && !is_ksxj.Contains(ls_bjz))
                    )
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 根据LIS接口的参考范围更新XMDM表
        /// </summary>
        /// <param name="xmbh">项目编号</param>
        /// <param name="ckdz">参考低值</param>
        /// <param name="ckgz">参考高值</param>
        /// <param name="gdbj">高低标记</param>
        /// <returns>新的参考范围值</returns>
        private string updateCkfw(string xmbh, string ckdz, string ckgz, string xmdw, string cs_TJ_LISJGJS)
        {
            if (string.IsNullOrEmpty(ckdz)) return string.Empty;
            var ckfwVal = string.Empty;
            var modify = false;
            var dz = StringHelper.Left(ckdz, 1);
            var gz = StringHelper.Left(ckgz, 1);
            var xm = xmdmb.Get(p => p.Xmbh.Trim() == xmbh);

            if (xm.Xmdw != xmdw)
            {
                xm.Xmdw = xmdw;
                modify = true;
            }

            if (StringHelper.IsNumeric(dz) && StringHelper.IsNumeric(gz))
            {
                var lowValue = decimal.Parse(ckdz);
                var heightValue = decimal.Parse(ckgz);

                if (xm.Ckxx != lowValue || xm.Cksx != heightValue)
                {
                    //xm.Szlx = "N";
                    //xm.Cklb = "X-Y";
                    xm.Ckxx = lowValue;
                    xm.Cksx = heightValue;
                    //xm.Pgts = "↑";
                    //xm.Pdts = "↓";
                    xm.Mrjg = null;
                    ckfwVal = ckdz + "-" + ckgz;
                    modify = true;
                }
            }
            else if (dz == "<")
            {
                var val = decimal.Parse(StringHelper.Mid(ckdz, 2));
                if (xm.Cksx != val)
                {
                    //xm.Szlx = "N";
                    //xm.Cklb = "<Y";
                    xm.Ckxx = null;
                    xm.Cksx = val;
                    //xm.Pgts = "↑";
                    //xm.Pdts = null;
                    xm.Mrjg = null;
                    ckfwVal = ckdz;
                    modify = true;
                }
            }
            else if (dz == ">")
            {
                var val = decimal.Parse(StringHelper.Mid(ckgz, 2));
                if (xm.Ckxx != val)
                {
                    //xm.Szlx = "N";
                    //xm.Cklb = ">X";
                    xm.Ckxx = val;
                    xm.Cksx = null;
                    //xm.Pgts = null;
                    //xm.Pdts = "↓";
                    xm.Mrjg = null;
                    ckfwVal = ckdz;
                    modify = true;
                }
            }
            else
            {
                if (xm.Mrjg != ckdz)
                {
                    //xm.Szlx = "C";
                    //xm.Cklb = "字符串";
                    xm.Ckxx = null;
                    xm.Cksx = null;
                    //xm.Pgts = null;
                    //xm.Pdts = null;
                    xm.Mrjg = ckdz;
                    ckfwVal = "";
                    modify = true;
                }
            }

            //如果参数设置了允许更新 基础表！
            //if (cs_TJ_LISJGJS.ToLower() == "y" && modify)
            if (modify)
            {
                xmdmb.Update(xm);
            }
            return ckfwVal;
        }
        #endregion

        #region 历次对比相关函数

        public dynamic GetBaseInfoByDah(string dah)
        {
            return tjDab.Get(p => p.Dabh == dah);
        }

        public dynamic GetTjcsListByDah(string dah)
        {
            //选中  序号  体检日期  体检号  身份证  健康号  档案号
            var query = (from dagxb in db.TjTjdagxb
                         where dagxb.Jkh == dah || dagxb.Dabh == dah
                         orderby dagxb.Tjbh descending
                         select new
                         {
                             rowNum = "",
                             tjrq = dagxb.Tjrq,
                             tjbh = dagxb.Tjbh,
                             sfzh = dagxb.Sfzh,
                             jkh = dagxb.Jkh,
                             dah = dagxb.Dabh
                         }).ToList();

            return query;
        }

        public dynamic GetYcxmListByDah(string dah)
        {
            /* 迁移存储过程实现
             * execute dbo.p_history_tjycxm;1 @jkh_parm = 'D100020001'
             * a.TJBH, c.XMBH AS XMBH, c.XMMC AS XMMC, ISNULL(JG, '') as JG, a.TJRQ AS TJRQ, c.XSSX, b.ZHBH,b.YCBZ
             * 1. 首先查询出所有异常项目
             * 2. 获取异常项目的体检编号
             * 3. 查询不在异常项目的体检编号的所有项目
             */
            var query = (from dab in db.TjTjdagxb
                         join tjjlmxb in db.TjTjjlmxb on dab.Tjbh equals tjjlmxb.Tjbh
                         join tjxmb in db.TjXmdm on tjjlmxb.Xmbh equals tjxmb.Xmbh
                         where dab.Dabh == dah && tjjlmxb.Ycbz == "1"
                         orderby dab.Tjbh descending
                         select new
                         {
                             Tjbh = dab.Tjbh,
                             Xmbh = tjxmb.Xmbh,
                             Xmmc = tjxmb.Xmmc,
                             Jg = tjjlmxb.Jg == null ? "" : tjjlmxb.Jg,
                             Tjrq = dab.Tjrq,
                             Xssx = tjxmb.Xssx,
                             Zhbh = tjjlmxb.Zhbh,
                             Ycbz = tjjlmxb.Ycbz
                         }).ToList();

            /*以下为行转列*/
            DataTable dtResult = new DataTable();
            var listTjrq = query.Select(x => x.Tjrq).Distinct().ToList();
            var listXmbh = query.Select(x => x.Xmbh).Distinct().ToList();
            int num = 1;
            //表头
            dtResult.Columns.Add("rowNum");
            dtResult.Columns.Add("Xmbh");
            dtResult.Columns.Add("Xmmc");
            dtResult.Columns.Add("Tjrq");
            foreach (var val in listTjrq)
            {
                string colName = GetDateTime(val.ToString()).ToString("yyyy-MM-dd");
                dtResult.Columns.Add(colName + "JG");
                dtResult.Columns.Add(colName + "SFYC");
            }
            //表格体
            foreach (var val in listXmbh)
            {
                DataRow row = dtResult.NewRow();
                var queryTemp = query.Where(p => p.Xmbh == val).FirstOrDefault();
                row["rowNum"] = num;
                row["Xmbh"] = queryTemp.Xmbh;
                row["Xmmc"] = queryTemp.Xmmc;
                foreach (var valTjrq in listTjrq)
                {
                    var queryTemp1 = query.Where(p => p.Xmbh == val && p.Tjrq == valTjrq).FirstOrDefault();
                    string colName = GetDateTime(valTjrq.ToString()).ToString("yyyy-MM-dd");
                    row[colName + "JG"] = queryTemp1 == null ? " " : queryTemp1.Jg;
                    row[colName + "SFYC"] = queryTemp1 == null ? "否" : "是";
                    row["Tjrq"] = colName;
                }
                dtResult.Rows.Add(row);
                num++;
            }
            return dtResult;
        }

        public dynamic GetYcjbListByDah(string dah)
        {
            /* 迁移存储过程实现  
             * execute dbo.p_history_tjycjb;1 @jkh_parm = 'D100020001'
             * a.TJBH,b.JBBM AS JBBM, b.JBMC AS JBMC, '1' AS SFJB,a.TJRQ 
             */
            var query = (from dab in db.TjTjdagxb
                         join jbqk in db.TjJbqk on dab.Tjbh equals jbqk.Tjbh
                         where dab.Dabh == dah
                         orderby dab.Tjbh descending
                         select new
                         {
                             Tjbh = dab.Tjbh,
                             Jbbm = jbqk.Jbbm,
                             Jbmc = jbqk.Jbmc,
                             Sfjb = "1",
                             Tjrq = dab.Tjrq
                         }).AsNoTracking().ToList();


            /*以下为行转列*/
            DataTable dtResult = new DataTable();
            var listTjrq = query.Select(p => p.Tjrq).Distinct().ToList();
            var listJbbh = query.Select(p => p.Jbbm).Distinct().ToList();
            int num = 1;
            //表头
            dtResult.Columns.Add("rowNum");
            dtResult.Columns.Add("Jbbh");
            dtResult.Columns.Add("Jbmc");
            foreach (var val in listTjrq)
            {
                DateTime time = GetDateTime(val.ToString());
                dtResult.Columns.Add(time.ToString("yyyy-MM-dd"));
            }
            //具体数据
            foreach (var val in listJbbh)
            {
                DataRow row = dtResult.NewRow();
                var queryTemp = query.Where(p => p.Jbbm == val).FirstOrDefault();
                row["rowNum"] = num;
                row["Jbbh"] = queryTemp.Jbbm;
                row["Jbmc"] = queryTemp.Jbmc;
                foreach (var valTjrq in listTjrq)
                {
                    DateTime time = GetDateTime(valTjrq.ToString());
                    string rqColName = time.ToString("yyyy-MM-dd");
                    var queryTemp1 = query.Where(p => p.Jbbm == val && p.Tjrq == valTjrq).FirstOrDefault();
                    row[rqColName] = queryTemp1 == null ? " " : "<i class=\"layui-icon\" style=\"font-weight: bold;color: red;\">&#xe605;</i>  ";
                }
                dtResult.Rows.Add(row);
                num++;
            }

            return dtResult;
        }

        public dynamic GetCustomProj_Ks(string dah)
        {
            List<dynamic> listRe = new List<dynamic>();
            //1. 查询出所有的体检编号
            var listTjbh = tjdjb.GetList(p => p.Dabh == dah).Select(x => x.Tjbh).Distinct();

            //2. 查询所有体检编号下关联的科室并去重
            var queryKs = (from tjjlmxb in db.TjTjjlmxb
                           join ksb in db.TjKsdm on tjjlmxb.Ksbm equals ksb.Ksbm
                           where listTjbh.Contains(tjjlmxb.Tjbh)
                           select new
                           {
                               Ksbh = ksb.Ksbm,
                               Ksmc = ksb.Ksmc,
                               Kslx = ksb.Kslx
                           }).ToList().Distinct();

            //3. 查询所有体检编号下关联的项目并去重
            var queryZh = (from tjjlmxb in db.TjTjjlmxb
                           join xmb in db.TjXmdm on tjjlmxb.Zhbh equals xmb.Xmbh
                           where listTjbh.Contains(tjjlmxb.Tjbh) && xmb.Sfzh == "1"
                           orderby xmb.Xssx
                           select new
                           {
                               Ksbm = tjjlmxb.Ksbm,
                               Zhbh = tjjlmxb.Zhbh,
                               Zhmc = xmb.Xmmc,
                               Sfzh = xmb.Sfzh,
                               Xssx = xmb.Xssx
                           }).ToList().Distinct();

            //3. 查询所有体检编号下关联的明细项目并去重
            var queryMx = (from tjjlmxb in db.TjTjjlmxb
                           join xmb in db.TjXmdm on tjjlmxb.Xmbh equals xmb.Xmbh
                           where listTjbh.Contains(tjjlmxb.Tjbh) && xmb.Sfzh == "0"
                           orderby xmb.Xssx
                           select new
                           {
                               Ksbm = tjjlmxb.Ksbm,
                               Zhbh = tjjlmxb.Zhbh,
                               Mxbh = tjjlmxb.Xmbh,
                               Mxmc = xmb.Xmmc,
                               Sfzh = xmb.Sfzh,
                               Xssx = xmb.Xssx
                           }).ToList().Distinct();

            foreach (var val in queryKs)
            {
                dynamic dyKs = null;
                var listZhTemp = queryZh.Where(p => p.Ksbm == val.Ksbh && p.Sfzh == "1");
                List<dynamic> listZh = new List<dynamic>();
                foreach (var valZh in listZhTemp)
                {
                    dynamic dyZh = null;
                    var listMxTemp = queryMx.Where(p => p.Zhbh == valZh.Zhbh && p.Sfzh == "0").ToList();
                    dyZh = new { obj = valZh, mxList = listMxTemp };
                    listZh.Add(dyZh);
                }
                dyKs = new { obj = val, zhList = listZh };
                listRe.Add(dyKs);
            }

            return listRe;
        }

        public dynamic GetCustomCompareResultByDahXmbh(string dah, string xmbh)
        {
            //1. 查询出所有的体检编号
            var listXmbhPara = xmbh.Replace(" ", "").Split(',').ToList();

            //2. 查询所有体检编号下关联的项目并去重
            var query = (from dab in db.TjTjdagxb
                         join tjjlmxb in db.TjTjjlmxb on dab.Tjbh equals tjjlmxb.Tjbh
                         join xmb in db.TjXmdm on tjjlmxb.Xmbh equals xmb.Xmbh
                         where dab.Dabh == dah && listXmbhPara.Contains(tjjlmxb.Xmbh)
                         orderby tjjlmxb.Xssx
                         select new
                         {
                             //a.TJBH,b.XMBH,c.XMMC,ISNULL(b.jg,'')as JG,a.TJRQ,b.XSSX,b.ZHBH
                             Tjbh = dab.Tjbh,
                             Xmbh = tjjlmxb.Xmbh,
                             Xmmc = xmb.Xmmc,
                             Jg = tjjlmxb.Jg == null ? "" : tjjlmxb.Jg,
                             Tjrq = dab.Tjrq,
                             Xssx = tjjlmxb.Xssx,
                             Zhbh = tjjlmxb.Zhbh
                         }).ToList();

            //行专列
            var listTjrq = query.Select(x => x.Tjrq).Distinct();

            DataTable dt = new DataTable();
            dt.Columns.Add("rowNum");
            dt.Columns.Add("Xmbh");
            dt.Columns.Add("Xmmc");
            dt.Columns.Add("Tjbh");
            dt.Columns.Add("Tjrq");
            foreach (var val in listTjrq)
            {
                DateTime time = GetDateTime(val.ToString());
                dt.Columns.Add(time.ToString("yyyy-MM-dd"));
            }
            var listXmbh = query.Select(x => x.Xmbh).Distinct();
            int num = 1;
            foreach (var val in listXmbh)
            {
                DataRow row = dt.NewRow();
                var XmTemp = query.Where(p => p.Xmbh == val).FirstOrDefault();
                row["rowNum"] = num;
                row["Xmbh"] = XmTemp.Xmbh;
                row["Xmmc"] = XmTemp.Xmmc;
                row["Tjbh"] = XmTemp.Tjbh;
                foreach (var valRq in listTjrq)
                {
                    DateTime time = GetDateTime(valRq.ToString());
                    string rqColName = time.ToString("yyyy-MM-dd");
                    var xmTemp1 = query.Where(p => p.Xmbh == val && p.Tjrq == valRq).FirstOrDefault();
                    row[rqColName] = xmTemp1 == null ? "" : xmTemp1.Jg;
                    row["Tjrq"] = rqColName;
                }
                dt.Rows.Add(row);
                num++;
            }

            return dt;
        }

        public dynamic GetDaListByXm(string xm)
        {
            xm = xm.Trim();
            var query = (from dab in db.TjTjdab
                         join djb in db.TjTjdjb on dab.Dabh equals djb.Dabh
                         join dwb in db.TjDwdmb on djb.Dwbh equals dwb.Dwbh
                         where dab.Xm.Contains(xm)
                         select new
                         {
                             Tjbh = djb.Tjbh,
                             Xm = dab.Xm,
                             Xb = dab.Xb == 1 ? "男" : "女",
                             Csny = dab.Csny,
                             Sfzh = dab.Sfzh,
                             Lxdh = dab.Lxdh,
                             Zz = dab.Addr,
                             Dwbh = djb.Dwbh,
                             Dwmc = dwb.Mc,
                             Dabh = dab.Dabh,
                             Djr = djb.Djr,
                             Tjlb = djb.Tjlb,
                             Pyjm = dab.Pyjm,
                             Wbjm = dab.Wbjm,
                             Zdym = dab.Zdym,
                             Nl = djb.Nl,
                             Tjrq = djb.Tjrq
                         });
            return query;
        }

        public bool IsExistHistoryRecord(string tjbh, string dabh)
        {
            var query = (from dagxb in db.TjTjdagxb
                         where dagxb.Tjbh == tjbh && dagxb.Dabh == dabh
                         select new
                         {
                             Tjbh = dagxb.Tjbh
                         }).ToList();
            return query.Count > 0;
        }

        public bool AddHistoryRecord(string tjbh, string dabh)
        {
            var djObj = tjdjb.Get(p => p.Tjbh == tjbh);
            var daObj = tjDab.Get(p => p.Dabh == djObj.Dabh);
            TjTjdagxb gxObj = new TjTjdagxb()
            {
                Tjbh = djObj.Tjbh,
                Jkh = dabh,
                Dabh = djObj.Dabh,
                Tjrq = djObj.Tjrq,
                Sfzh = daObj.Sfzh,
                Jclx = djObj.Tjlb
            };
            db.TjTjdagxb.Add(gxObj);
            if (db.SaveChanges() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool DelHistoryRecord(string tjbh)
        {
            var dagxObj = db.TjTjdagxb.Where(p => p.Tjbh == tjbh).FirstOrDefault();
            if (dagxObj == null)
            {
                return false;
            }
            db.TjTjdagxb.Remove(dagxObj);
            return db.SaveChanges() > 0;
        }

        public dynamic GetHistoryCompareReport(string tjbh1, string tjbh2, string isNew)
        {
            if (isNew == "1")
            {
                using (var tran = base.BeginTrans())
                {
                    try
                    {
                        //删除TJ_HISTORY_REPORT表
                        var listHistoryReport = db.TjHistoryReport.Where(p => p.Tjbh == tjbh1);
                        foreach (var val in listHistoryReport)
                        {
                            db.TjHistoryReport.Remove(val);
                        }

                        var queryTemp1 = (
                            from mxb in db.TjTjjlmxb
                            join xmb in db.TjXmdm on mxb.Xmbh equals xmb.Xmbh
                            where mxb.Tjbh == tjbh1 && mxb.Ycbz == "1"
                            select new
                            {
                                XMBH = mxb.Xmbh,
                                XMMC = xmb.Xmmc,
                                JG = mxb.Jg,
                                JG2 = (from i in db.TjTjjlmxb
                                       where i.Xmbh == xmb.Xmbh && i.Tjbh == tjbh2
                                       select i.Jg).FirstOrDefault(),
                                XSSX = mxb.Xssx,
                                ZHBH = mxb.Zhbh,
                                YCBZ = mxb.Ycbz,
                                YCBZ2 = (from i in db.TjTjjlmxb
                                         where i.Xmbh == xmb.Xmbh && i.Tjbh == tjbh2
                                         select i.Ycbz).FirstOrDefault(),
                                YXBZ = "1"
                            }).Concat(
                            from mxb in db.TjTjjlmxb
                            join xmb in db.TjXmdm on mxb.Xmbh equals xmb.Xmbh
                            where mxb.Tjbh == tjbh2 && mxb.Ycbz == "1"
                            select new
                            {
                                XMBH = mxb.Xmbh,
                                XMMC = xmb.Xmmc,
                                JG = mxb.Jg,
                                JG2 = (from i in db.TjTjjlmxb
                                       where i.Xmbh == xmb.Xmbh && i.Tjbh == tjbh1
                                       select i.Jg).FirstOrDefault(),
                                XSSX = mxb.Xssx,
                                ZHBH = mxb.Zhbh,
                                YCBZ = mxb.Ycbz,
                                YCBZ2 = (from i in db.TjTjjlmxb
                                         where i.Xmbh == xmb.Xmbh && i.Tjbh == tjbh1
                                         select i.Ycbz).FirstOrDefault(),
                                YXBZ = "1"
                            }).ToList();
                        foreach (var val in queryTemp1)
                        {
                            //TJBH, XMBH, XMMC, JG1,JG2, XSSX, ZHBH,YCBZ1,YCBZ2,YXBZ
                            TjHistoryReport thr = new TjHistoryReport()
                            {
                                Tjbh = tjbh1,
                                Xmbh = val.XMBH,
                                Xmmc = val.XMMC,
                                Jg1 = val.JG,
                                Jg2 = val.JG2,
                                Xssx = val.XSSX,
                                Zhbh = val.ZHBH,
                                Ycbz1 = val.YCBZ,
                                Ycbz2 = val.YCBZ2,
                                Yxbz = val.YXBZ
                            };
                            db.TjHistoryReport.Add(thr);
                        }

                        db.SaveChanges();
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                    }
                }
            }

            //查询TJ_HISTORY_REPORT表，并返回
            var query = db.TjHistoryReport.Where(p => p.Tjbh == tjbh1).ToList();
            return query;

        }

        public dynamic GetNormalProjSource(string tjbh1, string tjbh2)
        {
            var query = (from mxb in db.TjTjjlmxb
                         join xmb in db.TjXmdm on mxb.Xmbh equals xmb.Xmbh
                         join ksb in db.TjKsdm on mxb.Ksbm equals ksb.Ksbm
                         where mxb.Tjbh == tjbh1 && xmb.Sfzh == "0" && mxb.Ycbz != "1" &&
                            (from mxb1 in db.TjTjjlmxb
                             where mxb1.Sfzh == "0" && mxb1.Tjbh == tjbh2
                             select mxb1.Xmbh).Contains(mxb.Xmbh)
                         orderby ksb.Ksbm, mxb.Zhbh
                         select new
                         {
                             Ksbm = ksb.Ksbm,
                             Zhbh = mxb.Zhbh,
                             Xmbh = mxb.Xmbh,
                             Xmmc = mxb.Xmmc,
                             Pyjm = xmb.Pyjm
                         }).Distinct().ToList();

            var query1 = (from mxb in db.TjTjjlmxb
                          join xmb in db.TjXmdm on mxb.Xmbh equals xmb.Xmbh
                          join ksb in db.TjKsdm on mxb.Ksbm equals ksb.Ksbm
                          where xmb.Sfzh == "0" && mxb.Tjbh == tjbh1 &&
                            (from mxb1 in db.TjTjjlmxb
                             where mxb1.Sfzh == "0" && mxb1.Tjbh == tjbh2
                             select mxb1.Xmbh).Contains(mxb.Xmbh)
                            && mxb.Ycbz != "1" &&
                            (from thp in db.TjHistoryReport
                             where thp.Tjbh == tjbh1 && (thp.Ycbz1 == "0" || thp.Ycbz1 == null || thp.Ycbz2 == "0" || thp.Ycbz2 == null)
                             select thp.Xmbh).Contains(mxb.Xmbh)
                          orderby ksb.Ksbm, mxb.Zhbh
                          select new
                          {
                              Ksbm = ksb.Ksbm,
                              Zhbh = mxb.Zhbh,
                              Xmbh = mxb.Xmbh,
                              Xmmc = mxb.Xmmc,
                              Pyjm = xmb.Pyjm
                          }).Distinct().ToList();

            //获取已经选中的项目
            var listXm = query1.Select(p => p.Xmbh).ToList();
            //source中过滤选中的项目
            var queryResultSource = query.Where(p => !listXm.Contains(p.Xmbh)).ToList();

            return new
            {
                retCode = "0",
                SourceData = queryResultSource,
                DiscData = query1
            };
        }

        public bool GeneralNormalProjData(string tjbh1, string tjbh2, string xmbh)
        {
            bool bol = true;
            var xmbhList = xmbh.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);

            using (var tran = base.BeginTrans())
            {
                try
                {
                    //1. 删除TJ_HISTORY_REPORT表的正常数据
                    var listDelHistory = db.TjHistoryReport.Where(p => p.Tjbh == tjbh1 && (p.Ycbz1 != "1" || p.Ycbz2 != "1")).ToList();
                    foreach (var val in listDelHistory)
                    {
                        db.TjHistoryReport.Remove(val);
                    }

                    //2. 重新生成
                    var query = (from mxb in db.TjTjjlmxb
                                 join xmb in db.TjXmdm on mxb.Xmbh equals xmb.Xmbh
                                 where mxb.Tjbh == tjbh1 && xmbhList.Contains(mxb.Xmbh)
                                 select new
                                 {
                                     Tjbh = tjbh1,
                                     Xmbh = mxb.Xmbh,
                                     Xmmc = xmb.Xmmc,
                                     Jg1 = mxb.Jg ?? "",
                                     Jg2 = (from mxb1 in db.TjTjjlmxb
                                            where mxb1.Tjbh == tjbh2 && mxb1.Xmbh == mxb.Xmbh
                                            select mxb1.Jg).FirstOrDefault(),
                                     Xssx = mxb.Xssx,
                                     Zhbh = mxb.Zhbh,
                                     Ycbz1 = mxb.Ycbz,
                                     Ycbz2 = (from mxb2 in db.TjTjjlmxb
                                              where mxb2.Tjbh == tjbh2 && mxb2.Xmbh == mxb.Xmbh
                                              select mxb2.Ycbz).FirstOrDefault(),
                                     Yxbz = "1"
                                 }).ToList();
                    foreach (var val in query)
                    {
                        TjHistoryReport thp = new TjHistoryReport()
                        {
                            Tjbh = val.Tjbh,
                            Xmbh = val.Xmbh,
                            Xmmc = val.Xmmc,
                            Jg1 = val.Jg1,
                            Jg2 = val.Jg2,
                            Xssx = val.Xssx,
                            Zhbh = val.Zhbh,
                            Ycbz1 = val.Ycbz1,
                            Ycbz2 = val.Ycbz2,
                            Yxbz = val.Yxbz
                        };
                        db.TjHistoryReport.Add(thp);
                    }

                    db.SaveChanges();
                    tran.Commit();
                }
                catch
                {
                    bol = false;
                    tran.Rollback();
                }
            }
            return bol;
        }

        #endregion

        #region 复查相关函数

        public dynamic GetUncheckedData(string tjbh)
        {
            var queryUnchecked = (from mxb in db.TjTjjlmxb
                                  join xmb in db.TjXmdm on mxb.Zhbh equals xmb.Xmbh
                                  join sub1 in db.TjFjsqb on new { mxb.Tjbh, mxb.Xmbh } equals new { sub1.Tjbh, sub1.Xmbh } into temp1
                                  from fjsqb in temp1.DefaultIfEmpty()
                                  where mxb.Tjbh == tjbh && mxb.Sfzh == "1" && fjsqb.Xmbh == null
                                  select new
                                  {
                                      Zhbh = mxb.Zhbh,
                                      Zhmc = xmb.Xmmc,
                                      Sqys = ""
                                  });

            return queryUnchecked;
        }

        public dynamic GetCheckedData(string tjbh)
        {
            var queryChecked = (from fjb in db.TjFjsqb
                                where fjb.Tjbh == tjbh
                                select new
                                {
                                    Zhbh = fjb.Xmbh,
                                    Zhmc = fjb.Xmmc,
                                    Sqys = fjb.Sqys
                                });

            return queryChecked;
        }

        public bool AddFjsq(string tjbh, string sqys, string xmbh)
        {
            bool bol = true;
            var xmbhList = xmbh.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
            using (var tran = BeginTrans())
            {
                try
                {
                    //获取之前的老数据
                    var fjsqListOld = db.TjFjsqb.Where(p => p.Tjbh == tjbh && p.Fjbz == "0").Select(x => x.Xmbh).ToList();

                    //获取id
                    decimal id = 1;
                    if (db.TjFjsqb.Count() != 0)
                    {
                        id = db.TjFjsqb.Max(x => x.Id) + 1;
                    }

                    //查询需要删除的数据
                    var xmbhListDel = fjsqListOld.Except(xmbhList).ToList();
                    foreach (var val in xmbhListDel)
                    {
                        var sqbDel = db.TjFjsqb.Where(p => p.Tjbh == tjbh && p.Xmbh == val && p.Fjbz == "0").FirstOrDefault();
                        db.TjFjsqb.Remove(sqbDel);
                    }

                    //需要插入的数据，直接插入
                    foreach (var val in xmbhList)
                    {
                        if (fjsqListOld.Contains(val))
                        {
                            continue;
                        }
                        TjFjsqb sqb = new TjFjsqb()
                        {
                            Id = id++,
                            Tjbh = tjbh,
                            Xmbh = val,
                            Xmmc = db.TjXmdm.Where(p => p.Xmbh == val).FirstOrDefault().Xmmc,
                            Sqys = sqys,
                            Sqrq = DateTime.Now,
                            Fjbz = "0",
                            Flag = "0",
                            Yqdm = " ",
                            Xmbh2 = val
                        };
                        db.TjFjsqb.Add(sqb);
                    }

                    var djb2 = db.TjTjdjb2.Where(p => p.Tjbh == tjbh).FirstOrDefault();
                    djb2.Tjjl = 2;
                    db.TjTjdjb2.Update(djb2);

                    db.SaveChanges();
                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    bol = false;
                }
            }
            return bol;
        }

        public dynamic GetReviewProj(string tjbh)
        {
            var djObj = db.TjTjdjb.Where(p => p.Tjbh == tjbh).FirstOrDefault();

            string dabh = djObj.Dabh;

            var query = (from djb in db.TjTjdjb
                         join fjb in db.TjFjsqb on djb.Tjbh equals fjb.Tjbh
                         join xmb in db.TjXmdm on fjb.Xmbh equals xmb.Xmbh
                         join ksb in db.TjKsdm on xmb.Ksbm equals ksb.Ksbm
                         join djb2 in db.TjTjdjb2 on djb.Tjbh equals djb2.Tjbh
                         where djb.Dabh == dabh && fjb.Fjbz == "0" && djb2.Fjbz == "0"
                         select new
                         {
                             Tjbh = djb.Tjbh,
                             Lx = "自选",
                             Xmbh = fjb.Xmbh,
                             Xmmc = fjb.Xmmc,
                             Jg = xmb.Dj,
                             Ksbm = ksb.Ksbm,
                             Ksmc = ksb.Ksmc,
                             Tcbh = ""
                         }).Distinct();
            var obj = new List<dynamic>();
            var xmbhDist = query.Select(x => x.Xmbh).ToList();
            xmbhDist = xmbhDist.Distinct().ToList();
            foreach (var val in xmbhDist)
            {
                var query1 = query.Where(p => p.Xmbh == val);
                obj.Add(query1.FirstOrDefault());
            }
            return obj;
        }
        #endregion

        #region 私有方法
        private DateTime GetDateTime(string strLongTime)
        {
            DateTime dt;
            if (strLongTime.Contains(' ') || strLongTime.Contains("/") || strLongTime.Contains("-") || strLongTime.Contains(":"))
            {
                dt = DateTime.Parse(strLongTime);
            }
            else
            {
                Int64 begtime = Convert.ToInt64(strLongTime) * 10000000;//100毫微秒为单位,textBox1.text需要转化的int日期
                DateTime dt_1970 = new DateTime(1970, 1, 1, 8, 0, 0);
                long tricks_1970 = dt_1970.Ticks;//1970年1月1日刻度
                long time_tricks = tricks_1970 + begtime;//日志日期刻度
                dt = new DateTime(time_tricks);//转化为DateTim
            }
            return dt;
        }

        /// <summary>
        /// 处理回车换行符
        /// </summary>
        /// <param name="jynr"></param>
        /// <param name="isClean"></param>
        /// <returns></returns>
        private string CleanString(string jynr, bool isClean = false)
        {
            if (isClean)
            {
                if (!string.IsNullOrEmpty(jynr))
                {
                    if (jynr.EndsWith("\r\n"))
                    {
                        jynr = jynr.Substring(0, jynr.LastIndexOf("\r\n"));
                        jynr = CleanString(jynr, true);
                    }
                    else if (jynr.EndsWith("\n"))
                    {
                        jynr = jynr.Substring(0, jynr.LastIndexOf("\n"));
                        jynr = CleanString(jynr, true);
                    }
                    else if (jynr.EndsWith("\r"))
                    {
                        jynr = jynr.Substring(0, jynr.LastIndexOf("\r"));
                        jynr = CleanString(jynr, true);
                    }
                }
            }
            else
            {
                if (!jynr.EndsWith("\r\n") && jynr.EndsWith("\r"))
                {
                    jynr += "\n\r\n";
                }
                else if (!jynr.EndsWith("\r\n") && jynr.EndsWith("\n"))
                {
                    jynr += "\r\r\n";
                }
                else if (!jynr.EndsWith("\r\n"))
                {
                    jynr += "\r\n\r\n";
                }
                else
                {
                    jynr += "\r\n";
                }
            }
            return jynr;
        }
        #endregion
    }
}
