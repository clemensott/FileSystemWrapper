using FileSystemCommon;
using FileSystemCommon.Api.Models.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace FileSystemWeb.Controllers
{
    [Route("api/[controller]")]
    public class ConfigController : ControllerBase
    {
        [HttpGet]
        public ActionResult<Config> GetIsAuthorized()
        {
            return PathUtils.DefaultConfig;
        }
    }
}
