using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Vet.Models
{
    public class Mama
    {
        public int Id { get; set; }
        public string Marka { get; set; } 
        public string HayvanTürü { get; set; } 
        public string YaşAralığı { get; set; } 
        public decimal Fiyat { get; set; } 
    }
}