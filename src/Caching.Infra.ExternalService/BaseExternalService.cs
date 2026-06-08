using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Text;

namespace Caching.Infra.ExternalService
{
    public class BaseExternalService
    {
        protected static StringContent CreateStringContent<T>(T data)
        {
            var serializerSettings = new JsonSerializerSettings();
            serializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();

            var json = JsonConvert.SerializeObject(data, serializerSettings);

            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        protected static bool IsClientError(HttpResponseMessage httpResponseMessage)
        {
            var value = (int)httpResponseMessage.StatusCode;
            return value is >= 400 and < 500;
        }

        protected static async Task<T> DeserializeResult<T>(HttpResponseMessage response)
        {
            var responseString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(responseString);
        }
    }
}