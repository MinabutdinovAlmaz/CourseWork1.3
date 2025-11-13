using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mpicw
{
    public class Raspisanie
    {
        public int Id { get; set; }
        public int? PoezdId { get; set; }
        public Poezd? Poezd { get; set; }
        public int? StanciaId { get; set; }
        public Stancia? Stancia { get; set; }
        public int Stoyanka { get; set; }
        public int VremiaVPuti { get; set; }
    }
}