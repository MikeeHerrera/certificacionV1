using Microsoft.AspNet.Identity.EntityFramework;

namespace SMStarStaff.Models
{
    public class ApplicationRole : IdentityRole
    {
        public ApplicationRole() : base() { }
        public ApplicationRole(string name) : base(name) { }
        public bool Ind_Activo { get; set; }

    }
}