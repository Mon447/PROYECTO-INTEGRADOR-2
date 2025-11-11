using PROYECTO_INTEGRADOR_2; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR_2
{
  
    public partial class Form1 : Form
    {
        private ListaLibros _listaLibros = new ListaLibros();
        private ColaPrestamos _colaPrestamos = new ColaPrestamos();
        private PilaDevoluciones _pilaDevoluciones = new PilaDevoluciones();

        public Form1()
        {
            InitializeComponent();
            ConfigurarCombos();
            ActualizarGrids();
        }

        private void ConfigurarCombos()
        {
            cbxCriterioBusqueda.Items.Add("TITULO");
            cbxCriterioBusqueda.Items.Add("AUTOR");
            cbxCriterioBusqueda.SelectedIndex = 0;

            cbxCriterioOrdenamiento.Items.Add("TITULO");
            cbxCriterioOrdenamiento.Items.Add("AÑO PUBLICACIÓN");
            cbxCriterioOrdenamiento.SelectedIndex = 0;
        }
        private void ActualizarGrids()
        {

            dgvLibros.DataSource = null;
            dgvLibros.DataSource = _listaLibros.ObtenerTodos();

            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = _colaPrestamos.ObtenerTodos();

            dgvDevoluciones.DataSource = null;
            dgvDevoluciones.DataSource = _pilaDevoluciones.ObtenerTodos();
        }

        private void btnRegistrarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                string titulo = txtTitulo.Text;
                string autor = txtAutor.Text;

                if (!int.TryParse(txtAnio.Text, out int anio) || anio <= 0)
                {
                    MessageBox.Show("INGRESE UN AÑO DE PUBLICACIÓN VALIDO.", "ERROR DE ENTRADA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Libro nuevoLibro = new Libro(titulo, autor, "N/A", anio);
                _listaLibros.InsertarLibro(nuevoLibro);

                MessageBox.Show($"LIBRO '{titulo}' REGISTRADO CORRECTAMENTE.", "REGISTRO EXITOSO", MessageBoxButtons.OK, MessageBoxIcon.Information);


                txtTitulo.Clear();
                txtAutor.Clear();
                txtAnio.Clear();

                ActualizarGrids();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR AL REGISTAR EL LIBRO: {ex.Message}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscarLibro_Click(object sender, EventArgs e)
        {
            string valor = txtBusqueda.Text.Trim();
            string criterio = cbxCriterioBusqueda.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(valor) || string.IsNullOrWhiteSpace(criterio))
            {
                MessageBox.Show("INGRESE UN VALOR DE BUSQUEDA Y SELECCIONE UN CRITERIO.", "ADVERTENCIA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<Libro> resultados = _listaLibros.Buscar(valor, criterio);

            dgvResultadosBusqueda.DataSource = null;
            dgvResultadosBusqueda.DataSource = resultados;

            MessageBox.Show($"SE ENCONTRARON {resultados.Count} LIBROS QUE COINCIDEN CON LA BUSQUEDA.", "RESULTADO", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnOrdenarLibros_Click(object sender, EventArgs e)
        {
            string criterio = cbxCriterioOrdenamiento.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(criterio)) return;

            _listaLibros.Ordenar(criterio);
            MessageBox.Show($"LISTA DE LIBROS ORDENADA POR {criterio}.");

            ActualizarGrids();
        }

        private void btnSolicitarPrestamo_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuarioPrestamo.Text.Trim();
            string titulo = txtLibroSolicitado.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(titulo))
            {
                MessageBox.Show("DEBE INGRESAR EL NOMBRE DE USUARIO Y EL TITULO DEL LIBRO.", "ADVERTENCIA.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Libro libro = _listaLibros.BuscarLibroPorTitulo(titulo);

            if (libro == null)
            {
                MessageBox.Show("EL LIBRO NO EXISTE EN LA BIBLIOTECA.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (libro.EstaPrestado)
            {

                _colaPrestamos.Encolar(new SolicitudPrestamo(usuario, libro));
                MessageBox.Show($"EL LIBRO '{titulo}' ESTA PRESTADO. SOLICITUD DE {usuario} AÑADIDA A LA **COLA**.", "EN COLA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {

                libro.EstaPrestado = true;
                MessageBox.Show($"'{titulo}' PRESTADO INMEDIATAMENTE A  {usuario}.", "PRESTAMO EXITOSO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            txtUsuarioPrestamo.Clear();
            txtLibroSolicitado.Clear();

            ActualizarGrids();
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            string titulo = txtLibroDevuelto.Text.Trim();
            string estado = txtEstadoLibro.Text.Trim();

            Libro libro = _listaLibros.BuscarLibroPorTitulo(titulo);

            if (libro == null)
            {
                MessageBox.Show("EL LIBRO NO EXISTE EN EL SISTEMA.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            libro.EstaPrestado = false;
            Devolucion registroDevolucion = new Devolucion(libro, estado);
            _pilaDevoluciones.Apilar(registroDevolucion);

            MessageBox.Show($"DEVOLUCION DE  '{libro.Titulo}' REGISTRADA. AÑADIDA A LA **PILA** PARA INSPECCIÓN.", "DEVOLUCIÓN EXITOSA", MessageBoxButtons.OK, MessageBoxIcon.Information);


            SolicitudPrestamo proximoUsuario = _colaPrestamos.ObtenerTodos()
                .FirstOrDefault(s => s.LibroSolicitado.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase));

            if (proximoUsuario != null)
            {


                SolicitudPrestamo atendido = _colaPrestamos.Desencolar();

                if (atendido != null)
                {
                    atendido.LibroSolicitado.EstaPrestado = true;
                    MessageBox.Show($"¡ATENCIÓN! LIBRO ASIGNADO AL SIGUIENTE EN **COLA**: {atendido.NombreUsuario}.", "ASIGNACION DE PRESTAMO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }


            txtLibroDevuelto.Clear();
            txtEstadoLibro.Clear();

            ActualizarGrids();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}