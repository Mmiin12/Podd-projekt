using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class RequestSQLResult
    {
        private Action<List<List<string>>> success;
        private Action fail;

        public string query;
        public RequestSQLResult(string query) : base ()
        {
            this.query = query;
        }

        public void successful(Action<List<List<string>>> action)
        {
            this.success = action;
        }
        public void InvokeSuccess(List<List<string>> res)
        {
            success?.Invoke(res);
        }
        public void failed(Action action)
        {
            this.fail = action;
        }
        public void InvokeFailure()
        {
            fail?.Invoke();
        }
    }
}
