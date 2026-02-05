using System.Collections.Generic;
using FrutasyProstres.src.core.Entities;

namespace FrutasyProstres.src.Application
{
    public class ConsultarPostresDeEcuador : IPostresdDeEcuador
    {
        public List<Postre> Ejecutar()
        {
            return new List<Postre>
            {
                new Postre
                {
                    Nombre = "Espumilla",
                    Descripcion = "Postre tradicional ecuatoriano de merengue y pulpa de fruta.",
                    Calorias = 200,
                    Precio = 1.50m,
                    PaisDeOrigen = "Ecuador",
                    Frutas = new List<Fruta> { new Fruta { Nombre = "Guayaba", Tipo = "Fruta tropical", PaisDeOrigen = "Ecuador", Sabor = "Dulce", Color = "Rosada" } }
                },
                new Postre
                {
                    Nombre = "Dulce de Higos con Queso",
                    Descripcion = "Higos cocidos en almíbar, servidos con queso fresco.",
                    Calorias = 300,
                    Precio = 2.00m,
                    PaisDeOrigen = "Ecuador",
                    Frutas = new List<Fruta> { new Fruta { Nombre = "Higo", Tipo = "Fruta de árbol", PaisDeOrigen = "Ecuador", Sabor = "Dulce", Color = "Morado" } }
                },
                new Postre
                {
                    Nombre = "Tres Leches",
                    Descripcion = "Bizcocho empapado en tres tipos de leche (entera, evaporada, condensada).",
                    Calorias = 400,
                    Precio = 3.50m,
                    PaisDeOrigen = "Ecuador",
                    Frutas = new List<Fruta> { new Fruta { Nombre = "Fresa", Tipo = "Baya", PaisDeOrigen = "Ecuador", Sabor = "Dulce", Color = "Roja" } }
                },
                new Postre
                {
                    Nombre = "Morocho de Leche",
                    Descripcion = "Bebida espesa a base de morocho (maíz), leche, canela y pasas.",
                    Calorias = 250,
                    Precio = 1.00m,
                    PaisDeOrigen = "Ecuador",
                    Frutas = new List<Fruta> { new Fruta { Nombre = "Pasa", Tipo = "Fruta deshidratada", PaisDeOrigen = "Ecuador", Sabor = "Dulce", Color = "Marrón" } }
                },
                new Postre
                {
                    Nombre = "Torta de Plátano",
                    Descripcion = "Pastel húmedo hecho con plátanos maduros.",
                    Calorias = 320,
                    Precio = 2.80m,
                    PaisDeOrigen = "Ecuador",
                    Frutas = new List<Fruta> { new Fruta { Nombre = "Plátano", Tipo = "Baya", PaisDeOrigen = "Ecuador", Sabor = "Dulce", Color = "Amarillo" } }
                }
            };
        }
    }
}