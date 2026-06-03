using System;

namespace BL
{
    public class RequestSQLVoid
    {
        private Action success, fail;

        public string[] query;
        public RequestSQLVoid(params string[] query) : base()
        {
            this.query = query;
        }

        public void successful(Action action)
        {
            this.success = action;
        }
        public void InvokeSuccess()
        {
            success?.Invoke();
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
