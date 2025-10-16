using DataAccess.Data;
using DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(IAddressRepository addressRepository,ICartItemRepository cartItemRepository,
            ICartRepository cartRepository,ICategoriesRepository categoriesRepository,ICustomerRepository customerRepository,
            ICustomerSelectionRepository customerSelectionRepository,IOrderRepository orderRepository,
            IOrderItemRepository orderItemRepository,IProductRepository productRepository,IProductImageRepository productImageRepository,
            IProductViewRepository productViewRepository,IWishListRepository wishListRepository,IWishListItemRepository wishListItemRepository,
            ApplicationDbContext context )
        {
            AddressRepository = addressRepository;
            CartItemRepository = cartItemRepository;
            CartRepository = cartRepository;
            CategoriesRepository = categoriesRepository;
            CustomerRepository = customerRepository;
            CustomerSelectionRepository = customerSelectionRepository;
            OrderRepository = orderRepository;
            OrderItemRepository = orderItemRepository;
            ProductRepository = productRepository;
            ProductImageRepository = productImageRepository;
            ProductViewRepository = productViewRepository;
            WishListRepository = wishListRepository;
            WishListItemRepository = wishListItemRepository;
            _context = context;
        }

        public IAddressRepository AddressRepository { get; }
        public ICartItemRepository CartItemRepository { get; }
        public ICartRepository CartRepository { get; }
        public ICategoriesRepository CategoriesRepository { get; }
        public ICustomerRepository CustomerRepository { get; }
        public ICustomerSelectionRepository CustomerSelectionRepository { get; }
        public IOrderRepository OrderRepository { get; }
        public IOrderItemRepository OrderItemRepository { get; }
        public IProductRepository ProductRepository { get; }
        public IProductImageRepository ProductImageRepository { get; }
        public IProductViewRepository ProductViewRepository { get; }
        public IWishListRepository WishListRepository { get; }
        public IWishListItemRepository WishListItemRepository { get; }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        void IDisposable.Dispose()
        {
        }
    }
}
