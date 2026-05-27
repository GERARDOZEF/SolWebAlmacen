using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Razor.Parser.SyntaxTree;

namespace WebAlmacen.Models
{
    public class E_Producto
    {

        // solamente se guarda un producto 

        // el get sirve para leer 
        //el set sirve para escribir
        public int idProducto { get; set; }
        public string Descripcion { get; set; }

        public decimal Precio { get; set; }

        public DateTime fechaIngreso { get; set; }

        public bool disponible { get; set; }

        // sera de propiedad de solo lectura 

        public string disponibleHtml
        { 
            get
            {
                if (disponible == true)
                    return "<span class='badge bg-primary'>SI</span>";
                else
                    return "<span class='badge bg-danger'>No</span>"; 
            }
        }

        public DateTime fechaCaducidad 
        {
            get
            {
                return fechaIngreso.AddMonths(2);
            }
        }



    }
}