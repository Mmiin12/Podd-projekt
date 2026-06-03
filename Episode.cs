using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Episode
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime PublicationDate { get; set; } = new DateTime();
    }
}
