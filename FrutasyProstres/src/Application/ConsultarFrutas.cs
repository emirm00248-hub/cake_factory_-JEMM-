using System;
using System.Linq;
using System.Collections.Generic;
using FrutasyProstres.src.core.Entities;

namespace FrutasyProstres.src.Application
{
    public class ConsultarFrutas : IConsultarFrutas
    {
        private static readonly List<Fruta> _allFrutas = new List<Fruta>
        {
            new Fruta { Nombre = "Manzana", Tipo = "Fruta de árbol", PaisDeOrigen = "Kazajistán", Sabor = "Dulce", Color = "Roja" },
            new Fruta { Nombre = "Plátano", Tipo = "Baya botánica", PaisDeOrigen = "Sudeste Asiático", Sabor = "Dulce", Color = "Amarillo" },
            new Fruta { Nombre = "Naranja", Tipo = "Cítrico", PaisDeOrigen = "China", Sabor = "Ácido", Color = "Naranja" },
            new Fruta { Nombre = "Fresa", Tipo = "Fruta del bosque", PaisDeOrigen = "Francia", Sabor = "Dulce", Color = "Roja" },
            new Fruta { Nombre = "Uva", Tipo = "Baya", PaisDeOrigen = "Oriente Medio", Sabor = "Dulce", Color = "Morada" },
            new Fruta { Nombre = "Mango", Tipo = "Fruta tropical", PaisDeOrigen = "India", Sabor = "Dulce", Color = "Amarillo" },
            new Fruta { Nombre = "Piña", Tipo = "Fruta tropical", PaisDeOrigen = "Sudamérica", Sabor = "Ácido", Color = "Amarillo" },
            new Fruta { Nombre = "Sandía", Tipo = "Baya", PaisDeOrigen = "África", Sabor = "Dulce", Color = "Verde" },
            new Fruta { Nombre = "Kiwi", Tipo = "Baya", PaisDeOrigen = "China", Sabor = "Ácido", Color = "Marrón" },
            new Fruta { Nombre = "Cereza", Tipo = "Fruta de hueso", PaisDeOrigen = "Turquía", Sabor = "Dulce", Color = "Roja" },
            new Fruta { Nombre = "Pera", Tipo = "Fruta de árbol", PaisDeOrigen = "China", Sabor = "Dulce", Color = "Verde" },
            new Fruta { Nombre = "Limón", Tipo = "Cítrico", PaisDeOrigen = "Asia", Sabor = "Ácido", Color = "Amarillo" },
            new Fruta { Nombre = "Melón", Tipo = "Baya", PaisDeOrigen = "África", Sabor = "Dulce", Color = "Naranja" },
            new Fruta { Nombre = "Melocotón", Tipo = "Fruta de hueso", PaisDeOrigen = "China", Sabor = "Dulce", Color = "Naranja" },
            new Fruta { Nombre = "Albaricoque", Tipo = "Fruta de hueso", PaisDeOrigen = "Asia", Sabor = "Dulce", Color = "Naranja" },
            new Fruta { Nombre = "Higo", Tipo = "Fruta del árbol", PaisDeOrigen = "Oriente Medio", Sabor = "Dulce", Color = "Morado" },
            new Fruta { Nombre = "Ciruela", Tipo = "Fruta de hueso", PaisDeOrigen = "China", Sabor = "Dulce", Color = "Morada" },
            new Fruta { Nombre = "Granada", Tipo = "Baya", PaisDeOrigen = "Irán", Sabor = "Ácido", Color = "Roja" },
            new Fruta { Nombre = "Frambuesa", Tipo = "Fruta del bosque", PaisDeOrigen = "Europa", Sabor = "Dulce", Color = "Roja" },
            new Fruta { Nombre = "Arándano", Tipo = "Baya", PaisDeOrigen = "Norteamérica", Sabor = "Ácido", Color = "Azul" },
            new Fruta { Nombre = "Mora", Tipo = "Fruta del bosque", PaisDeOrigen = "Europa", Sabor = "Dulce", Color = "Negra" },
            new Fruta { Nombre = "Coco", Tipo = "Fruta seca", PaisDeOrigen = "Sudeste Asiático", Sabor = "Dulce", Color = "Marrón" },
            new Fruta { Nombre = "Papaya", Tipo = "Fruta tropical", PaisDeOrigen = "México", Sabor = "Dulce", Color = "Naranja" },
            new Fruta { Nombre = "Guayaba", Tipo = "Fruta tropical", PaisDeOrigen = "América Central", Sabor = "Dulce", Color = "Verde" },
            new Fruta { Nombre = "Lichi", Tipo = "Fruta tropical", PaisDeOrigen = "China", Sabor = "Dulce", Color = "Roja" },
            new Fruta { Nombre = "Pasa", Tipo = "Fruta deshidratada", PaisDeOrigen = "Oriente Medio", Sabor = "Dulce", Color = "Marrón" },
            new Fruta { Nombre = "Dátil", Tipo = "Fruta de árbol", PaisDeOrigen = "Oriente Medio", Sabor = "Dulce", Color = "Marrón" }
        };

        private readonly Random _random = new Random();

        public List<Fruta> Ejecutar()
        {
            List<Fruta> randomFrutas = new List<Fruta>();
            for (int i = 0; i < 8; i++)
            {
                int index = _random.Next(0, _allFrutas.Count);
                randomFrutas.Add(_allFrutas[index]);
            }
            return randomFrutas;
        }
    }
}