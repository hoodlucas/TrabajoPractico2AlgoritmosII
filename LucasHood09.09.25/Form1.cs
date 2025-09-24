using System.Data;
using System.Data.OleDb;

namespace LucasHood09._09._25
{
    public partial class Form1 : Form
    {
        // Creamos una lista con los mismos campos que la tabla de datos
        List<Alumno> lalumno = new List<Alumno>();

        private string CadenaConexionAccess = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|DBLucasHood.accdb";
        private OleDbConnection CN;

        public Form1()
        {
            InitializeComponent();
        }

        #region botones
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            agregar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            modificar();
        }
        #endregion


        #region METODOS

        // CONECTAR :)
        void conectar()
        {
            try
            {
                // Se inicializa la conexión
                CN = new OleDbConnection(CadenaConexionAccess);
                // Abrimos la conexión
                CN.Open();

            }
            catch (Exception ex)
            {
                throw new Exception("Error al conectarse con la base de datos: " + ex.Message);
            }
        }


        // DESCONECTAR
        void desconectar()
        {
            try
            {
                if (CN != null && CN.State == ConnectionState.Open)
                {
                    CN.Close();
                    CN.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al desconectar con la base de datos: " + ex.Message);
            }
        }


        // CARGAR DATOS
        void cargarDatos()
        {
            lalumno.Clear();

            try
            {
                conectar();
                // El método limpiar me saca el valor de los textbox de busqueda,
                // por lo que meto esto que es su versión resumida
                txtAgregarNombre.Clear();
                txtAgregarApellido.Clear();
                txtAgregarDNI.Clear();

                txtModificarNombre.Clear();
                txtModificarApellido.Clear();
                txtModificarDNI.Clear();
                ckbModificarActivo.Checked = false;

                dgvAlumnos.DataSource = null;

                // Query
                string nombre_ingresado = txtNombre.Text;
                string apellido_ingresado = txtApellido.Text;
                string dni_ingresado = txtDNI.Text;

                string query;
                if (rdbActivo.Checked)
                {
                    query = "SELECT * FROM Alumnos WHERE Nombre LIKE ? AND Apellido LIKE ? AND DNI LIKE ? AND Activo = True";
                }
                else // No está tildada la 1ra opción, por lo que es la otra
                {
                    query = "SELECT * FROM Alumnos WHERE Nombre LIKE ? AND Apellido LIKE ? AND DNI LIKE ? AND Activo = False";
                }

                OleDbCommand cmd = new OleDbCommand(query, CN);

                cmd.Parameters.AddWithValue("?", "%" + nombre_ingresado + "%");
                cmd.Parameters.AddWithValue("?", "%" + apellido_ingresado + "%");
                cmd.Parameters.AddWithValue("?", "%" + dni_ingresado + "%");

                // Ejecuta la query
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {

                    // Itera sobre los resultados y llena la lista
                    while (reader.Read())
                    {
                        lalumno.Add(new Alumno
                        {
                            Id_Alumno = Convert.ToInt32(reader["Id_Alumno"]),
                            Apellido = reader["Apellido"].ToString(),
                            Nombre = reader["Nombre"].ToString(),
                            DNI = Convert.ToInt32(reader["DNI"]),
                            Activo = Convert.ToBoolean(reader["Activo"])
                        });
                    }
                    // Llena el DatagridView con la lista
                    dgvAlumnos.DataSource = lalumno;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
            finally
            {
                desconectar();
            }
        }


        // AGREGAR
        void agregar()
        {
            try
            {
                conectar();

                // Query
                string nombre_ingresado = txtAgregarNombre.Text;
                string apellido_ingreso = txtAgregarApellido.Text;
                string dni_ingresado = txtAgregarDNI.Text;

                string query = "INSERT INTO Alumnos (Nombre, Apellido, DNI) VALUES (?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(query, CN);

                cmd.Parameters.AddWithValue("?", nombre_ingresado);
                cmd.Parameters.AddWithValue("?", apellido_ingreso);
                cmd.Parameters.AddWithValue("?", dni_ingresado);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar alumno: " + ex.Message);
            }
            finally
            {
                desconectar();
                limpiar();
                conectar();
                cargarDatos();
            }
        }


        // LIMPIAR
        void limpiar()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDNI.Clear();

            txtAgregarNombre.Clear();
            txtAgregarApellido.Clear();
            txtAgregarDNI.Clear();

            txtModificarNombre.Clear();
            txtModificarApellido.Clear();
            txtModificarDNI.Clear();
            ckbModificarActivo.Checked = false;

            dgvAlumnos.DataSource = null;
        }


        // MODIFICAR
        void modificar()
        {
            if (dgvAlumnos.SelectedRows.Count == 0)
            {
                return;
            }

            try
            {
                conectar();

                int idAlumno = Convert.ToInt32(dgvAlumnos.SelectedRows[0].Cells["Id_Alumno"].Value);

                // Traer datos
                string nuevoNombre = txtModificarNombre.Text;
                string nuevoApellido = txtModificarApellido.Text;
                string nuevoDNI = txtModificarDNI.Text;
                bool nuevoActivo = ckbModificarActivo.Checked;

                // Query
                string query = "UPDATE Alumnos SET Nombre = ?, Apellido = ?, DNI = ?, Activo = ? WHERE Id_Alumno = ?";

                // Crear el comando y asignar los parámetros.
                OleDbCommand cmd = new OleDbCommand(query, CN);
                cmd.Parameters.AddWithValue("?", nuevoNombre);
                cmd.Parameters.AddWithValue("?", nuevoApellido);
                cmd.Parameters.AddWithValue("?", nuevoDNI);
                cmd.Parameters.AddWithValue("?", nuevoActivo);
                cmd.Parameters.AddWithValue("?", idAlumno);

                // Ejecutar query
                int filasAfectadas = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar el alumno: " + ex.Message);
            }
            finally
            {
                desconectar();
                limpiar();
                cargarDatos();
            }
        }


        // TRAER DATOS
        private void dgvAlumnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Asegurarse de que el clic no sea en el encabezado
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                // Obtener la fila seleccionada
                DataGridViewRow fila = dgvAlumnos.Rows[e.RowIndex];

                // Rellenar los TextBoxes
                txtModificarNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtModificarApellido.Text = fila.Cells["Apellido"].Value.ToString();
                txtModificarDNI.Text = fila.Cells["DNI"].Value.ToString();
                bool activo = Convert.ToBoolean(fila.Cells["Activo"].Value);
                // Puede ser T o F
                ckbModificarActivo.Checked = activo;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar la fila: " + ex.Message);
            }
        }


        // BÚSQUEDA INMEDIATA
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            cargarDatos();
        }

        private void txtApellido_TextChanged(object sender, EventArgs e)
        {
            cargarDatos();
        }

        private void txtDNI_TextChanged(object sender, EventArgs e)
        {
            cargarDatos();
        }
        #endregion

    }
}
