using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Core.EntityClient;

namespace doAn_LTWeb.Models
{
    // Database First: ánh xạ bảng có sẵn qua CSDL, SSDL và MSL.
    public class ShopEntities : DbContext
    {
        static ShopEntities() { Database.SetInitializer<ShopEntities>(null); }
        public ShopEntities() : base(new EntityConnectionStringBuilder {
            Metadata = "res://*/Shop.csdl|res://*/Shop.ssdl|res://*/Shop.msl",
            Provider = "System.Data.SqlClient",
            ProviderConnectionString = ConfigurationManager.ConnectionStrings["QL_CUA_HANG_HOA"].ConnectionString
        }.ConnectionString) { }
        public DbSet<LoaiHoa> LoaiHoas { get; set; }
    }
}
