using ClearanceManagementSystem.Models;
using ClearanceManagementSystem.Services;
using Rotativa;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class SalaryPaymentController : Controller
    {
        private readonly AppDbContext _context;

        public SalaryPaymentController()
        {
            _context = new AppDbContext();
        }

        // GET: SalaryPayment
        public ActionResult Index()
        {
            var payments = _context.SalaryPayments
                .Include(sp => sp.Employee)
                .OrderByDescending(sp => sp.PaymentDate)
                .ToList();

            return View(payments);
        }

       
        // GET: SalaryPayment/Create
        public ActionResult Create(int? employeeId)
        {
            try
            {
                // Get active employees
                var activeEmployees = _context.Employees
                    .Where(e => e.IsActive)
                    .ToList();

                // Create SelectList with proper display text
                ViewBag.Employees = new SelectList(
                    activeEmployees.Select(e => new
                    {
                        Value = e.EmployeeID,
                        Text = $"{e.FullName} - {e.Role} - ${e.MonthlySalary:N2}"
                    }),
                    "Value",
                    "Text"
                );

                var model = new SalaryPaymentViewModel
                {
                    PaymentDate = DateTime.Now,
                    ForMonth = DateTime.Now.Month,
                    ForYear = DateTime.Now.Year,
                    PaymentType = "Regular",
                    PaymentMethod = "Cash"
                };

                if (employeeId.HasValue)
                {
                    var employee = _context.Employees.Find(employeeId.Value);
                    if (employee != null)
                    {
                        model.EmployeeID = employee.EmployeeID;
                        model.EmployeeName = employee.FullName;
                        model.MonthlySalary = employee.MonthlySalary;
                        model.CurrentBalance = employee.CurrentBalance;
                    }
                }

                ViewBag.PaymentTypes = new SelectList(new[]
                {
            "Regular",
            "Advance",
            "Bonus",
            "Deduction"
        });

                ViewBag.PaymentMethods = new SelectList(new[]
                {
            "Cash",
            "Zaad",
            "E-Dahab",
            "Bank Transfer"
        });

                return View(model);
            }
            catch (Exception ex)
            {
                // Log the error
                System.Diagnostics.Debug.WriteLine($"Error in SalaryPayment/Create: {ex.Message}");

                // Return with empty ViewBag to avoid null reference
                ViewBag.Employees = new SelectList(Enumerable.Empty<SelectListItem>());
                ViewBag.PaymentTypes = new SelectList(new[] { "Regular", "Advance" });
                ViewBag.PaymentMethods = new SelectList(new[] { "Cash", "Zaad" });

                return View(new SalaryPaymentViewModel());
            }
        }

        // POST: SalaryPayment/Create
        // POST: SalaryPayment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SalaryPaymentViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        var employee = _context.Employees.Find(model.EmployeeID);
                        if (employee == null)
                        {
                            ModelState.AddModelError("", "Employee not found");
                            return View(model);
                        }

                        // Calculate if this is an early payment (before 1st of next month)
                        var firstOfNextMonth = new DateTime(model.ForYear, model.ForMonth, 1).AddMonths(1);
                        bool isEarlyPayment = model.PaymentDate < firstOfNextMonth;

                        var salaryPayment = new SalaryPayment
                        {
                            EmployeeID = model.EmployeeID,
                            PaymentDate = model.PaymentDate,
                            ForMonth = model.ForMonth,
                            ForYear = model.ForYear,
                            AmountPaid = model.AmountPaid,
                            PaymentType = model.PaymentType,
                            PaymentMethod = model.PaymentMethod,
                            ReferenceNumber = model.ReferenceNumber,
                            Description = model.Description,
                            IsAdvancePayment = model.IsAdvancePayment,
                            IsEarlyPayment = isEarlyPayment,
                            RegularPaymentDate = isEarlyPayment ? firstOfNextMonth : (DateTime?)null,
                            CreatedAt = DateTime.Now
                        };

                        _context.SalaryPayments.Add(salaryPayment);

                        // Update employee balance
                        if (model.IsAdvancePayment || isEarlyPayment)
                        {
                            // If advance or early payment, reduce the balance (employee owes money)
                            employee.CurrentBalance -= model.AmountPaid;
                        }
                        else
                        {
                            // If regular payment, adjust balance accordingly
                            employee.CurrentBalance += (model.AmountPaid - employee.MonthlySalary);
                        }

                        _context.SaveChanges();
                        transaction.Commit();

                        TempData["SuccessMessage"] = "Salary payment recorded successfully!";

                        //var notifier = new NotificationService();
                        //notifier.SendSalaryPaymentCreated(salaryPayment.SalaryPaymentID);
                        return RedirectToAction("Print", new { id = salaryPayment.SalaryPaymentID });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "An error occurred while saving: " + ex.Message);
                    }
                }
            }

            // If we got here, something failed; redisplay form
            try
            {
                // Re-populate ViewBag for dropdowns
                var activeEmployees = _context.Employees
                    .Where(e => e.IsActive)
                    .ToList();

                ViewBag.Employees = new SelectList(
                    activeEmployees.Select(e => new
                    {
                        Value = e.EmployeeID,
                        Text = $"{e.FullName} - {e.Role} - ${e.MonthlySalary:N2}"
                    }),
                    "Value",
                    "Text",
                    model.EmployeeID
                );

                ViewBag.PaymentTypes = new SelectList(new[]
                {
            "Regular",
            "Advance",
            "Bonus",
            "Deduction"
        }, model.PaymentType);

                ViewBag.PaymentMethods = new SelectList(new[]
                {
            "Cash",
            "Zaad",
            "E-Dahab",
            "Bank Transfer"
        }, model.PaymentMethod);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error loading form data: " + ex.Message);
            }

            return View(model);
        }

        // GET: SalaryPayment/Print/5
        public ActionResult Print(int id, bool? autoPrint)
        {
            var payment = _context.SalaryPayments
                .Include(sp => sp.Employee)
                .FirstOrDefault(sp => sp.SalaryPaymentID == id);

            if (payment == null)
            {
                return HttpNotFound();
            }

            ViewBag.AutoPrint = autoPrint ?? false;
            return View("SalaryPaymentPrint", payment);
        }

        // GET: SalaryPayment/DownloadPdf/5
        public ActionResult DownloadPdf(int id)
        {
            var payment = _context.SalaryPayments
                .Include(sp => sp.Employee)
                .FirstOrDefault(sp => sp.SalaryPaymentID == id);

            if (payment == null)
            {
                return HttpNotFound();
            }

            return new ViewAsPdf("SalaryPaymentPrint", payment)
            {
                FileName = $"SalaryPayment_{payment.Employee.FullName}_{payment.PaymentDate:yyyyMMdd}.pdf",
                PageSize = Rotativa.Options.Size.A4,
                PageOrientation = Rotativa.Options.Orientation.Portrait,
                CustomSwitches = "--print-media-type"
            };
        }

        // AJAX method to get employee details
        public ActionResult GetEmployeeDetails(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                success = true,
                monthlySalary = employee.MonthlySalary,
                currentBalance = employee.CurrentBalance
            }, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}