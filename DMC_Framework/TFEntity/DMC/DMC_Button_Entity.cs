using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    [Serializable]
    public class DMC_Button_Entity
    {
        public string buttonId { get; set; }
        public string buttonText {  get; set; }
        public string buttonClickEvent { get; set; }
    }
}
