namespace ListBeverages
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            Data.coffees.Add(new Coffee(
                "Cold Brew",
                16.0f,
                false,
                "Steep extra-course grounds at room temp water for 16 hours",
                "Chocolate and Molasses",
                Roast.Dark,
                 "Water", "Coffee", "Ice")
                );

            Data.coffees.Add(new Coffee(
                "Wonderful Pour-Over",
                12.0f,
                true,
                "Bloom grounds for 30 seconds, then pour water in slow concentric circles until finished.",
                "Hazelnut",
                Roast.Light,
                 "Water", "Coffee")
                );
            Data.coffees.Add(new Coffee(
                "Double espresso",
                2.0f,
                true,
                "Extract at 9 bars of pressure for 28 seconds using a fine grind.",
                "Intense maple with floral",
                Roast.Dark,
                 "Espresso", "water")
                );
            Data.coffees.Add(new Coffee(
                "Velvet flat whtie",
                8.0f,
                true,
                "Pull a double shot and top with micro-foamed milk for a smooth, velvety texture",
                "Carmel",
                Roast.Medium,
                 "Espresso", "WholeMilk")
                );

            
            Application.Run(new Form1());
        }
    }
}