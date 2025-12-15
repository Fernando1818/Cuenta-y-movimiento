using System.ComponentModel.DataAnnotations.Schema;

namespace Cuentas.Models
{
    public class MovimientoCuenta
    {
     
            public int id { get; set; }
            public int Tipo { get; set; } // 1: Credito, 2: Debito 
            public string? Concepto { get; set; }
            public double Monto { get; set; }
            public DateTime Fecha { get; set; }
        public int CuentaId { get; set; }  // <-- exacto, sin otra columna duplicada
        public Cuenta? Cuenta{ get; set; } // relación

        [NotMapped]
        public string NumeroCuenta { get; set; } = string.Empty; // solo para la vista

        public MovimientoCuenta()
            {
                this.id = 0;
            }

            public MovimientoCuenta(int id, int tipo, string? concepto, double monto, DateTime fecha, int IdCuenta)
            {
                this.id = id;
                this.Tipo = tipo;
                this.Concepto = concepto;
                this.Monto = monto;
                this.Fecha = fecha;
                this.CuentaId = IdCuenta;
            }



        }
    }


