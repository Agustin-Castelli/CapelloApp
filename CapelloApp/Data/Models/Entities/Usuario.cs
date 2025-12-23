using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapelloApp.Data.Models.Entities
{
    public class Usuario
    {
        public string Codusr { get; set; } = string.Empty;
        public string? Nomusr { get; set; }
        public string? Admusr { get; set; }
        public string? Pwdusr { get; set; }
        public DateTime? Vtopwdusr { get; set; }
        public bool? Inactivo { get; set; }
        public string Codgrp { get; set; } = string.Empty;
        public short? Diapwdusr { get; set; }
        public short? Avipwdusr { get; set; }
        public short? Diaavipwdusr { get; set; }
        public string? Puerepultpwd { get; set; }
        public short? Canintblo { get; set; }
        public string? MaiUsr { get; set; }
    }
}
