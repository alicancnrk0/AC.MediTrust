using AC.MediTrust.Models.Entities;

namespace AC.MediTrust.Models.ViewModels
{
    public class TestimonialVM
    {
        public IEnumerable<Testimonial> FirstSection { get; set; } = new List<Testimonial>();
        public IEnumerable<Testimonial> SecondSection { get; set; } = new List<Testimonial>();
    }
}
