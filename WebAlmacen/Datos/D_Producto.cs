using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Permissions;
using System.Security.Policy;
using System.Web;
using WebAlmacen.Models;

namespace WebAlmacen.Datos
{
    public class D_Producto
    {
        private string cadenaConexion = "server=DESKTOP-JUALUA6\\SQLEXPRESS;database=Almacen; user=sa; password=123";


        //  AQUI INICIA LA LECTURA DE LA BASE DE DATOS 
        public List<E_Producto> ObtenerProductos()
        {
            List<E_Producto> lista = new List<E_Producto>();
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            // NOS PERMITE ABRIR CONEXIONES A SQL PARA PODER EJECUTAR INSTRUCCIONES sql 
            conexion.Open();
            string query = "SELECT idProducto,descripcion,precio,fechaIngreso,disponible FROM Productos";
            SqlCommand comando = new SqlCommand(query, conexion);
            SqlDataReader reader = comando.ExecuteReader();
            while (reader.Read())
            {
                // CREAMOS UN OBJETO E_Productio para guardar la fila actual 
                E_Producto producto = new E_Producto();
                producto.idProducto = Convert.ToInt32(reader["idProducto"]);
                producto.Descripcion = Convert.ToString(reader["descripcion"]);
                producto.Precio = Convert.ToDecimal(reader["Precio"]);
                producto.fechaIngreso = Convert.ToDateTime(reader["fechaIngreso"]);
                producto.disponible = Convert.ToBoolean(reader["disponible"]);
                //agregamos el objeto a lalista 
                lista.Add(producto);
            }

            conexion.Close();
            // rettornaremo la lsita 
            return lista;
        }

        // AQUI INICIA EL AGREGAR PROCUTOS A LA BASE DE DATOS 
        public void AgregarProducto(E_Producto producto)
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            conexion.Open();
            string query = "INSERT INTO Productos(descripcion,precio,fechaIngreso,disponible) " +
                "VALUES(@parametro1,@parametro2,@parametro3,@parametro4)";
            SqlCommand comando = new SqlCommand(query, conexion);

            comando.Parameters.AddWithValue("@parametro1", producto.Descripcion);
            comando.Parameters.AddWithValue("@parametro2", producto.Precio);
            comando.Parameters.AddWithValue("@parametro3", producto.fechaIngreso);
            comando.Parameters.AddWithValue("@parametro4", producto.disponible);

            comando.ExecuteNonQuery();
            conexion.Close();

        }

        // metodo para editar  editar 
        public E_Producto ObtenerProductoPorId(int idProducto)
        {
            E_Producto producto = new E_Producto();
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            // NOS PERMITE ABRIR CONEXIONES A SQL PARA PODER EJECUTAR INSTRUCCIONES sql 
            conexion.Open();
            string query = "SELECT idProducto,descripcion,precio,fechaIngreso,disponible FROM Productos " + 
                "WHERE idProducto = @idProdcuto";

            SqlCommand comando = new SqlCommand(query, conexion);
            // LE PASAMOS LOS PARAMETROS 

            comando.Parameters.AddWithValue("@idProdcuto", idProducto);


            SqlDataReader reader = comando.ExecuteReader();
            if (reader.Read())
            {
                producto.idProducto = Convert.ToInt32(reader["idProducto"]);
                producto.Descripcion = Convert.ToString(reader["descripcion"]);
                producto.Precio = Convert.ToDecimal(reader["Precio"]);
                producto.fechaIngreso = Convert.ToDateTime(reader["fechaIngreso"]);
                producto.disponible = Convert.ToBoolean(reader["disponible"]);    
            }

            conexion.Close();
            // rettornaremo la lsita 
            return producto;

        }

        // editar 
        public void EditarProducto(E_Producto producto)
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            // NOS PERMITE ABRIR CONEXIONES A SQL PARA PODER EJECUTAR INSTRUCCIONES sql 
            conexion.Open();
            // le pasamos la solicitd del query 
            string query = "UPDATE Productos SET descripcion=@descripcion,precio=@precio,fechaIngreso=@fechaIngreso, " +
                "disponible=@disponible WHERE  idProducto=@idProducto";
            SqlCommand comando = new SqlCommand(query, conexion);
            // PASAMOS EL PARAMETRO 
            comando.Parameters.AddWithValue("@descripcion", producto.Descripcion);
            comando.Parameters.AddWithValue("@precio", producto.Precio);
            comando.Parameters.AddWithValue("@fechaIngreso", producto.fechaIngreso);
            comando.Parameters.AddWithValue("@disponible", producto.disponible);
            comando.Parameters.AddWithValue("@idProducto", producto.idProducto);

            comando.ExecuteNonQuery();
            conexion.Close(); 
        }

        // eliminar 

        public void EliminarProducto(int IdProducto)
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            // NOS PERMITE ABRIR CONEXIONES A SQL PARA PODER EJECUTAR INSTRUCCIONES sql 
            conexion.Open();
            // le pasamos la solicitd del query 
            string query = "DELETE PRODUCTOS WHERE  idProducto=@idProducto ";
            SqlCommand comando = new SqlCommand(query, conexion);
            // PASAMOS EL PARAMETRO 
            
            comando.Parameters.AddWithValue("@idProducto", IdProducto);

            comando.ExecuteNonQuery();
            conexion.Close();
        }
    }
}