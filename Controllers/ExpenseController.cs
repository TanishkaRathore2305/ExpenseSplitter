using Microsoft.AspNetCore.Mvc;
using ExpenseSplitter.Models;
using ExpenseSplitter.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExpenseSplitter.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly ExpenseContext _context;

        public ExpenseController(ExpenseContext context)
        {
            _context = context;
        }

        // GET: /Expense
        public async Task<IActionResult> Index()
        {
            var expenses = await _context.Expenses.ToListAsync();

            decimal total = 0;
            decimal average = 0;

            if (expenses.Any())
            {
                total = expenses.Sum(e => e.Amount);
                average = expenses.Average(e => e.Amount);
            }

            ViewBag.Total = total;
            ViewBag.Average = average;

            return View(expenses);
        }

        // POST: /Expense/AddExpense
        [HttpPost]
        public async Task<IActionResult> AddExpense(Expense expense)
        {
            if (ModelState.IsValid)
            {
                _context.Add(expense);
                await _context.SaveChangesAsync();

                // ✅ Success message after adding expense
                TempData["SuccessMessage"] = "✅ Expense added successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View("Index", await _context.Expenses.ToListAsync());
        }

        // ✅ Corrected Balances method
        public async Task<IActionResult> Balances()
        {
            var expenses = await _context.Expenses.ToListAsync();
            var balances = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (var expense in expenses)
            {
                var sharedWith = expense.SharedWith?
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    ?? Array.Empty<string>();

                var sharePerPerson = expense.Amount / (sharedWith.Length + 1);

                // Add payer
                if (!balances.ContainsKey(expense.PaidBy))
                    balances[expense.PaidBy] = 0;
                balances[expense.PaidBy] += expense.Amount - sharePerPerson;

                // Add each shared friend
                foreach (var friend in sharedWith)
                {
                    if (!balances.ContainsKey(friend))
                        balances[friend] = 0;
                    balances[friend] -= sharePerPerson;
                }
            }

            // ✅ Compute who owes whom
            var transactions = new List<string>();

            var creditors = balances.Where(b => b.Value > 0)
                                    .Select(b => new { Name = b.Key, Amount = b.Value })
                                    .OrderByDescending(b => b.Amount)
                                    .ToList();

            var debtors = balances.Where(b => b.Value < 0)
                                  .Select(b => new { Name = b.Key, Amount = -b.Value })
                                  .OrderBy(b => b.Amount)
                                  .ToList();

            int i = 0, j = 0;
            while (i < debtors.Count && j < creditors.Count)
            {
                var amount = Math.Min(debtors[i].Amount, creditors[j].Amount);
                transactions.Add($"{debtors[i].Name} owes {creditors[j].Name} ₹{amount:F2}");

                debtors[i] = new { debtors[i].Name, Amount = debtors[i].Amount - amount };
                creditors[j] = new { creditors[j].Name, Amount = creditors[j].Amount - amount };

                if (debtors[i].Amount == 0) i++;
                if (creditors[j].Amount == 0) j++;
            }

            ViewBag.Balances = balances;
            ViewBag.Transactions = transactions;

            return View();
        }

        // POST: /Expense/Reset
        [HttpPost]
        public async Task<IActionResult> Reset()
        {
            _context.Expenses.RemoveRange(_context.Expenses);
            await _context.SaveChangesAsync();

            // ✅ Success message after resetting data
            TempData["SuccessMessage"] = "🗑️ All data has been reset successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
