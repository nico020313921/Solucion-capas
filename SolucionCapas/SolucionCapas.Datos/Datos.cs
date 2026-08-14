using System.Collections.Generic;
using System.Linq;

namespace SolucionCapas.Datos
{
    public class PersonaDatos
    {
        // Simulamos la BD con una lista de datos
        private List<(string Dni, string Nombre, string Telefono, string Direccion, string Ciudad)> _tablaPersonas =
            new List<(string, string, string, string, string)>
        {
            ("23269431", "Alberto", "1123456789", "Av. Siempre Viva 123", "Buenos Aires"),
            ("27576691", "Noemi", "1167894321", "San Martin 456", "La Plata")
        };

        // Devuelve una lista con los datos o null
        public (string Dni, string Nombre, string Telefono, string Direccion, string Ciudad)? BuscarPorDni(string dni)
        {
            var resultado = _tablaPersonas.FirstOrDefault(p => p.Dni == dni);

            if (resultado.Dni == null) return null;

            return resultado;
        }
    }
}
