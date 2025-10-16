using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IAddressRepository AddressRepository { get; }
        ICartItemRepository CartItemRepository { get; }
        ICartRepository CartRepository { get; }
        ICategoriesRepository CategoriesRepository { get; }
        ICustomerRepository CustomerRepository { get; }
        ICustomerSelectionRepository CustomerSelectionRepository { get; }
        IOrderRepository OrderRepository { get; }
        IOrderItemRepository OrderItemRepository { get; }
        IProductRepository ProductRepository { get; }
        IProductImageRepository ProductImageRepository { get; }
        IProductViewRepository ProductViewRepository { get; }
        IWishListItemRepository WishListItemRepository { get; }
        IWishListRepository WishListRepository { get; }
        Task SaveChangesAsync();
    }
}
