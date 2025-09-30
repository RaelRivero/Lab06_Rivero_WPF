using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab06_Rivero
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        string ConnString = "Data Source=LAB1502-023\\SQLEXPRESS;" +
                    "Initial Catalog=True;" +
                    "TrustServerCertificate=true";

        public List<Producto> ListarProductos()
        {
            var productos = new List<Producto>();

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_ListarProductos", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                productos.Add(new Producto
                                {
                                    IdProducto = Convert.ToInt32(reader["IdProducto"]),
                                    NombreProducto = reader["NombreProducto"].ToString(),
                                    IdProveedor = Convert.ToInt32(reader["IdProveedor"]),
                                    IdCategoria = Convert.ToInt32(reader["IdCategoria"]),
                                    CantidadPorUnidad = reader["CantidadPorUnidad"].ToString(),
                                    PrecioUnidad = Convert.ToDecimal(reader["PrecioUnidad"]),
                                    UnidadesEnExistencia = Convert.ToInt16(reader["UnidadesEnExistencia"]),
                                    UnidadesEnPedido = Convert.ToInt16(reader["UnidadesEnPedido"]),
                                    NivelNuevoPedido = Convert.ToInt16(reader["NivelNuevoPedido"]),
                                    Suspendido = Convert.ToInt16(reader["Suspendido"]),
                                    CategoriaProducto = reader["CategoriaProducto"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al listar productos: " + ex.Message);
            }

            return productos;
        }

        public void CrearProducto(Producto producto)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_InsertarProducto", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@NombreProducto", producto.NombreProducto);
                        command.Parameters.AddWithValue("@IdProveedor", producto.IdProveedor);
                        command.Parameters.AddWithValue("@IdCategoria", producto.IdCategoria);
                        command.Parameters.AddWithValue("@CantidadPorUnidad", producto.CantidadPorUnidad);
                        command.Parameters.AddWithValue("@PrecioUnidad", producto.PrecioUnidad);
                        command.Parameters.AddWithValue("@UnidadesEnExistencia", producto.UnidadesEnExistencia);
                        command.Parameters.AddWithValue("@UnidadesEnPedido", producto.UnidadesEnPedido);
                        command.Parameters.AddWithValue("@NivelNuevoPedido", producto.NivelNuevoPedido);
                        command.Parameters.AddWithValue("@Suspendido", producto.Suspendido);

                        int rowsAffected = command.ExecuteNonQuery();

                        Console.WriteLine(rowsAffected > 0
                            ? "Producto creado correctamente."
                            : "No se pudo crear el producto.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al crear producto: " + ex.Message);
            }
        }

        public void ActualizarProducto(Producto producto)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_ActualizarProducto", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@IdProducto", producto.IdProducto);
                        command.Parameters.AddWithValue("@NombreProducto", producto.NombreProducto);
                        command.Parameters.AddWithValue("@IdProveedor", producto.IdProveedor);
                        command.Parameters.AddWithValue("@IdCategoria", producto.IdCategoria);
                        command.Parameters.AddWithValue("@CantidadPorUnidad", producto.CantidadPorUnidad);
                        command.Parameters.AddWithValue("@PrecioUnidad", producto.PrecioUnidad);
                        command.Parameters.AddWithValue("@UnidadesEnExistencia", producto.UnidadesEnExistencia);
                        command.Parameters.AddWithValue("@UnidadesEnPedido", producto.UnidadesEnPedido);
                        command.Parameters.AddWithValue("@NivelNuevoPedido", producto.NivelNuevoPedido);
                        command.Parameters.AddWithValue("@Suspendido", producto.Suspendido);

                        int rowsAffected = command.ExecuteNonQuery();

                        Console.WriteLine(rowsAffected > 0
                            ? "Producto actualizado correctamente."
                            : "No se encontró el producto.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar producto: " + ex.Message);
            }
        }


        public void EliminarProducto(int idProducto)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_ListarProductos", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@IdProducto", idProducto);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Producto eliminado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("No se encontró el producto con ese ID.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al eliminar producto: " + ex.Message);
            }
        }
    }
}