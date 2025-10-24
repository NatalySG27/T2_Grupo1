using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grupo1_T2
{
    public partial class Form1 : Form
    {
        private List<Producto_G1> G1_listaProductos = new List<Producto_G1>();

        public Form1()
        {
            InitializeComponent();
        }

        // Agregar producto
        private void G1_btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = G1_txtNombre.Text.Trim();
                string categoria = G1_txtCategoria.Text.Trim();

                // Verifica campos vacíos
                if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(categoria))
                    throw new Exception("Complete todos los campos antes de registrar.");

                // Verifica que el precio sea un número decimal válido
                if (!decimal.TryParse(G1_txtPrecio.Text.Trim(), out decimal precio))
                    throw new Exception("Precio inválido.");

                // Verifica que la cantidad sea un número entero válido
                if (!int.TryParse(G1_txtCantidad.Text.Trim(), out int cantidad))
                    throw new Exception("Cantidad inválida.");

                // Verifica si ya existe un producto con el mismo nombre
                if (G1_listaProductos.Any(p => p.G1_nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
                    throw new Exception("Producto duplicado.");

                // Crea el nuevo producto y lo agrega a la lista
                var producto = new Producto_G1(nombre, categoria, precio, cantidad);
                G1_listaProductos.Add(producto);

                // Muestra mensaje de éxito
                MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                G1_ActualizarLista();
                G1_LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Buscar por nombre
        private void G1_btnBuscar_Click(object sender, EventArgs e)
        {
            string busq = G1_txtBuscar.Text.Trim().ToLower();
            var res = G1_listaProductos.Where(p => p.G1_nombre.ToLower().Contains(busq)).ToList();

            G1_lstProductos.Items.Clear();
            foreach (var p in res)
                G1_lstProductos.Items.Add(p.ToString());

            if (res.Count == 0)
                MessageBox.Show("No se encontraron productos.");
        }

        // Ordenar ascendente y mostrar todos
        private void G1_btnOrdenAsc_Click(object sender, EventArgs e)
        {
            // Ordenar toda la lista por precio de menor a mayor
            G1_listaProductos.Sort((a, b) => a.G1_precio.CompareTo(b.G1_precio));
            G1_ActualizarLista();
        }

        // Ordenar descendente y mostrar todos
        private void G1_btnOrdenDesc_Click(object sender, EventArgs e)
        {
            // Ordenar toda la lista por precio de mayor a menor
            G1_listaProductos.Sort((a, b) => b.G1_precio.CompareTo(a.G1_precio));
            G1_ActualizarLista();
        }

        // Mostrar todo (limpia búsqueda y muestra toda la lista)
        private void G1_btnMostrarTodo_Click(object sender, EventArgs e)
        {
            G1_ActualizarLista();
            MessageBox.Show("Se muestran todos los productos del inventario.", "Mostrar todo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Calcular stock total por categoría (recursivo)
        private void G1_btnStock_Click(object sender, EventArgs e)
        {
            string categoria = G1_txtCategoriaStock.Text.Trim();
            if (string.IsNullOrEmpty(categoria))
            {
                MessageBox.Show("Ingrese categoría para calcular stock.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int total = G1_CalcularStockRecursivo(categoria, 0);
            MessageBox.Show($"Stock total en '{categoria}': {total}", "Stock total", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Función recursiva
        private int G1_CalcularStockRecursivo(string categoria, int indice)
        {
            if (indice >= G1_listaProductos.Count) return 0;
            int actual = G1_listaProductos[indice].G1_categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)
                ? G1_listaProductos[indice].G1_cantidad : 0;
            return actual + G1_CalcularStockRecursivo(categoria, indice + 1);
        }

        // Método único y consistente para actualizar la lista visual
        private void G1_ActualizarLista()
        {
            G1_lstProductos.Items.Clear();
            foreach (var producto in G1_listaProductos)
            {
                G1_lstProductos.Items.Add(
                    $"{producto.G1_nombre} - {producto.G1_categoria} - S/{producto.G1_precio} - Stock: {producto.G1_cantidad}"
                );
            }
        }

        // Limpiar campos de entrada
        private void G1_LimpiarCampos()
        {
            G1_txtNombre.Clear();
            G1_txtCategoria.Clear();
            G1_txtPrecio.Clear();
            G1_txtCantidad.Clear();
            G1_txtBuscar.Clear();
            G1_txtCategoriaStock.Clear();
        }
    }
}
