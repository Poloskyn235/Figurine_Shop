using Figurine_Shop.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Figurine_Shop.Services
{
    
    public static class ReviewStorage
    {
        
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions()
        {
            WriteIndented = true
        };

       
        public static List<Review> Load()
        {
            try
            {
                
                if (!File.Exists(Settings.DataFilePath))
                    return new List<Review>();

                
                string json = File.ReadAllText(Settings.DataFilePath);

                
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Review>();

                
                var reviews = JsonSerializer.Deserialize<List<Review>>(json, Options);

                
                return reviews ?? new List<Review>();
            }
            catch (Exception)
            {
                
                return new List<Review>();
            }
        }

        
        public static void Save(List<Review> reviews)
        {
            
            string folder = Path.GetDirectoryName(Settings.DataFilePath);
            if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            
            string json = JsonSerializer.Serialize(reviews, Options);

            
            File.WriteAllText(Settings.DataFilePath, json);
        }
    }
}