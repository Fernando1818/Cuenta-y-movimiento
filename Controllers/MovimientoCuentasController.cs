using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cuentas.Data;
using Cuentas.Models;

namespace Cuentas.Controllers
{
    public class MovimientoCuentasController : Controller
    {
        private readonly CuentasContext _context;

        public MovimientoCuentasController(CuentasContext context)
        {
            _context = context;
        }

        // GET: MovimientoCuentas
        /*
        public async Task<IActionResult> Index()
        {
            return View(await _context.MovimientoCuenta.ToListAsync());
        }
        */

        public async Task<IActionResult> Index()
        {
            var movimientos = await _context.MovimientoCuenta
                                            .Include(m => m.Cuenta)
                                            .ToListAsync();
            return View(movimientos);
        }


        // GET: MovimientoCuentas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoCuenta = await _context.MovimientoCuenta
                .FirstOrDefaultAsync(m => m.id == id);
            if (movimientoCuenta == null)
            {
                return NotFound();
            }

            return View(movimientoCuenta);
        }

        // GET: MovimientoCuentas/Create
        public IActionResult Create()
        {
            
            return View();
        }



        // POST: MovimientoCuentas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        /*
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,Tipo,Concepto,Monto,Fecha,NumeroCuenta")] MovimientoCuenta movimientoCuenta)
        {
            if (!ModelState.IsValid)
            {
                var errores = string.Join("; ", ModelState.Values
                                            .SelectMany(v => v.Errors)
                                            .Select(e => e.ErrorMessage));
                Console.WriteLine("Errores de ModelState: " + errores);
            }

            if (ModelState.IsValid)
            {
                // Buscar la cuenta correspondiente al número ingresado
                var cuenta = await _context.Cuenta
                    .FirstOrDefaultAsync(c => c.Numero == movimientoCuenta.NumeroCuenta);

                if (cuenta == null)
                {
                    // Si no se encuentra la cuenta, mostrar error
                    ModelState.AddModelError("NumeroCuenta", "Número de cuenta no existe.");
                    return View(movimientoCuenta);
                }

                // Validar que la cuenta esté activa (balance positivo)
                if (cuenta.Balance <= 0)
                {
                    ModelState.AddModelError("NumeroCuenta", "No se puede agregar movimientos a una cuenta inactiva (saldo negativo o cero).");
                    return View(movimientoCuenta);
                }

                // Asignar CuentaId al movimiento
                movimientoCuenta.CuentaId = cuenta.id;

                // Actualizar la cuenta según el tipo de movimiento
                if (movimientoCuenta.Tipo == 1) // Depósito
                {
                    cuenta.setCredito(movimientoCuenta.Monto);
                }
                else if (movimientoCuenta.Tipo == 2) // Retiro
                {
                    cuenta.setDebito(movimientoCuenta.Monto);
                }

                // Guardar cambios en la cuenta
                _context.Update(cuenta);

                // Guardar el movimiento en la base de datos
                _context.Add(movimientoCuenta);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(movimientoCuenta);
        }
        */

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,Tipo,Concepto,Monto,Fecha,NumeroCuenta")] MovimientoCuenta movimientoCuenta)
        {
            // Si ModelState no es válido, revisar errores
            if (!ModelState.IsValid)
            {
                var errores = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                Console.WriteLine("Errores de ModelState: " + errores);
            }

            if (ModelState.IsValid)
            {
                var cuenta = await _context.Cuenta.FirstOrDefaultAsync(c => c.Numero == movimientoCuenta.NumeroCuenta);

                if (cuenta == null)
                {
                    ModelState.AddModelError("NumeroCuenta", "Número de cuenta no existe.");
                    return View(movimientoCuenta);
                }

                if (cuenta.Balance <= 0)
                {
                    ModelState.AddModelError("NumeroCuenta", "No se puede agregar movimientos a una cuenta inactiva (saldo negativo o cero).");
                    return View(movimientoCuenta);
                }

                // Asignar CuentaId dinámicamente
                movimientoCuenta.CuentaId = cuenta.id;

                if (movimientoCuenta.Tipo == 1)
                    cuenta.setCredito(movimientoCuenta.Monto);
                else if (movimientoCuenta.Tipo == 2)
                    cuenta.setDebito(movimientoCuenta.Monto);

                _context.Update(cuenta);
                _context.Add(movimientoCuenta);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(movimientoCuenta);
        }




        // GET: MovimientoCuentas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoCuenta = await _context.MovimientoCuenta.FindAsync(id);
            if (movimientoCuenta == null)
            {
                return NotFound();
            }
            return View(movimientoCuenta);
        }

        // POST: MovimientoCuentas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,Tipo,Concepto,Monto,Fecha,CuentaId")] MovimientoCuenta movimientoCuenta)
        {
            if (id != movimientoCuenta.id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // 1️⃣ Obtener el movimiento anterior
                    var movimientoAnterior = await _context.MovimientoCuenta
                                                .AsNoTracking()
                                                .FirstOrDefaultAsync(m => m.id == id);

                    if (movimientoAnterior == null)
                        return NotFound();

                    // 2️⃣ Obtener la cuenta correspondiente
                    var cuenta = await _context.Cuenta.FindAsync(movimientoCuenta.CuentaId);
                    if (cuenta == null)
                        return NotFound();

                    // 3️⃣ Restar el efecto del movimiento anterior
                    if (movimientoAnterior.Tipo == 1)
                        cuenta.Creditos -= movimientoAnterior.Monto;
                    else if (movimientoAnterior.Tipo == 2)
                        cuenta.Debitos -= movimientoAnterior.Monto;
                    cuenta.setBalance();

                    // 4️⃣ Aplicar el nuevo movimiento
                    if (movimientoCuenta.Tipo == 1)
                        cuenta.setCredito(movimientoCuenta.Monto);
                    else if (movimientoCuenta.Tipo == 2)
                        cuenta.setDebito(movimientoCuenta.Monto);

                    // 5️⃣ Actualizar movimiento y cuenta
                    _context.Update(movimientoCuenta);
                    _context.Update(cuenta);

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovimientoCuentaExists(movimientoCuenta.id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(movimientoCuenta);
        }


        // GET: MovimientoCuentas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoCuenta = await _context.MovimientoCuenta
                .FirstOrDefaultAsync(m => m.id == id);
            if (movimientoCuenta == null)
            {
                return NotFound();
            }

            return View(movimientoCuenta);
        }

        // POST: MovimientoCuentas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movimientoCuenta = await _context.MovimientoCuenta.FindAsync(id);
            if (movimientoCuenta != null)
            {
                _context.MovimientoCuenta.Remove(movimientoCuenta);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovimientoCuentaExists(int id)
        {
            return _context.MovimientoCuenta.Any(e => e.id == id);
        }
    }
}
