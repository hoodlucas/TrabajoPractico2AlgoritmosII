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

        int Id_Persona, DNI;
        string nombre, apellido;

        public Form1()
        {
            InitializeComponent();

            // Se inicializa la conexión
            CN = new OleDbConnection(CadenaConexionAccess);
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        void cargarDatos()
        {
            lalumno.Clear();
            try
            {
                // Abrimos la conexión
                CN.Open();


                // Query
                string nombre_ingresado = txtNombre.Text;
                string query = "SELECT * FROM Alumnos WHERE Nombre LIKE ?";
                OleDbCommand cmd = new OleDbCommand(query, CN);
                cmd.Parameters.AddWithValue("?", "%" + nombre_ingresado + "%");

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
                            DNI = Convert.ToInt32(reader["DNI"])
                        });
                    }
                    // Llena el DatagridView con la lista
                    dgvAlumnos.DataSource = lalumno;

                }
            }
            catch (Exception ex)
            {
                // Excepción
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
            finally
            {
                // Cerrar la conexión!!!
                if (CN.State == System.Data.ConnectionState.Open)
                {
                    CN.Close();
                }
            }
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            cargarDatos();
        }
    }
}
