using System.Data;

namespace ShopEase.Data
{
    /// <summary>
    /// Used only by the start screen. (In the full project this is replaced by the
    /// Lab 09 login: the logged-in ShopOwner object carries ShopId and ShopName.)
    /// </summary>
    public class ShopRepository
    {
        public DataTable GetActiveShops()
        {
            return DbHelper.GetDataTable(
                @"SELECT s.ShopId, s.ShopName, u.FullName
                  FROM Shops s
                  JOIN Users u ON u.UserId = s.OwnerId
                  WHERE u.Status = 'Active'
                  ORDER BY s.ShopName");
        }
    }
}
