using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IHandler
    {
        bool allWorking();
        void SendRequest(RequestSQLResult sqlReq);
        void SendRequest(RequestSQLVoid sqlReq);
        void SendRequest(RequestFlow flowreq);
    }
}
