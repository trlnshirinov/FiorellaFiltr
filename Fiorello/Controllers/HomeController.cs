using System.Diagnostics;
using Fiorello.Data;
using Fiorello.Models;
using Fiorello.Services.Interfaces;
using Fiorello.ViewModels;
using Fiorello.ViewModels.Blog;
using Fiorello.ViewModels.Expert;
using Fiorello.ViewModels.Slider;
using Fiorello.ViewModels.SliderInfo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fiorello.Controllers
{
    public class HomeController : Controller
    {

      private readonly IExpertService _expertService;

        public HomeController(ISliderInfoService sliderInfoService ,IBlogService blogService,ISliderService sliderService,IExpertService expertService)
        {

            _expertService = expertService;

        }


        public async Task<IActionResult>  Index()
        {

            IEnumerable<ExpertUIVM> experts = await _expertService.GetAllAsync();





            HomeVM model = new HomeVM
            {
                Experts = experts
            };



            return View(model);
        }

       
    }
}
