using ClearanceManagementSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class CapitalEntriesController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();

        // GET: CapitalEntries
        public ActionResult Index()
        {
            var entries = _context.CapitalEntries
                .OrderByDescending(x => x.EntryDate)
                .ToList();

            return View(entries);
        }

        // GET: CapitalEntries/Create
        public ActionResult Create()
        {
            ViewBag.EntryTypes = new SelectList(new[]
            {
                "Initial Capital",
                "Additional Investment",
                "Owner Draw"
            });

            ViewBag.PaymentMethods = new SelectList(new[]
            {
                "Cash",
                "Bank Transfer",
                "Zaad",
                "E-Dahab"
            });

            return View(new CapitalEntry
            {
                EntryDate = DateTime.Now
            });
        }

        // POST: CapitalEntries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CapitalEntry capital)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        _context.CapitalEntries.Add(capital);
                        _context.SaveChanges();

                        string transactionType = "Capital";
                        string category = "Capital";

                        if (capital.EntryType == "Additional Investment")
                        {
                            transactionType = "Investment";
                            category = "Investment";
                        }
                        else if (capital.EntryType == "Owner Draw")
                        {
                            transactionType = "Drawing";
                            category = "Drawing";
                        }

                        _context.AccountingTransactions.Add(new AccountingTransaction
                        {
                            TransactionDate = capital.EntryDate,
                            TransactionType = transactionType,
                            SourceType = "OwnerCapital",
                            SourceId = capital.CapitalEntryID,
                            Description = capital.EntryType,
                            Category = category,
                            Amount = capital.Amount,
                            PaymentMethod = capital.PaymentMethod,
                            ReferenceNo = capital.ReferenceNo,
                            CreatedAt = DateTime.Now
                        });

                        _context.SaveChanges();
                        transaction.Commit();

                        TempData["SuccessMessage"] = "Capital entry saved successfully.";
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Error saving capital entry: " + ex.Message);
                    }
                }
            }

            ViewBag.EntryTypes = new SelectList(new[]
            {
                "Initial Capital",
                "Additional Investment",
                "Owner Draw"
            }, capital.EntryType);

            ViewBag.PaymentMethods = new SelectList(new[]
            {
                "Cash",
                "Bank Transfer",
                "Zaad",
                "E-Dahab"
            }, capital.PaymentMethod);

            return View(capital);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();

            base.Dispose(disposing);
        }
    }
}