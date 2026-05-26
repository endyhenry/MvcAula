using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UninoveWeb.Models;

namespace UninoveWeb.Controllers;

public class AlunoController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Nome ="Endy Alves";
        ViewBag.Curso= "ADS - ANALISE E DESENVOLVIMENTO DE SISTEMAS";
        ViewBag.Semestre = "1º Semestre";
        return View(); //metodo do mvc, que nao foi programado saindo da classe controller,
        //  procurando dentro do projeto uma pasta chamado views com nome do nosso controller, 
        // irá procurar por um arquivo cshtml ou nossa action

    }
}