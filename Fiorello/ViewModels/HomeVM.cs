using Fiorello.Models;
using Fiorello.ViewModels.Blog;
using Fiorello.ViewModels.Expert;
using Fiorello.ViewModels.Slider;
using Fiorello.ViewModels.SliderInfo;

namespace Fiorello.ViewModels
{
    public class HomeVM
    {

        public IEnumerable<ExpertUIVM> Experts { get; set; }

    }
}
