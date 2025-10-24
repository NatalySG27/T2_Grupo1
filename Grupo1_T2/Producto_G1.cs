using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grupo1_T2
{
    public class Producto_G1
    {
        public string G1_nombre { get; set; }
        public string G1_categoria { get; set; }
        public decimal G1_precio { get; set; }
        public int G1_cantidad { get; set; }

        public Producto_G1(string nombre, string categoria, decimal precio, int cantidad)
        {
            G1_nombre = nombre;
            G1_categoria = categoria;
            G1_precio = precio;
            G1_cantidad = cantidad;
        }

        public override string ToString()
        {
            return $"{G1_nombre} - {G1_categoria} - S/{G1_precio} - Stock: {G1_cantidad}";
        }
    }
}
