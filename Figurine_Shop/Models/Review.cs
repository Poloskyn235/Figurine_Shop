using System;

namespace Figurine_Shop.Models
{
    
    public class Review
    {
       
        public int Id { get; set; }

        
        public string UserName { get; set; } = "";

       
        public string FigureName { get; set; } = "";

        
        public string Category { get; set; } = "";

        
        public int Rating { get; set; }

        
        public string Comment { get; set; } = "";

        
        public DateTime Date { get; set; }
    }
}