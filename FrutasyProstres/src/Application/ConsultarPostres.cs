using System;
using System.Linq;
using System.Collections.Generic;
using FrutasyProstres.src.core.Entities;

namespace FrutasyProstres.src.Application
{
    public class ConsultarPostres : IConsultarPostres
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

        private static readonly List<Postre> _allPostres = new List<Postre>
        {
            new Postre
            {
                Nombre = "Tarta de Manzana",
                Descripcion = "Deliciosa tarta horneada con manzanas frescas.",
                Calorias = 350,
                Precio = 5.99m,
                PaisDeOrigen = "Estados Unidos"
            },
            new Postre
            {
                Nombre = "Mousse de Maracuyá",
                Descripcion = "Suave y refrescante mousse con sabor a maracuyá.",
                Calorias = 280,
                Precio = 4.50m,
                PaisDeOrigen = "Brasil"
            },
            new Postre
            {
                Nombre = "Cheesecake de Fresa",
                Descripcion = "Pastel de queso cremoso con cobertura de fresas.",
                Calorias = 400,
                Precio = 6.50m,
                PaisDeOrigen = "Estados Unidos"
            },
            new Postre
            {
                Nombre = "Brownie de Chocolate",
                Descripcion = "Cuadrado de chocolate denso y fudgy.",
                Calorias = 450,
                Precio = 3.00m,
                PaisDeOrigen = "Estados Unidos"
            },
            new Postre
            {
                Nombre = "Flan de Caramelo",
                Descripcion = "Postre a base de huevo con caramelo líquido.",
                Calorias = 250,
                Precio = 3.75m,
                PaisDeOrigen = "Francia"
            },
            new Postre
            {
                Nombre = "Ensalada de Frutas",
                Descripcion = "Variedad de frutas frescas picadas.",
                Calorias = 150,
                Precio = 4.00m,
                PaisDeOrigen = "Mundial"
            },
            new Postre
            {
                Nombre = "Helado de Vainilla",
                Descripcion = "Cremoso helado sabor vainilla.",
                Calorias = 200,
                Precio = 2.50m,
                PaisDeOrigen = "Francia"
            },
            new Postre
            {
                Nombre = "Gelatina de Uva",
                Descripcion = "Postre ligero de gelatina con sabor a uva.",
                Calorias = 100,
                Precio = 2.00m,
                PaisDeOrigen = "Mundial"
            },
            new Postre
            {
                Nombre = "Tiramisú",
                Descripcion = "Postre italiano con café y mascarpone.",
                Calorias = 380,
                Precio = 6.00m,
                PaisDeOrigen = "Italia"
            },
            new Postre
            {
                Nombre = "Panna Cotta",
                Descripcion = "Postre cremoso italiano.",
                Calorias = 300,
                Precio = 5.25m,
                PaisDeOrigen = "Italia"
            },
            new Postre
            {
                Nombre = "Crepe con Nutella",
                Descripcion = "Fina tortita francesa con crema de avellanas.",
                Calorias = 320,
                Precio = 4.75m,
                PaisDeOrigen = "Francia"
            },
            new Postre
            {
                Nombre = "Arroz con Leche",
                Descripcion = "Postre casero de arroz cocido en leche.",
                Calorias = 270,
                Precio = 3.50m,
                PaisDeOrigen = "España"
            },
            new Postre
            {
                Nombre = "Bizcocho de Limón",
                Descripcion = "Esponjoso bizcocho con sabor a limón.",
                Calorias = 290,
                Precio = 4.00m,
                PaisDeOrigen = "España"
            },
            new Postre
            {
                Nombre = "Donuts",
                Descripcion = "Bollo frito glaseado.",
                Calorias = 300,
                Precio = 2.00m,
                PaisDeOrigen = "Estados Unidos"
            },
            new Postre
            {
                Nombre = "Profiteroles",
                Descripcion = "Pequeños bollos rellenos de nata o crema.",
                Calorias = 350,
                Precio = 5.00m,
                PaisDeOrigen = "Francia"
            },
            new Postre
            {
                Nombre = "Coulant de Chocolate",
                Descripcion = "Bizcocho de chocolate con centro líquido.",
                Calorias = 420,
                Precio = 6.00m,
                PaisDeOrigen = "Francia"
            },
            new Postre
            {
                Nombre = "Crumble de Manzana",
                Descripcion = "Postre de manzana horneada con cobertura crujiente.",
                Calorias = 360,
                Precio = 5.50m,
                PaisDeOrigen = "Reino Unido"
            },
            new Postre
            {
                Nombre = "Baklava",
                Descripcion = "Dulce de hojaldre con frutos secos y almíbar.",
                Calorias = 480,
                Precio = 4.90m,
                PaisDeOrigen = "Turquía"
            },
            new Postre
            {
                Nombre = "Éclair",
                Descripcion = "Pastel alargado relleno de crema y cubierto de glaseado.",
                Calorias = 280,
                Precio = 3.20m,
                PaisDeOrigen = "Francia"
            },
            new Postre
            {
                Nombre = "Cannoli",
                Descripcion = "Tubos de masa frita rellenos de ricota dulce.",
                Calorias = 330,
                Precio = 4.00m,
                PaisDeOrigen = "Italia"
            },
            new Postre
            {
                Nombre = "Pavlova",
                Descripcion = "Postre a base de merengue con frutas y nata.",
                Calorias = 290,
                Precio = 5.80m,
                PaisDeOrigen = "Australia"
            },
            new Postre
            {
                Nombre = "Sorbete de Limón",
                Descripcion = "Postre helado ligero y refrescante.",
                Calorias = 120,
                Precio = 3.00m,
                PaisDeOrigen = "Italia"
            },
            new Postre
            {
                Nombre = "Tres Leches",
                Descripcion = "Bizcocho empapado en tres tipos de leche.",
                Calorias = 400,
                Precio = 5.70m,
                PaisDeOrigen = "América Latina"
            },
            new Postre
            {
                Nombre = "Pudín de Pan",
                Descripcion = "Postre a base de pan duro, leche y huevos.",
                Calorias = 310,
                Precio = 4.20m,
                PaisDeOrigen = "Reino Unido"
            },
            new Postre
            {
                Nombre = "Gelatina de Cereza",
                Descripcion = "Postre ligero de gelatina con sabor a cereza.",
                Calorias = 90,
                Precio = 1.80m,
                PaisDeOrigen = "Mundial"
            }
        };

        private readonly Random _random = new Random();

        public List<Postre> Ejecutar()
        {
            List<Postre> randomPostres = new List<Postre>();
            for (int i = 0; i < 8; i++)
            {
                int index = _random.Next(0, _allPostres.Count);
                Postre selectedPostre = _allPostres[index];

                // Create a new instance to avoid modifying the static _allPostres
                Postre newPostre = new Postre
                {
                    Nombre = selectedPostre.Nombre,
                    Descripcion = selectedPostre.Descripcion,
                    Calorias = selectedPostre.Calorias,
                    Precio = selectedPostre.Precio,
                    PaisDeOrigen = selectedPostre.PaisDeOrigen,
                    Frutas = new List<Fruta>()
                };

                // Add 1 to 3 random fruits to the postre from its own _allFrutas
                int numberOfFruits = _random.Next(1, 4); 
                for (int j = 0; j < numberOfFruits; j++)
                {
                    if (_allFrutas != null && _allFrutas.Any())
                    {
                        int fruitIndex = _random.Next(0, _allFrutas.Count);
                        newPostre.Frutas.Add(_allFrutas[fruitIndex]);
                    }
                }
                randomPostres.Add(newPostre);
            }
            return randomPostres;
        }
    }
}