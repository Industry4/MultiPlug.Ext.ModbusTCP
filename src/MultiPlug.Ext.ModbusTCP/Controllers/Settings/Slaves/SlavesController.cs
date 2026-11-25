using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves
{
    [Route("slaves")]
    public class SlavesController : SettingsApp
    {
        public Response Get()
        {
            return new Response
            {
                Model = new Models.Settings.SlavesModel
                {
                    SlavesCount = Core.Instance.Slaves.Length.ToString(),
                    Slaves = Core.Instance.Slaves,
                },
                Template = Templates.SettingsSlaves,
                HeadMarkUp = Templates.SettingsCss
            };
        }
    }
}