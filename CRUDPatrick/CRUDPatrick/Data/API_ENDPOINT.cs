using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDPatrick.Data
{
    class API_ENDPOINT
    {
        //Api endpoint
        private static string apiEnd = "/api";

        //Api/Name endpoint
        public static string Names = apiEnd + "/names";

        //Api/Address endpoint
        public static string Address = apiEnd + "/address";
    }
}
