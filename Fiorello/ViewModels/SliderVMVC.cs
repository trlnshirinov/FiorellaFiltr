using Fiorello.ViewModels.Slider;
using Fiorello.ViewModels.SliderInfo;

namespace Fiorello.ViewModels
{
    public class SliderVMVC
    {
        public IEnumerable<SliderUIVM> Sliders { get; set; }
        public SliderInfoUIVM SliderInfo { get; set; }
    }
}
