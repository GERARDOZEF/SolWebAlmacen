using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebAlmacen.Datos;
using WebAlmacen.Models;

namespace WebAlmacen.Controllers
{
    public class ProductoController : Controller
    {
        // GET: Producto
        public ActionResult Index()
        {

            // crearemos u objeto de capa de datos para usar uss metodos 
            D_Producto datos = new D_Producto();
            // obten la lsita de productos 
            List<E_Producto> productos = datos.ObtenerProductos();
            // pasamos los productos como modelo a la vista 
            return View("Consulta", productos);
        }

        [HttpGet]
        public ActionResult Agregar()
        {
            return View("VistaAgregar");
        }

        [HttpPost]
        public ActionResult Agregar(E_Producto producto)
        {
            D_Producto datos = new D_Producto();

            // validaciones 
            string validaciones = string.Empty;
            // validacion descripcion
            if (producto.Descripcion.Count() < 4)
                validaciones += "la <b>Descripcion</b> debe de ser al menos de 4 caracteres <br>";
            // validacion precio 
            if (producto.Precio <=0)
                validaciones += "EL <b>Precio</b> debe de ser mayor a 0 <br>";
            //validacion fecha 
            if (producto.fechaIngreso > DateTime.Today )
                validaciones += "la <b>Fecha Ingreso</b> no debe de ser posterior a hoy  <br>";

            if (validaciones != string.Empty)
            {
                // paso las validaciones entonces agregamos 
               
                TempData["validaciones"] = validaciones;
                return View("VistaAgregar");
            }
            else

            {
                // no paso las validaciones 
                datos.AgregarProducto(producto);
                TempData["mensaje"] = $"El producto {producto.Descripcion} se registro correctamente";
                return RedirectToAction("Index");


            }

        }
        [HttpGet]
        public ActionResult Editar (int idProducto)
        {
            // creamos un objeto que nos perita acceder a la capaa de datos 
            D_Producto datos = new D_Producto();
            // OBTEMOS EL PRODUCTO POR MEDIO DE SU ID 
            E_Producto producto = datos.ObtenerProductoPorId(idProducto);
            // pasamops el producto a la vista como modelo utilizando el objeto
            return View ("VistaEditar", producto);
        }

        [HttpPost]
        // EL HHTPOST 
        public ActionResult Editar (E_Producto producto)
        {
            // creamos un objeto de la capa de datos 
            D_Producto datos = new D_Producto();
            datos.EditarProducto(producto);
            TempData["mensaje"] = $"El producto con id {producto.idProducto} se modifico correctamente";
            return RedirectToAction("Index");

        }
        public ActionResult Eliminar (int IdProducto)
        {
            // creamos un objeto de la capa de datos 
            D_Producto datos = new D_Producto();
            datos.EliminarProducto(IdProducto);
            TempData["mensaje"] = $"El producto con id {IdProducto} se eleiminado correctamente";
            return RedirectToAction("Index");

        }


    }

}