using System;

namespace Full_GRASP_And_SOLID
{
    public class ConsolePrinter : IPrinter
    {
        public void PrintRecipe(IGetPrintContent printContent) //Ahora depende de una abstracción
        {
            Console.WriteLine(printContent.GetRecipe());
        }
    }
}