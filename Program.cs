using System;
using System.Windows.Forms;

namespace PlanovacUloh
{
    /// <summary>
    /// Vstupný bod aplikácie – odtiaľto sa program spúšťa.
    /// </summary>
    internal static class Program
    {
        // [STAThread] je povinný atribút pre Windows Forms aplikácie.
        // Hovorí, že hlavné vlákno bude pracovať v režime, ktorý potrebujú
        // okná, schránka (clipboard) a dialógové okná (napr. "Uložiť ako").
        [STAThread]
        static void Main()
        {
            // Nastaví vzhľad aplikácie (moderné ovládacie prvky, písmo, DPI).
            ApplicationConfiguration.Initialize();

            // Vytvorí hlavné okno a spustí "slučku správ" – program beží,
            // kým používateľ toto okno nezatvorí.
            Application.Run(new HlavnyFormular());
        }
    }
}
