using System.Collections.Generic;
using FrutasyProstres.src.core.Entities;

namespace FrutasyProstres.src.Application
{
    public class ConsultarFrutasDeNoruega : IFrutasDeNoruega
    {
        public List<Fruta> Ejecutar()
        {
            return new List<Fruta>
            {
                new Fruta { Nombre = "Fresa", Tipo = "Baya", PaisDeOrigen = "Noruega", Sabor = "Dulce", Color = "Roja" },
                new Fruta { Nombre = "Frambuesa", Tipo = "Baya", PaisDeOrigen = "Noruega", Sabor = "Dulce-ácido", Color = "Roja" },
                new Fruta { Nombre = "Arándano", Tipo = "Baya", PaisDeOrigen = "Noruega", Sabor = "Ácido", Color = "Azul" },
                new Fruta { Nombre = "Mora", Tipo = "Baya", PaisDeOrigen = "Noruega", Sabor = "Dulce-ácido", Color = "Negra" },
                new Fruta { Nombre = "Grosella Roja", Tipo = "Baya", PaisDeOrigen = "Noruega", Sabor = "Ácido", Color = "Roja" },
                new Fruta { Nombre = "Manzana", Tipo = "Fruta de árbol", PaisDeOrigen = "Noruega", Sabor = "Variado", Color = "Verde/Roja" },
                new Fruta { Nombre = "Pera", Tipo = "Fruta de árbol", PaisDeOrigen = "Noruega", Sabor = "Dulce", Color = "Verde" },
                new Fruta { Nombre = "Ciruela", Tipo = "Fruta de hueso", PaisDeOrigen = "Noruega", Sabor = "Dulce", Color = "Morada" }
            };
        }
    }
}