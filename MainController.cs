using IProvider;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace WebApp.Controllers
{
    public class MainController : ApiController
    {
        public IDiagnoseProvider dp { get; set; }

        /// <summary>
        /// 自动小结
        /// </summary>
        /// <param name="tjbh">体检编号</param>
        /// <param name="ksbh">科室编号</param>
        /// <param name="zhbh">组合编号</param>
        /// <returns> "succeed" : "failed"</returns>
        [AllowAnonymous]
        [System.Web.Mvc.ValidateInput(false)]
        [Route("api/main/autoCalcul")]
        [HttpGet]
        public string autoCalcul(string tjbh, string ksbh, string zhbh)
        {
            return dp.autoCalcul(tjbh, ksbh, zhbh) ? "succeed" : "failed";
        }

        /// <summary>
        /// 删除小结
        /// </summary>
        /// <param name="tjbh">体检编号</param>
        /// <param name="ksbh">科室编号</param>
        /// <param name="zhbh">组合编号</param>
        /// <returns> "succeed" : "failed"</returns>
        [AllowAnonymous]
        [System.Web.Mvc.ValidateInput(false)]
        [Route("api/main/deleteResult")]
        [HttpGet]
        public string removeCalcul(string tjbh, string ksbh, string zhbh)
        {
            return dp.removeCalcul(tjbh, ksbh, zhbh) ? "succeed" : "failed";
        }
    }
}