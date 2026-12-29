using SampleThreeLayer.Core.Models;

namespace SampleThreeLayer.Core;

public interface IUserLogRepository
{
	Task AddAsync(UserLogAdd source, CancellationToken cancellationToken = default);
}
