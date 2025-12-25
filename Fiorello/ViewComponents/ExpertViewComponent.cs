using Microsoft.AspNetCore.Mvc;

namespace Fiorello.ViewComponents
{
    public class ExpertViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
