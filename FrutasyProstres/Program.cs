using System;
using System.Collections.Generic;
using System.Linq;
using FrutasyProstres.src.Application;
using FrutasyProstres.src.core.Entities;

namespace FrutasyProstres
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Consultando Frutas ---");
            IConsultarFrutas consultarFrutas = new ConsultarFrutas();
            List<Fruta> frutas = consultarFrutas.Ejecutar();

            foreach (var fruta in frutas)
            {
                Console.WriteLine($"Nombre: {fruta.Nombre}, Tipo: {fruta.Tipo}, País: {fruta.PaisDeOrigen}, Sabor: {fruta.Sabor}, Color: {fruta.Color}");
            }

            Console.WriteLine("\n--- Consultando Postres ---");
            IConsultarPostres consultarPostres = new ConsultarPostres();
            List<Postre> postres = consultarPostres.Ejecutar();

            foreach (var postre in postres)
            {
                Console.WriteLine($"Nombre: {postre.Nombre}, Descripción: {postre.Descripcion}, Calorías: {postre.Calorias}, Precio: {postre.Precio:C}, País: {postre.PaisDeOrigen}");
                if (postre.Frutas != null && postre.Frutas.Any())
                {
                    Console.WriteLine("  Frutas en el postre:");
                    foreach (var fruta in postre.Frutas)
                    {
                        Console.WriteLine($"    - {fruta.Nombre}");
                    }
                }
            }

            Console.WriteLine("\n--- Consultando Frutas de Noruega ---");
            IFrutasDeNoruega frutasDeNoruega = new ConsultarFrutasDeNoruega();
            List<Fruta> norwegianFrutas = frutasDeNoruega.Ejecutar();

            foreach (var fruta in norwegianFrutas)
            {
                Console.WriteLine($"Nombre: {fruta.Nombre}, Tipo: {fruta.Tipo}, País: {fruta.PaisDeOrigen}, Sabor: {fruta.Sabor}, Color: {fruta.Color}");
            }

            Console.WriteLine("\n--- Consultando Postres de Ecuador ---");
            IPostresdDeEcuador postresDeEcuador = new ConsultarPostresDeEcuador();
            List<Postre> ecuadorianPostres = postresDeEcuador.Ejecutar();

            foreach (var postre in ecuadorianPostres)
            {
                Console.WriteLine($"Nombre: {postre.Nombre}, Descripción: {postre.Descripcion}, Calorías: {postre.Calorias}, Precio: {postre.Precio:C}, País: {postre.PaisDeOrigen}");
                if (postre.Frutas != null && postre.Frutas.Any())
                {
                    Console.WriteLine("  Frutas en el postre:");
                    foreach (var fruta in postre.Frutas)
                    {
                        Console.WriteLine($"    - {fruta.Nombre}");
                    }
                }
            }
        }
    }
}
