using Microsoft.EntityFrameworkCore;

namespace BlazorMarketplace.Data
{
    public class AdvertisementService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdvertisementService> _logger;

        public AdvertisementService(
            ApplicationDbContext context,
            ILogger<AdvertisementService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // =====================
        // GET ALL
        // =====================
        public async Task<List<Advertisement>> GetAdvertisementsAsync()
        {
            return await _context.Advertisements
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

        // =====================
        // GET BY ID
        // =====================
        public async Task<Advertisement?> GetByIdAsync(int id)
        {
            return await _context.Advertisements.FindAsync(id);
        }

        // =====================
        // ADD
        // =====================
        public async Task<Advertisement> AddAsync(Advertisement advertisement)
        {
            try
            {
                advertisement.CreatedDate = DateTime.Now;
                _context.Advertisements.Add(advertisement);
                await _context.SaveChangesAsync();
                return advertisement;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas dodawania ogłoszenia");
                throw;
            }
        }

        // =====================
        // UPDATE
        // =====================
        public async Task UpdateAsync(Advertisement advertisement)
        {
            try
            {
                _context.Entry(advertisement).State = EntityState.Modified;
                _context.Entry(advertisement)
                    .Property(a => a.CreatedDate)
                    .IsModified = false;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas aktualizacji ogłoszenia");
                throw;
            }
        }

        // =====================
        // DELETE
        // =====================
        public async Task DeleteAsync(int id)
        {
                
            try
            {
                var advertisement = await _context.Advertisements.FindAsync(id);
                if (advertisement != null)
                {
                    _context.Advertisements.Remove(advertisement);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas usuwania ogłoszenia");
                throw;
            }
        }

        // =====================
        // SEARCH
        // =====================
        public async Task<List<Advertisement>> SearchAsync(string query)
{
    if (string.IsNullOrWhiteSpace(query))
        return await GetAdvertisementsAsync();

    query = query.Trim().ToLower();

    return await _context.Advertisements
        .Where(a =>
            a.Title.ToLower().Contains(query) ||
            a.Description.ToLower().Contains(query))
        .OrderByDescending(a => a.CreatedDate)
        .ToListAsync();
        }

    }
}
