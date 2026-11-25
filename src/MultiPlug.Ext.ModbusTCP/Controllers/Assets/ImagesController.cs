using System.Drawing;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Properties;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Assets
{
    [Route("images/*")]
    public class ImagesController : AssetsEndpoint
    {
        public Response Get(string theName)
        {
            if (string.Equals(theName, "modbus.png"))
            {
                ImageConverter converter = new ImageConverter();
                return new Response { RawBytes = (byte[])converter.ConvertTo(Resources.modbus_png, typeof(byte[])), MediaType = "image/png" };
            }
            else
            {
                return new Response { StatusCode = System.Net.HttpStatusCode.NotFound };
            }
        }
    }
}