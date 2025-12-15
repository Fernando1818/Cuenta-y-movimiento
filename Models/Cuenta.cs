using System.Collections.Generic;

namespace Cuentas.Models
{
    public class Cuenta
    {
        public int id { get; set; }  // ⚠ cambiar 'id' a 'Id'
        public string Numero { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        public double Creditos { get; set; } = 0;
        public double Debitos { get; set; } = 0;
        public double Balance { get; set; } = 0;

        // Relación con movimientos
        public ICollection<MovimientoCuenta> Movimiento { get; set; } = new List<MovimientoCuenta>();

        // Constructor por defecto
        public Cuenta() { }

        // Constructor con parámetros
        public Cuenta(int id, string numero, string descripcion, double creditos, double debitos)
        {
            id = id;
            Numero = numero;
            Descripcion = descripcion;
            Creditos = creditos;
            Debitos = debitos;
            setBalance();
        }

        // Cuenta activa si balance >= 0
        public bool Activa => Balance >= 0;

        // 1️⃣ Sumar crédito
        public void setCredito(double monto)
        {
            Creditos += monto;
            setBalance();
        }

        // 2️⃣ Sumar débito
        public void setDebito(double monto)
        {
            Debitos += monto;
            setBalance();
        }

        // 3️⃣ Calcular balance
        public void setBalance()
        {
            Balance = Creditos - Debitos;
        }
    }
}
