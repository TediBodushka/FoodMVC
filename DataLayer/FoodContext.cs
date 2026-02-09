using BusinessLayer;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataLayer
{
    public class FoodContext : IDb<Food, int>
    {
        private readonly AppDbContext db;

        public FoodContext(AppDbContext db)
        {
            this.db = db;
        }

        public async Task CreateAsync(Food item)
        {
            db.Foods.Add(item);
            await db.SaveChangesAsync();
        }

        public async Task<Food?> ReadAsync(int key)
        {
            return await db.Foods
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == key);
        }

        public async Task<IEnumerable<Food>> ReadAllAsync()
        {
            return await db.Foods
                .Include(x => x.User)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task UpdateAsync(Food item)
        {
            db.Foods.Update(item);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int key)
        {
            var entity = await db.Foods.FindAsync(key);
            if (entity == null) return;

            db.Foods.Remove(entity);
            await db.SaveChangesAsync();
        }
    }
}
