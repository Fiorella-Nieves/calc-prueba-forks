using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using clase_3_culcu.Models;
public class CalcController : Controller
{

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Operation(string operacion, int a, int b) //operacion es la palabra que nos va a decir si es suma, resta, etc
    {
        //int result = a + b; //el resultado será entero

        int result = 0;
        switch (operacion)
        {

            case "sumar":
                result = a + b;
                break;
            case "restar":
                result = a - b;
                break;
            case "multiplicar":
                result = a * b;
                break;
            case "dividir":
                if (b != 0)
                {
                    result = a / b;
                }
                else
                {
                    ViewBag.Error = "No se puede dividir por cero";
                    return View("Index");
                }
                break;

            default:
                ViewBag.Error = "Operación no válida";
                return View("Index");
        }

        ViewData["result"] = result; //guardo el resultado en la vista
        return View("Index");
    }   

}