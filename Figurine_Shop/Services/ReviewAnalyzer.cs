using System;
using System.Collections.Generic;
using System.Linq;
using Figurine_Shop.Models;   
namespace Figurine_Shop.Services
{
    
    public static class ReviewAnalyzer
    {
        
        public static double CalculateAverage(List<Review> reviews)
        {
            if (reviews == null || reviews.Count == 0)
                return 0;

            
            int sum = 0;
            foreach (var r in reviews)
                sum += r.Rating;

            return (double)sum / reviews.Count;
        }

        
        public static double CalculateAverageByCategory(List<Review> reviews, string category)
        {
            if (reviews == null || string.IsNullOrEmpty(category))
                return 0;

            
            var filtered = reviews.Where(r => r.Category == category).ToList();
            return CalculateAverage(filtered);  
        }

        
        public static List<Review> GetCriticalReviews(List<Review> reviews)
        {
            if (reviews == null)
                return new List<Review>();

            return reviews.Where(r => r.Rating <= 2).ToList();
        }

        
        public static List<Review> Filter(
            List<Review> reviews,
            int? rating,
            string category,
            string figureName)
        {
            if (reviews == null)
                return new List<Review>();

            IEnumerable<Review> query = reviews;

            if (rating.HasValue)
                query = query.Where(r => r.Rating == rating.Value);

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(r => r.Category == category);

            if (!string.IsNullOrWhiteSpace(figureName))
            {
                string search = figureName.Trim();
                query = query.Where(r =>
                    r.FigureName != null &&
                    r.FigureName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return query.ToList();
        }
    }
}