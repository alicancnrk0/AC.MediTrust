using AC.MediTrust.Models.Entities;

namespace AC.MediTrust.Models.ViewModels
{
    public class ServiceVM
    {
        public ServicePage? Page { get; set; } = new ServicePage();
        public IEnumerable<ServiceCategory>? Categories { get; set; } = new List<ServiceCategory>();

    }
}
