using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using Model;

namespace BL
{
    public class Handler
    {
        private SQL sql = new SQL(
            "localhost",
            "podd",
            "root",
            @"8JvipO97uf!4F9ZhzHb4&1bCsMMvwRzvF&E2YcX!n$*CoH92KT"
        );
        
        private PoddFlow poddflow = new PoddFlow();

        public bool allWorking()
        {
            bool works = true;

            IConnectivity[] cons = { sql, poddflow };
            foreach(IConnectivity con in cons)
            {
                if(!con.canConnect())
                {
                    works = false;
                }
            }
            return works;
        }

        public async void SendRequest(RequestSQLResult sqlReq)
        {
            List<List<string>> res = await sql.QueryResult(sqlReq.query);

            if (res != null)
            {
                sqlReq.InvokeSuccess(res);
            }
            else
            {
                sqlReq.InvokeFailure();
            }
        }

        public async void SendRequest(RequestSQLVoid sqlReq)
        {
            List<bool> successes = new List<bool>();
            foreach (string query in sqlReq.query)
            {
                bool res = await sql.QueryVoid(query);
                successes.Add(res);
            }

            IEnumerable<bool> passed = from pass in successes
                                       where pass
                                       select pass;

            if (passed.Count() == successes.Count)
            {
                sqlReq.InvokeSuccess();
            }
            else
            {
                sqlReq.InvokeFailure();
            }
        }

        public async void SendRequest(RequestFlow flowreq)
        {
            FlowModel flowmodel = await poddflow.getFlow(flowreq.url);

            if (flowmodel != null)
            {
                flowreq.InvokeSuccess(flowmodel);
            }
            else
            {
                flowreq.InvokeFailure();
            }
        }
    }
}
