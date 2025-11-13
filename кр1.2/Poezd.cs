using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Mpicw
{
    public class Poezd
    {
        public int Id { get; set; }
        public int NomerPoezda { get; set; }
        public string? TipPoezda { get; set; }
        public int ColichestvoVagonov { get; set; }
        public List<Raspisanie> Raspisaniya { get; set; } = new List<Raspisanie>();
    }
}
