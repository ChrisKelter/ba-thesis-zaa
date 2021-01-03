using AuthenticationService.Data.Model;

namespace AuthenticationService.Data.Repository
{
    public class ProductRep : Repository<Product, string>
    {
        private readonly ZaaDbContext _zaaDbContext;
        
        public ProductRep(ZaaDbContext zaaDbContext) : base(zaaDbContext)
        {
            _zaaDbContext = zaaDbContext;
        }
        
        // own extension
    }
}