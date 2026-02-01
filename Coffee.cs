using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;

namespace ListBeverages
{
    enum Roast
    {
        Light,
        Medium,
        Dark
    }
    enum GrindSize
    {
        ExtraCourse,
        Course, 
        Medium, 
        Fine,
        ExtraFine
    }
    internal class Coffee : Beverage
    {
        private static int counter = 0;
        public Coffee(string name, float ounces, bool Ishot, string instructions, string flavor, Roast roast, params string[]ingrediants) 
        {
            this.Name = name;
            this.Ounces = ounces;
            this.IsHot = Ishot; 
            this.Instructions = instructions;
            this.Flavor = flavor;
            this.Roast = roast;
            this.Ingrediants = ingrediants;
            counter++;
            this.Id = counter;
        }
        
        public string BeanOrgin { get; set; }
        public float grindAmount { get; set; } 
        public bool ContainsCaffine { get; set; }
        public Roast Roast { get; set; }   
        public GrindSize GrindSize { get; set; }
        public int Id { get; set; } = 0;


        public string GetBeanData()
        {
            string s;
            s =$"Caffine: {ContainsCaffine}\nRoast: {this.Roast}\nGrind: {GrindSize}\nAmount: {grindAmount} ounces\nOrgin: {BeanOrgin}\n";
            return s;
        }
        public string GetMetrics()
        {
            string s;
            s = $"Ounce: {Ounces}\nHot? : {IsHot}\nTemperature: {Temperature}";
            return s;
        }
        public StringBuilder GetIngrediants()
        {
            StringBuilder sb = new StringBuilder();
            foreach (string item in Ingrediants)
            {
                sb.Append(item);
                sb.Append('\n');
            }
            return sb;
        }
    }
}
