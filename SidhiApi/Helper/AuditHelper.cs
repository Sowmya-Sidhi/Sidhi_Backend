using SidhiApi.Models;

// Helper methods for setting audit fields on entities
// such as CreatedAt, UpdatedAt, CreatedBy, and UpdatedBy.
//here logic is if isNew is true then set CreatedAt and CreatedBy else only set UpdatedAt and UpdatedBy
namespace SidhiApi.Helper
{
    public class AuditHelper
    {
        public static void SetAuditFields(AuditableEntity entity, string userId, bool isNew)
        {
            if (isNew)
            {
                entity.CreatedAt = DateTime.UtcNow;
                entity.CreatedBy = userId;
            }
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = userId;
        }
    }
}
