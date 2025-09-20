using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Fitcon.Controllers
{
    public class LinkController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        //beginner
        public IActionResult Squats()
        {
            return View();
        }

        public IActionResult Armswing()
        {
            return View();
        }

        //intermediate
        public IActionResult HeelTap()
        {
            return View();
        }

        public IActionResult MountainClimber()
        {
            return View();
        }
        
        //Expert
        public IActionResult Jump()
        {
            return View();
        }


        public IActionResult HipRaise()
        {
            return View();
        }

        public IActionResult OliqueCrunches()
        {
            return View();
        }

        //Diets controller section

        public IActionResult Recipe()
        {
            return View();
        }

        public IActionResult Banana()
        {
            return View();
        }

        public IActionResult Goulash()
        {
            return View();
        }

        public IActionResult Cabbage()
        {
            return View();
        }

        public IActionResult Vegetable()
        {
            return View();
        }


        //Yoga Controller section

        public IActionResult Stretch()
        {
            return View();
        }

        public IActionResult  CPose()
        {
            return View();
        }

        public IActionResult Yoga1()
        {
            return View();
        }

        public IActionResult Supwine()
        {
            return View();
        }




    }
}
