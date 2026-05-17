using TravelExperts.Repository.Domain;

namespace TravelExperts.Models.DataManager
{
    public class PackagesDataManager
    {
        public static List<Packages> GetAll()
        {
            var context = new TravelExpertsContext();
            var packages = context.Packages.ToList();
            return packages;
        }
    }
}
