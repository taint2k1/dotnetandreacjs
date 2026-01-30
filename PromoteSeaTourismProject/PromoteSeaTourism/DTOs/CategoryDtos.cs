using System.ComponentModel.DataAnnotations;
using PromoteSeaTourism.Models;

namespace PromoteSeaTourism.DTOs
{
    public record CreateCategoryDto([Required] string Name, [Required] string Slug, CategoryScope Type, long? ParentId);
    public record UpdateCategoryDto([Required] string Name, [Required] string Slug, CategoryScope Type, long? ParentId, bool IsActive);
}
