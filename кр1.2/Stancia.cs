using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Mpicw
{
    public class Stancia
    {
        public int Id { get; set; }
        public int PloshyadStancii { get; set; }
        public string? NazvanieStancii { get; set; }
        public string? FormaStancii { get; set; }
        public List<Raspisanie> Raspisaniya { get; set; } = new List<Raspisanie>();
    }
}
