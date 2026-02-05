using System.Collections.Generic;

namespace FrutasyProstres.src.core.Entities
{
    public class Postre
    {
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public required int Calorias { get; set; }
        public required decimal Precio { get; set; }
        public required string PaisDeOrigen { get; set; }
        public List<Fruta> Frutas { get; set; } = new List<Fruta>();
    }
}