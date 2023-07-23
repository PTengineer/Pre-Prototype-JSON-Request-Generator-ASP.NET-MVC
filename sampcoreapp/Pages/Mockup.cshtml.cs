using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AppTools.Models;
using AppTools.Core;

namespace AppTools.Pages
{
    public class MockupModel : PageModel {
        
        [BindProperty]
        public OrderData OrderData { get; set; } = new();
        
        /*[BindProperty]
        public long SeqNoValue { get; set; }
        /*[BindProperty]
        public long NumCount { get; set; }*/

        public void OnGet()
        {
            Console.WriteLine("\n"+"Page was fetched"); //test
        }
        
        /*OrderData testOData = new OrderData();*/
        public IActionResult OnPostTest(OrderData orderData)    
        {
            Console.WriteLine($"\nPreValid {OrderData.SeqNoValue} and {OrderData.NumCount} were posted"); //test
            if (!ModelState.IsValid)
            {
                return Page();
            }
            
            Console.WriteLine("\nSubmit Button was clicked"); //test
            Console.WriteLine($"Values {OrderData.SeqNoValue} and {OrderData.NumCount} were posted -postvalid"); //test

            Expander testExpand = new Expander();
            testExpand.IterateValue(OrderData.NumCount, OrderData.SeqNoValue);

            /*Console.WriteLine($"Values {SeqNoValue} and {NumCount} were posted"); //test*/
            testExpand.NextAlphNum(OrderData.NumCount, "bx6y9845");

            return RedirectToAction("Get");
        }

        public IActionResult OnPostMethodTest()    
        {
            SketchPad testOperate = new SketchPad();
            testOperate.ParseAnalyze();
            return Page();
        }
    }
/*     public class TestThat {
        static void SubTest() {
            Expander testExpand = new Expander();

            int amount = 5;
            int value = 50124;
            testExpand.IterateValue(amount, value);
            System.Diagnostics.Debug.WriteLine("does this write anywhere?"); //test
        }

    } */
}
