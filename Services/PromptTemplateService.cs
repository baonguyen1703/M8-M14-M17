using System.Threading;
using System.Threading.Tasks;
using DuAnTotNghiep.Data;
using DuAnTotNghiep.Models;
using Microsoft.EntityFrameworkCore;

namespace DuAnTotNghiep.Services
{
    public class PromptTemplateService : IPromptTemplateService
    {
        private readonly ApplicationDbContext _db;

        public PromptTemplateService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<AiPromptTemplate?> GetActivePromptByModuleAsync(string moduleCode, CancellationToken cancellationToken = default)
        {
            var result = await _db.AiPromptTemplates
                .FirstOrDefaultAsync(p => p.ModuleCode == moduleCode && p.Status == "ACTIVE", cancellationToken);
            return result;
        }
    }
}
