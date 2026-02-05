using System.Collections.Generic;
using FrutasyProstres.src.core.Entities;

namespace FrutasyProstres.src.Application
{
    public interface IConsultarPostres
    {
        List<Postre> Ejecutar();
    }
}