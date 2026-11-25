using System.Text;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Properties;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Assets
{
    [Route("css/*")]
    public class CSSController : AssetsEndpoint
    {
        public Response Get(string theName)
        {
            string Result = string.Empty;

            if (string.IsNullOrEmpty(theName) == false)
            {
                switch (theName)
                {
                    case "modbus.css":
                        Result = Resources.modbus_css;
                        break;

                    default:
                        break;
                }
            }

            if (string.IsNullOrEmpty(Result))
            {
                return new Response { StatusCode = System.Net.HttpStatusCode.NotFound };
            }
            else
            {
                return new Response { MediaType = "text/css", RawBytes = Encoding.ASCII.GetBytes(Result) };
            }
        }
    }
}
