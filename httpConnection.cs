using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Utils
{
    public abstract class httpConnection
    {
        public enum HTTP_Request_Type { GET, POST, PUT, DELETE };

        protected HttpClient client;
        protected HttpResponseMessage msg;
        protected string baseURL, BearerKey;
        protected int retrTimes;
        protected ConnectionResultStore lastConnData;
        protected bool isAuth;
        public httpConnection(string url)
        {
            client = new HttpClient();

            baseURL = url;
            BearerKey = null;
            lastConnData = new ConnectionResultStore();
            isAuth = false;

            retrTimes = 10;
        }
        public abstract bool AuthConnection();
        public bool Authenticate() { if (isAuth) return true; else return (isAuth = AuthConnection()); }
        protected void AddBearerTokenToHeader(HttpClient client)
        {
            string AuthorizationMethod = "Bearer";

            string AuthorizationString = AuthorizationMethod.Trim() + " " + BearerKey;

            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("Authorization", AuthorizationString);
        }
        protected void AddApiKeyToHeader(HttpClient client, string apikey)
        {
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add
                        (new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add
                ("Apikey", apikey);
        }
        protected void AddAuthRequestHeader(HttpClient client, string APIUsername, string APIPassword)
        {
            string AuthorizationMethod = "Basic";
            string AuthorizationString = AuthorizationMethod.Trim() + " "
                                + Convert.ToBase64String(
                                    Encoding.UTF8.GetBytes(APIUsername
                                + ":" + APIPassword));
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add
                        (new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add
                ("Authorization", AuthorizationString);
        }

        public HttpStatusCode httpPost(string method, string jsonPayload, ref string retPayload)
        {

            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            msg = client.PostAsync(baseURL + "baseapi?Method=" + method, content).Result;

            retPayload = msg.Content.ReadAsStringAsync().Result;

            return msg.StatusCode;
        
        }
        public bool callMethodAPI<responseType>(string servicePath, out responseType responseObj, HTTP_Request_Type reqType)
        {
            string responseStr = String.Empty;
            return callMethodAPI<string, responseType>(servicePath, String.Empty, out responseObj, out responseStr, reqType);
        }
        public bool callMethodAPI<requestType>(string servicePath, requestType payloadObj, out string responseStr, HTTP_Request_Type reqType)
        {
            string responseObj = String.Empty;
            return callMethodAPI<requestType, string>(servicePath, payloadObj, out responseObj, out responseStr, reqType);
        }
        public bool callMethodAPI<requestType, responseType>(string servicePath, requestType payloadObj, out responseType responseObj, HTTP_Request_Type reqType)
        {
            string responseStr = string.Empty;
            return callMethodAPI<string, responseType>(servicePath, String.Empty, out responseObj, out responseStr, reqType);
        }
        private bool callMethodAPI<requestType, responseType>(string servicePath, requestType payloadObj, out responseType responseObj, out string responseStr, HTTP_Request_Type httpReqType)
        {
            lastConnData.clearValues();
            lastConnData.url = baseURL + servicePath;

            responseObj = default(responseType);
            responseStr = String.Empty;

            string jsonPayloadStr;

            if (typeof(requestType) == typeof(string))
                // simple type specified in requestType - there is no request object for the call
                jsonPayloadStr = "";
            else
                // serialize the payload object
                try
                {
                    jsonPayloadStr = lastConnData.requestPayload = JsonConvert.SerializeObject(payloadObj);
                }
                catch (JsonException e)
                {
                    // the payload could not be serialized
                    Logger.log($"ERROR: UNABLE TO SERIALIZE THE REQUEST OBJECT - { e.Message }");
                    Logger.log($"Request wrapper object was [{ typeof(requestType) }] / Endpoint to be called was [{ baseURL + servicePath }]");

                    lastConnData.couldBeSerialized = false;

                    return false;
                }

            // prepare the json payload post content
            var content = new StringContent(jsonPayloadStr, Encoding.UTF8, "application/json");

            try
            {
                // http post to the api url
                switch (httpReqType)
                {
                    case HTTP_Request_Type.GET:
                        msg = client.GetAsync(baseURL + servicePath).Result;
                        break;
                    case HTTP_Request_Type.POST:
                        msg = client.PostAsync(baseURL + servicePath, content).Result;
                        break;
                    case HTTP_Request_Type.PUT:
                        msg = client.PutAsync(baseURL + servicePath, content).Result;
                        break;
                    case HTTP_Request_Type.DELETE:
                        msg = client.DeleteAsync(baseURL + servicePath).Result;
                        break;
                }
            }
            catch (Exception e)
            {
                // an error ocurred while trying to send the http request
                Logger.log($"ERROR: UNABLE TO ESTABLISH AN HTTP CONNECTION - { e.Message }");
                Logger.log($"Call to endpoint [{ baseURL + servicePath }] was aborted");

                lastConnData.couldEstablishConnection = false;

                return false;
            }

            // read the http response body and unescape it
            responseStr = msg.Content.ReadAsStringAsync().Result;

            lastConnData.resultBody = responseStr;
            lastConnData.httpResultCode = (int)msg.StatusCode;
            lastConnData.httpResultStr = Enum.GetName(typeof(HttpStatusCode), msg.StatusCode);

            if (!msg.IsSuccessStatusCode)
            {
                // http post failed - response not 200 OK
                Logger.log($"ERROR: UNEXPECTED HTTP RESPONSE - API call to endpoint [{ baseURL + servicePath }] returned { (int)msg.StatusCode } { msg.StatusCode.ToString() }");
                Logger.log($"REQUEST payload: --> { jsonPayloadStr } <--");
                Logger.log($"RESPONSE body: --> { responseStr } <--");

                return false;
            }

            // remove quotes from beginning and end, if applicable
            string json = responseStr;

            // start json schema validation
            //JSchemaGenerator generator = new JSchemaGenerator();
            //JSchema schema = generator.Generate(typeof(responseType));

            //JObject jsonContent = JObject.Parse(json);

            //IList<string> messages;
            //bool valid = jsonContent.IsValid(schema, out messages);
            // end json schema validation

            //if (!valid) return false; // the returned json does not match the schema for the expected response object

            if (typeof(responseType) == typeof(string))
                // simple type specified in responseType - DO NOT DESERIALIZE THE RESPONSE
                responseObj = default(responseType);
            else
                // deserialize the json response from the api call
                try
                {
                    //responseObj = JsonConvert.DeserializeObject<responseType>(json);
                    responseObj = JsonConvert.DeserializeObject<responseType>(json, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }); // as suggested by Natalio
                }
                catch (JsonException e)
                {
                    // object deserialization went kaput
                    Logger.log($"ERROR: UNABLE TO DESERIALIZE THE RESPONSE OBJECT - { e.Message }");
                    Logger.log($"Response wrapper object was [{ typeof(responseType) }] / Endpoint called was [{ baseURL + servicePath }]");
                    Logger.log($"RESPONSE body: --> { json } <--");

                    lastConnData.couldBeDeserialized = false;

                    return false;
                }

            // everything went ok, return true
            return true;
        }
        public ConnectionResultStore getRequestDetails() { return lastConnData; }
    }

    public class ConnectionResultStore
    {
        public string requestPayload { get; internal set; }
        public string url { get; internal set; }
        public string resultBody { get; internal set; }
        public string httpResultStr { get; internal set; }
        public int httpResultCode { get; internal set; }
        public bool couldBeDeserialized { get; internal set; }
        public bool couldBeSerialized { get; internal set; }
        public bool couldEstablishConnection { get; internal set; }
        public ConnectionResultStore() { clearValues(); }
        internal void clearValues()
        {
            requestPayload = url = resultBody = httpResultStr = null;
            httpResultCode = 0;
            couldBeDeserialized = couldBeSerialized = couldEstablishConnection = true;
        }
    }

}
