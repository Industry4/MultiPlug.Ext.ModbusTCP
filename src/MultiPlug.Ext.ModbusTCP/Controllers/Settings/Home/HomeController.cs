using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Home
{
    [Route("")]
    public class HomeController : SettingsApp
    {
        public Response Get()
        {
            return new Response
            {
                Model = new Models.Settings.HomeModel
                {
                    MasterCount = Core.Instance.Masters.Length.ToString(),
                    SlaveCount = Core.Instance.Slaves.Length.ToString()
                },
                Template = Templates.SettingsHome
            };
        }
    }
}
