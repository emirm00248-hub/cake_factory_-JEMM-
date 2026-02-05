using System.Collections.Generic;
using FrutasyProstres.src.core.Entities;

namespace FrutasyProstres.src.Application
{
    public interface IPostresdDeEcuador
    {
        List<Postre> Ejecutar();
    }
}