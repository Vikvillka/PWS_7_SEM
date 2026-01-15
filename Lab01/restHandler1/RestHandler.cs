using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace restHandler1
{
    public class RestHandler : IHttpHandler, IRequiresSessionState
    {
        private static int _result = 0;
        private static readonly object _resultLock = new object();

        private const string StackKey = "STACK";

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            if (context.Session[StackKey] == null)
                context.Session[StackKey] = new Stack<int>();

            var stack = (Stack<int>)context.Session[StackKey];

            lock (_resultLock)
            {
                switch (context.Request.HttpMethod)
                {
                    case "GET":
                        break;

                    case "POST":
                        if (int.TryParse(context.Request["RESULT"], out int newResult))
                        {
                            _result = newResult; 
                        }
                        else
                        {
                            context.Response.StatusCode = 400;
                            context.Response.Write("Invalid RESULT parameter");
                            return;
                        }
                        break;

                    case "PUT":
                        if (int.TryParse(context.Request["ADD"], out int addValue))
                        {
                            stack.Push(addValue); 
                        }
                        else
                        {
                            context.Response.StatusCode = 400;
                            context.Response.Write("Invalid ADD parameter");
                            return;
                        }
                        break;

                    case "DELETE":
                        if (stack.Count > 0)
                        {
                            stack.Pop(); 
                        }
                        break;
                }

                int top = stack.Count > 0 ? stack.Peek() : 0;
                int computed = _result + top;

                var serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(new { RESULT = computed });
                context.Response.Write(json);
            }
        }

        public bool IsReusable => false;
    }
}
