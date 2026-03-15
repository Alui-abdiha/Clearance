using ClearanceManagementSystem.Models;
using System;
using System.Linq;

namespace ClearanceManagementSystem.Services
{
    public class ValuationMatchingService
    {
        private readonly AppDbContext _context;

        public ValuationMatchingService()
        {
            _context = new AppDbContext();
        }

        public CustomValuationReference FindBestMatch(string description)
        {
            description = (description ?? "").ToLower();

            return _context.CustomValuationReferences
                .Where(x => x.IsActive)
                .ToList()
                .OrderByDescending(x => Score(description, x))
                .FirstOrDefault();
        }

        private int Score(string input, CustomValuationReference item)
        {
            int score = 0;

            if (!string.IsNullOrWhiteSpace(item.ItemName) &&
                input.Contains(item.ItemName.ToLower()))
                score += 50;

            if (!string.IsNullOrWhiteSpace(item.Keywords))
            {
                var parts = item.Keywords.ToLower().Split(',');
                foreach (var p in parts)
                {
                    if (input.Contains(p.Trim()))
                        score += 10;
                }
            }

            return score;
        }
    }
}