using GymManagementSystem.Entites;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        //fun search of any membership with special features

        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);




    }
}
