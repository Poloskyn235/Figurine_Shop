using System;
using System.IO;

namespace Figurine_Shop
{
    
    public static class Settings
    {
        
        public const string AdminPassword = "admin123";

        
        public static readonly string DataFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "reviews.json");

        
        public static readonly string[] Categories =
        {
            "Качество фигурки",
            "Упаковка",
            "Доставка",
            "Цена"
        };
    }
}