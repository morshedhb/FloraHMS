using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity
{
    [Serializable]
    public class FB_SessionEntity
    {
        public string SES_KEY { get; set; }
        public string SES_VALUE { get; set; }
        public DateTime START_TIME { get; set; }
        public DateTime EXPIRE_TIME { get; set; }
        public string APP_ID { get; set; }

    }
}
