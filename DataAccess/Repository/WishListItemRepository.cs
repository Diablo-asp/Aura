using DataAccess.Data;
using DataAccess.Repository.IRepository;
using Entities.Models;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class WishListItemRepository : Repository<WishListItem>, IWishListItemRepository
    {
        public WishListItemRepository(ApplicationDbContext context) : base(context) 
        {
        }
    }
}
