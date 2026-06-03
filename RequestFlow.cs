using System;
using Model;

namespace BL
{
    public class RequestFlow
    {
        private Action<FlowModel> success;
        private Action fail;

        public string url;
        public RequestFlow(string url) : base()
        {
            this.url = url;
        }

        public void successful(Action<FlowModel> action)
        {
            this.success = action;
        }
        public void InvokeSuccess(FlowModel res)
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
