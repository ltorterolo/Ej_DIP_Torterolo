using System.IO;

namespace Full_GRASP_And_SOLID
{
    public class FilePrinter : IPrinter
    {
        public void PrintRecipe(IGetPrintContent printContent) //Ahora depende de una abstracción
        {
            File.WriteAllText("Recipe.txt", printContent.GetRecipe());
        }
    }
}