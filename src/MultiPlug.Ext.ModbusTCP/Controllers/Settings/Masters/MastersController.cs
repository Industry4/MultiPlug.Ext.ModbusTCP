using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Masters
{
    [Route("masters")]
    public class MastersController : SettingsApp
    {
        public Response Get()
        {
            return new Response
            {
                Model = new Models.Settings.MastersModel
                {
                    MastersCount = Core.Instance.Masters.Length.ToString(),
                    Masters = Core.Instance.Masters,
                },
                Template = Templates.SettingsMasters
            };
        }
    }
}