using OilRigManagementV8.Models;

namespace OilRigManagementV8.Patterns
{
    public static class OilRigSpecifications
    {
        public static BaseSpecification<OilRig> GetActiveRigs() => new BaseSpecification<OilRig>(r => r.IsActive);
        public static BaseSpecification<OilRig> GetRigsByLocation(string location) => new BaseSpecification<OilRig>(r => r.Location.Contains(location));
        public static BaseSpecification<OilRig> GetDeepRigs(double minDepth) => new BaseSpecification<OilRig>(r => r.Depth > minDepth);
        
        public static BaseSpecification<OilRig> GetRigsWithWells()
        {
            var spec = new BaseSpecification<OilRig>();
            spec.AddInclude(r => r.Wells);
            return spec;
        }
    }
}
