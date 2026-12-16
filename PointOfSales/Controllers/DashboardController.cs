using PointOfSales.Models.Entity;
using PointOfSales.Models.Repository;

namespace PointOfSales.Controllers
{
    public class DashboardController
    {
        private readonly DashboardRepository _repo = new DashboardRepository();

        public DashboardSummary GetSummary()
        {
            return _repo.GetSummary();
        }
    }
}
