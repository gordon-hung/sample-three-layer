using SampleThreeLayer.Core.Enums;

namespace SampleThreeLayer.Core.Models;

public record UserLogAdd(
	string UserId,
	UserLogEvent Event,
	string Description,
	DateTimeOffset CreatedAt);
