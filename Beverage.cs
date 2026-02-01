using System;
using System.Collections.Generic;
using System.Text;

namespace ListBeverages
{
   
    internal  abstract class Beverage
    {
       
        public float Ounces { get; set; }
        public bool IsHot {  get; set; }
        public float Temperature {  get; set; }
        public string[]? Ingrediants { get; set; }
        public string? Instructions { get; set; }  
        public string? Flavor {  get; set; }
        public string? Name { get; set; }   
        // Indexer
        public string this[int index]
        {
            get 
            {  
                if (index > 0 && index < Ingrediants.Length)
                return Ingrediants[index];
                return "Out of bounds index";
            } 
            set 
            {
                if(index > 0 && index < Ingrediants.Length)
                  Ingrediants[index] = value;  
            }
        }
    }
}
