using LogisticalApi.Models;
using System.Linq;

namespace LogisticalApi.Services.Staff
{
    public class RoleMapping
    {
        private static readonly Dictionary<RoleType, List<RoleType>> permissions = new()
        {
            { RoleType.Admin , new List<RoleType> { RoleType.Admin, RoleType.Management, RoleType.Regular } },
            { RoleType.Management , new List<RoleType> {  RoleType.Regular } }
        };

        private static readonly Dictionary<RoleType, List<Portal>> portalPermission = new()
        {
            { RoleType.Admin, new List<Portal> 
                { 
                    Portal.customer, 
                    Portal.controltower, 
                    Portal.supportingmodule, 
                    Portal.crm, 
                    Portal.vendor 
                } 
            },
            { RoleType.Management, new List<Portal>
                {
                    Portal.customer,
                    Portal.supportingmodule,
                    Portal.crm,
                    Portal.vendor
                }
            },
            { RoleType.Regular, new List<Portal>
                {
                    Portal.customer,
                    Portal.crm,
                    Portal.vendor
                }
            },

        };

        public static bool CanCreate(RoleType creatorRole, RoleType targetRole)
        {
            return permissions.TryGetValue(creatorRole, out var allowedRoles) && allowedRoles.Contains(targetRole);
        }

        public static List<RoleType> GetCreatableRoles(RoleType creatorRole)
        {
            return permissions.TryGetValue(creatorRole, out var allowedRoles) ? allowedRoles : new List<RoleType>();
        }

        public static List<Portal> PortalRigths(RoleType accessorRole)
        {
            return portalPermission.TryGetValue(accessorRole, out var allowedPortal) ? allowedPortal : new List<Portal>();
        }
    }
}
