using System;
using System.Collections.Generic;
using System.Text;

namespace ArtesJhomar_Ex.Models
{
    public class Variedad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Color { get; set; }
        public double LongitudMinCm { get; set; }
        public double LongitudMaxCm { get; set; }
    }
}
