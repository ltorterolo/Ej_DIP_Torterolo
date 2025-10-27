using System.IO;

namespace Full_GRASP_And_SOLID
{
    public class FilePrinter : IPrinter
    {
        public void PrintRecipe(IGetPrintContent printContent)
        {
            File.WriteAllText("Recipe.txt", printContent.GetRecipe());
        }
    }
}