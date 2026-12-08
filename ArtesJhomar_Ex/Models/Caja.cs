using System;
using System.Collections.Generic;
using System.Text;

namespace ArtesJhomar_Ex.Models
{
    public class Caja
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public string TipoCaja { get; set; }
        public string CodigoEtiqueta { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaCierre { get; set; }
    }
}
