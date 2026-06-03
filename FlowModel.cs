using System.Collections.Generic;

namespace Model
{
    public class FlowModel
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Author { get; set; } = "";

        public List<Episode> Episodes { get; set; } = new List<Episode>();
    }
}
